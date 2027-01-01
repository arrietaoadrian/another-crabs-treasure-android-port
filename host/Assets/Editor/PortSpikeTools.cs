using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using HybridCLR.Editor;
using HybridCLR.Editor.Commands;
using HybridCLR.Editor.Installer;
using HybridCLR.Editor.Settings;

public static class PortSpikeTools
{
    private const string HostAsm = "ACT.Host.Spike";
    private const string SpikeScene = "Assets/Scenes/Spike.unity";

    private static string GetManagedDir()
    {
        string managedDir = Environment.GetEnvironmentVariable("ACT_GAME_MANAGED");
        if (string.IsNullOrEmpty(managedDir) || !Directory.Exists(managedDir))
        {
            managedDir = @"C:\dev\games\Another Crab's Treasure PC\AnotherCrabsTreasure_Data\Managed";
        }
        return managedDir;
    }

    public static void InstallHybridCLR()
    {
        var settings = HybridCLRSettings.Instance;
        settings.hybridclrRepoURL = "https://github.com/focus-creative-games/hybridclr";
        settings.il2cppPlusRepoURL = "https://github.com/focus-creative-games/il2cpp_plus";
        HybridCLRSettings.Save();

        var controller = new InstallerController();
        controller.InstallDefaultHybridCLR();
        Debug.Log("PortSpikeTools: HybridCLR installed=" + controller.HasInstalledHybridCLR());
        AssetDatabase.Refresh();
    }

