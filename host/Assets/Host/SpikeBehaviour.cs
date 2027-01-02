using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using HybridCLR;

public class SpikeBehaviour : MonoBehaviour
{
    private string _status = "init";
    private string _hotUpdateResult = "not loaded";
    private string _assetResult = "bundle not loaded";
    private string _audioResult = "audio not loaded";
    private string _gameAsmResult = "game assembly not loaded";
    private float _elapsed;
    private float _fpsSmoothed = 60f;
    private GameObject _spikeInstance;

    private void Start()
    {
        var sb = new StringBuilder();
        sb.AppendLine("ACT host spike OK");
        sb.AppendLine("Unity " + Application.unityVersion);
        sb.AppendLine("Device: " + SystemInfo.deviceModel + " / " + SystemInfo.operatingSystem);
        sb.AppendLine("GPU: " + SystemInfo.graphicsDeviceName + " (" + SystemInfo.graphicsDeviceType + ")");
        sb.AppendLine("RAM: " + SystemInfo.systemMemorySize + " MB, cores: " + SystemInfo.processorCount);
        sb.AppendLine("ColorSpace: " + QualitySettings.activeColorSpace);
        _status = sb.ToString();
        Debug.Log(_status);

        StartCoroutine(LoadHotUpdateRoutine());
        StartCoroutine(LoadAssetBundleRoutine());
        StartCoroutine(LoadGameAssemblyRoutine());
    }

    private IEnumerator LoadHotUpdateRoutine()
    {
        string path = Application.streamingAssetsPath + "/HotUpdate.dll.bytes";
        byte[] bytes = null;

        if (path.Contains("://") || path.StartsWith("jar:"))
        {
            using (UnityWebRequest www = UnityWebRequest.Get(path))
            {
                yield return www.SendWebRequest();
                if (www.isNetworkError || www.isHttpError)
                {
                    _hotUpdateResult = "HotUpdate web error: " + www.error;
                    Debug.LogError(_hotUpdateResult);
                    yield break;
                }
                bytes = www.downloadHandler.data;
            }
        }
        else
        {
            if (!File.Exists(path))
            {
                _hotUpdateResult = "HotUpdate.dll.bytes missing at " + path;
                Debug.LogWarning(_hotUpdateResult);
                yield break;
            }
            bytes = File.ReadAllBytes(path);
        }

        try
        {
            Assembly asm = Assembly.Load(bytes);
            Type type = asm.GetType("Hello");
            MethodInfo method = type != null ? type.GetMethod("Run", BindingFlags.Public | BindingFlags.Static) : null;
            _hotUpdateResult = method != null ? "HotUpdate: " + method.Invoke(null, null) : "Hello.Run not found";
        }
        catch (Exception ex)
        {
            _hotUpdateResult = "HotUpdate error: " + ex.GetType().Name + ": " + ex.Message;
        }
        Debug.Log(_hotUpdateResult);
    }

