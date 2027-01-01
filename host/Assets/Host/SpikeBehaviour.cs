using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class SpikeBehaviour : MonoBehaviour
{
    private string _status = "init";
    private string _hotUpdateResult = "not loaded";
    private string _assetResult = "bundle not loaded";
    private string _audioResult = "audio not loaded";
    private float _elapsed;
    private float _fpsSmoothed = 60f;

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

            GameObject prefab = bundle.LoadAsset<GameObject>("SwordSpike");
            if (prefab == null)
            {
                _assetResult = "prefab SwordSpike not found in bundle";
                yield break;
            }

            GameObject instance = Instantiate(prefab);
            instance.name = "SwordSpikeInstance";
            Renderer renderer = instance.GetComponentInChildren<Renderer>();
            if (renderer != null)
            {
                float maxDim = Mathf.Max(renderer.bounds.size.x, renderer.bounds.size.y, renderer.bounds.size.z);
                if (maxDim > 0.0001f)
                {
                    instance.transform.localScale = Vector3.one * (1.5f / maxDim);
                }
                Material mat = renderer.sharedMaterial;
                Texture tex = mat != null ? mat.mainTexture : null;
                Texture2D tex2d = tex as Texture2D;
                _assetResult = "bundle OK: " + prefab.name
                    + " shader=" + (mat != null ? mat.shader.name : "null")
                    + " tex=" + (tex != null ? tex.width + "x" + tex.height : "null")
                    + (tex2d != null ? " fmt=" + tex2d.format : "");
            }
            instance.transform.position = new Vector3(1.05f, 0.15f, 0f);
            instance.transform.rotation = Quaternion.Euler(0f, -25f, 0f);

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
        transform.Rotate(0f, 40f * Time.deltaTime, 0f, Space.World);
    }

    private void OnGUI()
    {
        GUI.skin.label.fontSize = Mathf.Max(14, Screen.width / 55);
        GUI.Label(new Rect(20, 20, Screen.width - 40, Screen.height - 40),
            _status + "\n" + _hotUpdateResult + "\n" + _assetResult + "\n" + _audioResult + "\nFPS: " + _fpsSmoothed.ToString("F1") + "  elapsed: " + _elapsed.ToString("F1") + "s");
    }
}
