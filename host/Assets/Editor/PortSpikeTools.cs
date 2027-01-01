using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using HybridCLR.Editor.Commands;
using HybridCLR.Editor.Installer;
using HybridCLR.Editor.Settings;

public static class PortSpikeTools
{
    private const string HostAsm = "ACT.Host.Spike";
    private const string SpikeScene = "Assets/Scenes/Spike.unity";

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
        PlayerSettings.SetApiCompatibilityLevel(BuildTargetGroup.Android, ApiCompatibilityLevel.NET_4_6);
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Disabled);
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

        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.GetComponent<Renderer>().material.color = new Color(0.95f, 0.5f, 0.2f, 1f);
        cube.AddComponent<SpikeBehaviour>();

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
        AssetDatabase.Refresh();

        Directory.CreateDirectory("Builds");
        var options = new BuildPlayerOptions
        {
            scenes = new[] { SpikeScene },
            locationPathName = "Builds/ACTHostSpike.apk",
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
        const string texPath = dir + "/costume.png";
        const string modelPath = dir + "/sword.obj";
        const string matPath = dir + "/SwordMat.mat";
        const string prefabPath = dir + "/SwordSpike.prefab";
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
            maxTextureSize = 512,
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

        var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(mat, matPath);
        }
        mat.shader = Shader.Find("Standard");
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
        go.name = "SwordSpike";
        foreach (var renderer in go.GetComponentsInChildren<Renderer>())
        {
            renderer.sharedMaterial = mat;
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