    private IEnumerator LoadGameAssemblyRoutine()
    {
        string path = Path.Combine(Application.persistentDataPath, "Assembly-CSharp.dll.bytes");
        if (!File.Exists(path))
        {
            _gameAsmResult = "Assembly-CSharp.dll.bytes missing";
            Debug.LogWarning(_gameAsmResult);
            yield break;
        }

        // Supplementary AOT metadata, as in Ori BF Port's OriPortStart.
        string manifestUri = Application.streamingAssetsPath + "/aot/manifest.txt";
        string manifestText = "";
        if (manifestUri.Contains("://") || manifestUri.StartsWith("jar:"))
        {
            using (UnityWebRequest www = UnityWebRequest.Get(manifestUri))
            {
                yield return www.SendWebRequest();
                if (!www.isNetworkError && !www.isHttpError)
                {
                    manifestText = www.downloadHandler.text;
                }
            }
        }
        else if (File.Exists(manifestUri))
        {
            manifestText = File.ReadAllText(manifestUri);
        }
        string[] aotNames = manifestText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        int aotLoaded = 0;
        foreach (string rawName in aotNames)
        {
            string name = rawName.Trim();
            if (name.Length == 0) continue;
            string uri = Application.streamingAssetsPath + "/aot/" + name + ".dll.bytes";
            byte[] meta = null;
            if (uri.Contains("://") || uri.StartsWith("jar:"))
            {
                using (UnityWebRequest www = UnityWebRequest.Get(uri))
                {
                    yield return www.SendWebRequest();
                    if (!www.isNetworkError && !www.isHttpError)
                    {
                        meta = www.downloadHandler.data;
                    }
                }
            }
            else if (File.Exists(uri))
            {
                meta = File.ReadAllBytes(uri);
            }
            if (meta != null && meta.Length > 0)
            {
                LoadImageErrorCode err = RuntimeApi.LoadMetadataForAOTAssembly(meta, HomologousImageMode.SuperSet);
                if (err == LoadImageErrorCode.OK) aotLoaded++;
                else
                {
                    Debug.LogWarning("GameAsm AOT metadata " + name + " error=" + err);
                }
            }
        }
        Debug.Log("GameAsm aot loaded=" + aotLoaded + "/" + aotNames.Length);

        try
        {
            int depsLoaded = 0, depsSkipped = 0, depsFailed = 0;
            string depsErrors = "";
            string depsDir = Path.Combine(Application.persistentDataPath, "deps");
            if (Directory.Exists(depsDir))
            {
                var loadedNames = new System.Collections.Generic.HashSet<string>();
                foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
                {
                    try { loadedNames.Add(a.GetName().Name); } catch { }
                }
                var pending = new System.Collections.Generic.List<string>();
                foreach (string depFile in Directory.GetFiles(depsDir, "*.dll"))
                {
                    string depName = Path.GetFileNameWithoutExtension(depFile);
                    if (depName.StartsWith("UnityEngine") || depName.StartsWith("UnityEditor") ||
                        depName == "Unity.TextMeshPro" || depName == "Unity.Timeline" ||
                        depName.StartsWith("System") || depName.StartsWith("Mono.") ||
                        depName.StartsWith("Microsoft.") || depName == "mscorlib" || depName == "netstandard" ||
                        loadedNames.Contains(depName))
                    {
                        depsSkipped++;
                        continue;
                    }
                    pending.Add(depFile);
                }
                var lastErrors = new System.Collections.Generic.Dictionary<string, string>();
                for (int pass = 0; pass < 10 && pending.Count > 0; pass++)
                {
                    var next = new System.Collections.Generic.List<string>();
                    int progressed = 0;
                    foreach (string depFile in pending)
                    {
                        string depName = Path.GetFileNameWithoutExtension(depFile);
                        if (loadedNames.Contains(depName)) continue;
                        try
                        {
                            Assembly.Load(File.ReadAllBytes(depFile));
                            loadedNames.Add(depName);
                            depsLoaded++;
                            progressed++;
                        }
                        catch (Exception dex)
                        {
                            next.Add(depFile);
                            lastErrors[depName] = dex.GetType().Name + ": " + dex.Message;
                        }
                    }
                    pending = next;
                    if (progressed == 0) break;
                }
                foreach (string depFile in pending)
                {
                    depsFailed++;
                    string depName = Path.GetFileNameWithoutExtension(depFile);
                    string errMsg;
                    lastErrors.TryGetValue(depName, out errMsg);
                    Debug.LogWarning("GameAsm dep fail " + depName + ": " + errMsg);
                    if (depsErrors.Length < 400) depsErrors += " [" + depName + "]";
                }
            }
            Debug.Log("GameAsm deps loaded=" + depsLoaded + " skip=" + depsSkipped + " fail=" + depsFailed + depsErrors);

            byte[] bytes = File.ReadAllBytes(path);
            Assembly asm = Assembly.Load(bytes);
            Type pretitle = null, gm = null, eos = null;
            string typeError = "";
            try { pretitle = asm.GetType("Pretitle"); } catch (Exception ex) { typeError += " Pretitle:" + ex.GetType().Name + ":" + ex.Message; }
            try { gm = asm.GetType("GameManager"); } catch (Exception ex) { typeError += " GameManager:" + ex.GetType().Name + ":" + ex.Message; }
            try { eos = asm.GetType("EOSProjectManager"); } catch (Exception ex) { typeError += " EOSProjectManager:" + ex.GetType().Name + ":" + ex.Message; }
            string pretitleAdd = "";
            string bundlePath = Path.Combine(Application.persistentDataPath, "pretitlebundle");
            if (File.Exists(bundlePath))
            {
                try
                {
                    AssetBundle sceneBundle = AssetBundle.LoadFromFile(bundlePath);
                    string[] scenePaths = sceneBundle != null ? sceneBundle.GetAllScenePaths() : new string[0];
                    pretitleAdd += " BundleScene=" + (scenePaths.Length > 0 ? scenePaths[0] : "none");
                    Debug.Log("GameAsm loading scene bundle: " + pretitleAdd);
                    if (scenePaths.Length > 0)
                    {
                        SceneManager.LoadScene(scenePaths[0], LoadSceneMode.Single);
                    }
                }
                catch (Exception ex)
                {
                    pretitleAdd += " BundleSceneErr=" + ex.GetType().Name + ":" + ex.Message;
                }
            }
            if (pretitle != null && !File.Exists(bundlePath))
            {
                try
                {
                    var go = new GameObject("PretitleRuntime");
                    var comp = go.AddComponent(pretitle);
                    pretitleAdd = " PretitleAdded=" + (comp != null);
                }
                catch (Exception ex)
                {
                    pretitleAdd = " PretitleAddErr=" + ex.GetType().Name + ":" + ex.Message;
                }
            }
            if (!File.Exists(bundlePath)) try
            {
                Type rewiredInput = asm.GetType("Rewired.InputManager");
                if (rewiredInput != null)
                {
                    var rgo = new GameObject("RewiredInputRuntime");
                    var rcomp = rgo.AddComponent(rewiredInput);
                    pretitleAdd += " RewiredInput=" + (rcomp != null);
                }
                else
                {
                    pretitleAdd += " RewiredInput=typeMissing";
                }
            }
            catch (Exception ex)
            {
                pretitleAdd += " RewiredInputErr=" + ex.GetType().Name + ":" + ex.Message;
            }
            _gameAsmResult = "GameAsm OK: " + asm.GetName().Name
                + " aot=" + aotLoaded + " deps=" + depsLoaded + "/skip" + depsSkipped + "/fail" + depsFailed
                + " types? Pretitle=" + (pretitle != null) + " GameManager=" + (gm != null)
                + " EOSProjectManager=" + (eos != null) + " bytes=" + bytes.Length + typeError + pretitleAdd;
        }
        catch (Exception ex)
        {
            _gameAsmResult = "GameAsm error: " + ex.GetType().Name + ": " + ex.Message;
        }
        Debug.Log(_gameAsmResult);
    }