    public static void ConfigureProject()
    {
        PlayerSettings.companyName = "ACT Port";
        PlayerSettings.productName = HostAsm;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "org.actport.spike");
        PlayerSettings.colorSpace = ColorSpace.Linear;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetApiCompatibilityLevel(BuildTargetGroup.Android, ApiCompatibilityLevel.NET_Standard_2_0);
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Disabled);
        PlayerSettings.stripEngineCode = false;
        PlayerSettings.SetAdditionalIl2CppArgs("--compiler-flags=-O3");
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel30;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.bundleVersion = "0.0.1";
        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystoreName = "act-debug.keystore";
        PlayerSettings.Android.keystorePass = "android";
        PlayerSettings.Android.keyaliasName = "androiddebugkey";
        PlayerSettings.Android.keyaliasPass = "android";
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3, GraphicsDeviceType.Vulkan });

        var hc = HybridCLRSettings.Instance;
        hc.enable = true;
        hc.hotUpdateAssemblies = new[] { "HotUpdate" };
        hc.hotUpdateAssemblyDefinitions = new UnityEditorInternal.AssemblyDefinitionAsset[0];
        hc.externalHotUpdateAssembliyDirs = new string[0];
        HybridCLRSettings.Save();

        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        AssetDatabase.SaveAssets();
        Debug.Log("PortSpikeTools: ConfigureProject done. activeTarget=" + EditorUserBuildSettings.activeBuildTarget);
    }

    public static void CreateSpikeScene()
    {
        Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.12f, 0.18f, 1f);
        camGo.transform.position = new Vector3(0f, 2.2f, -6f);
        camGo.transform.LookAt(Vector3.zero);

        var lightGo = new GameObject("Directional Light");
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        var spike = new GameObject("Spike");
        spike.AddComponent<SpikeBehaviour>();

        EditorSceneManager.SaveScene(scene, SpikeScene);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(SpikeScene, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("PortSpikeTools: CreateSpikeScene done");
    }

    public static void BuildSpikeApk()
    {
        ConfigureProject();
        CreateSpikeScene();

        PrebuildCommand.GenerateAll();

        string hotDll = "HybridCLRData/HotUpdateDlls/Android/HotUpdate.dll";
        if (!File.Exists(hotDll))
        {
            throw new FileNotFoundException("HotUpdate Android DLL not found", hotDll);
        }
        Directory.CreateDirectory("Assets/StreamingAssets");
        File.Copy(hotDll, "Assets/StreamingAssets/HotUpdate.dll.bytes", true);

        // AOT metadata for HybridCLR (same approach as Ori BF Port): stripped AOT assemblies as supplementary metadata.
        string stripDir = "HybridCLRData/AssembliesPostIl2CppStrip/Android";
        string aotDir = "Assets/StreamingAssets/aot";
        if (Directory.Exists(aotDir))
        {
            Directory.Delete(aotDir, true);
        }
        Directory.CreateDirectory(aotDir);
        var aotNames = new System.Collections.Generic.List<string>();
        if (Directory.Exists(stripDir))
        {
            foreach (string file in Directory.GetFiles(stripDir, "*.dll"))
            {
                string n = Path.GetFileNameWithoutExtension(file);
                if (n == "mscorlib" || n == "System" || n.StartsWith("System.") || n.StartsWith("UnityEngine") || n == "Unity.TextMeshPro" || n == "Unity.Timeline")
                {
                    File.Copy(file, Path.Combine(aotDir, n + ".dll.bytes"), true);
                    aotNames.Add(n);
                }
            }
        }
        string netstandardRef = Path.Combine(EditorApplication.applicationContentsPath, "NetStandard", "ref", "2.0.0", "netstandard.dll");
        if (File.Exists(netstandardRef))
        {
            File.Copy(netstandardRef, Path.Combine(aotDir, "netstandard.dll.bytes"), true);
            aotNames.Add("netstandard");
            Debug.Log("PortSpikeTools: AOT metadata including netstandard ref");
        }
        File.WriteAllLines(Path.Combine(aotDir, "manifest.txt"), aotNames);
        Debug.Log("PortSpikeTools: AOT metadata files=" + aotNames.Count);
        AssetDatabase.Refresh();

        Directory.CreateDirectory("Builds");
        const string apkPath = "Builds/ACTHostSpike.apk";
        if (File.Exists(apkPath)) File.Delete(apkPath);
        if (Directory.Exists(apkPath)) Directory.Delete(apkPath, true);
        EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
        var options = new BuildPlayerOptions
        {
            scenes = new[] { SpikeScene },
            locationPathName = apkPath,
            target = BuildTarget.Android,
            options = BuildOptions.None,
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("PortSpikeTools: BUILD_RESULT=" + report.summary.result + " errors=" + report.summary.totalErrors + " warnings=" + report.summary.totalWarnings + " size=" + report.summary.totalSize + " time=" + report.summary.totalTime);
        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new Exception("Android spike build failed: " + report.summary.result);
        }
    }

    public static void BuildAssetSpike()
    {
        ConfigureProject();

        const string dir = "Assets/GameSpike";
        const string texPath = dir + "/kril.png";
        const string modelPath = dir + "/kril.obj";
        const string matPath = dir + "/KrilMat.mat";
        const string prefabPath = dir + "/KrilSpike.prefab";
        const string audioPath = "Assets/AudioSpike/sample.ogg";

        if (!File.Exists(texPath) || !File.Exists(modelPath) || !File.Exists(audioPath))
        {
            throw new FileNotFoundException("GameSpike/AudioSpike extracted assets missing");
        }
        AssetDatabase.Refresh();

        var ti = AssetImporter.GetAtPath(texPath) as TextureImporter;
        if (ti == null)
        {
            throw new Exception("TextureImporter not found for " + texPath);
        }
        ti.textureType = TextureImporterType.Default;
        ti.mipmapEnabled = true;
        ti.sRGBTexture = true;
        ti.alphaSource = TextureImporterAlphaSource.FromInput;
        ti.wrapMode = TextureWrapMode.Clamp;
        var androidSettings = new TextureImporterPlatformSettings
        {
            name = "Android",
            maxTextureSize = 1024,
            format = TextureImporterFormat.ASTC_6x6,
            textureCompression = TextureImporterCompression.Compressed,
            overridden = true,
        };
        ti.SetPlatformTextureSettings(androidSettings);
        ti.SaveAndReimport();

        var mi = AssetImporter.GetAtPath(modelPath) as ModelImporter;
        if (mi != null)
        {
            mi.globalScale = 1f;
            mi.materialImportMode = ModelImporterMaterialImportMode.None;
            mi.isReadable = true;
            mi.SaveAndReimport();
        }

        Shader substituteShader = Shader.Find("AggroCrab/PropShaderSimple");
        if (substituteShader == null)
        {
            throw new Exception("Substitute shader AggroCrab/PropShaderSimple not found");
        }
        var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            mat = new Material(substituteShader);
            AssetDatabase.CreateAsset(mat, matPath);
        }
        mat.shader = substituteShader;
        mat.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
        mat.SetColor("_Color", Color.white);
        mat.SetFloat("_Glossiness", 0.15f);
        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssets();

        var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (model == null)
        {
            throw new Exception("OBJ model not imported: " + modelPath);
        }
        var go = UnityEngine.Object.Instantiate(model);
        go.name = "KrilSpike";
        foreach (var renderer in go.GetComponentsInChildren<Renderer>())
        {
            int subCount = Mathf.Max(1, renderer.sharedMaterials.Length);
            var mats = new Material[subCount];
            for (int i = 0; i < subCount; i++) mats[i] = mat;
            renderer.sharedMaterials = mats;
        }
        PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        UnityEngine.Object.DestroyImmediate(go);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        const string outDir = "Builds/GameSpike";
        Directory.CreateDirectory(outDir);
        var builds = new[]
        {
            new AssetBundleBuild
            {
                assetBundleName = "gamespikebundle",
                assetNames = new[] { prefabPath, matPath, texPath, modelPath, audioPath },
            },
        };
        AssetBundleManifest manifest = BuildPipeline.BuildAssetBundles(outDir, builds, BuildAssetBundleOptions.None, BuildTarget.Android);
        if (manifest == null)
        {
            throw new Exception("AssetBundle build failed");
        }
        string bundleFile = Path.GetFullPath(Path.Combine(outDir, "gamespikebundle"));
        Debug.Log("PortSpikeTools: AssetBundle built " + bundleFile + " size=" + new FileInfo(bundleFile).Length);
    }
}