    private IEnumerator LoadAssetBundleRoutine()
    {
        string bundlePath = Path.Combine(Application.persistentDataPath, "gamespikebundle");
        if (!File.Exists(bundlePath))
        {
            _assetResult = "bundle missing: " + bundlePath;
            Debug.LogWarning(_assetResult);
            yield break;
        }

        AssetBundle bundle = null;
        try
        {
            bundle = AssetBundle.LoadFromFile(bundlePath);
            if (bundle == null)
            {
                _assetResult = "AssetBundle.LoadFromFile returned null";
                yield break;
            }

            GameObject prefab = bundle.LoadAsset<GameObject>("KrilSpike");
            if (prefab == null)
            {
                _assetResult = "prefab KrilSpike not found in bundle";
                yield break;
            }

            GameObject instance = Instantiate(prefab);
            instance.name = "KrilSpikeInstance";
            _spikeInstance = instance;
            Renderer renderer = instance.GetComponentInChildren<Renderer>();
            if (renderer != null)
            {
                float maxDim = Mathf.Max(renderer.bounds.size.x, renderer.bounds.size.y, renderer.bounds.size.z);
                if (maxDim > 0.0001f)
                {
                    instance.transform.localScale = Vector3.one * (2.2f / maxDim);
                }
                Material mat = renderer.sharedMaterial;
                Texture tex = mat != null ? mat.mainTexture : null;
                Texture2D tex2d = tex as Texture2D;
                _assetResult = "bundle OK: " + prefab.name
                    + " shader=" + (mat != null ? mat.shader.name : "null")
                    + " tex=" + (tex != null ? tex.width + "x" + tex.height : "null")
                    + (tex2d != null ? " fmt=" + tex2d.format : "");
            }
            instance.transform.position = new Vector3(0f, 0.1f, 0f);
            instance.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            AudioClip clip = bundle.LoadAsset<AudioClip>("sample");
            if (clip != null)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.clip = clip;
                source.loop = true;
                source.volume = 0.35f;
                source.Play();
                _audioResult = "Audio OK: " + clip.frequency + "Hz ch=" + clip.channels
                    + " len=" + clip.length.ToString("F2") + "s playing=" + source.isPlaying
                    + " state=" + clip.loadState;
            }
            else
            {
                _audioResult = "audio clip not found in bundle";
            }
            Debug.Log(_audioResult);

            // Keep bundle alive while the scene runs.
            DontDestroyOnLoad(instance);
        }
        catch (Exception ex)
        {
            _assetResult = "bundle error: " + ex.GetType().Name + ": " + ex.Message;
        }
        Debug.Log(_assetResult);
        yield break;
    }

    private void Update()
    {
        _elapsed += Time.unscaledDeltaTime;
        float dt = Time.unscaledDeltaTime;
        if (dt > 0f)
        {
            _fpsSmoothed = Mathf.Lerp(_fpsSmoothed, 1f / dt, 0.05f);
        }
        if (_spikeInstance != null)
        {
            _spikeInstance.transform.Rotate(0f, 40f * Time.deltaTime, 0f, Space.World);
        }
        else
        {
            transform.Rotate(0f, 40f * Time.deltaTime, 0f, Space.World);
        }
    }

    private void OnGUI()
    {
        GUI.skin.label.fontSize = Mathf.Max(14, Screen.width / 55);
        GUI.Label(new Rect(20, 20, Screen.width - 40, Screen.height - 40),
            _status + "\n" + _hotUpdateResult + "\n" + _assetResult + "\n" + _audioResult + "\n" + _gameAsmResult + "\nFPS: " + _fpsSmoothed.ToString("F1") + "  elapsed: " + _elapsed.ToString("F1") + "s");
    }
}
