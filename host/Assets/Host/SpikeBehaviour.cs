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
        GUI.skin.label.fontSize = Mathf.Max(14, Screen.width / 50);
        GUI.Label(new Rect(20, 20, Screen.width - 40, Screen.height - 40),
            _status + "\n" + _hotUpdateResult + "\nFPS: " + _fpsSmoothed.ToString("F1") + "  elapsed: " + _elapsed.ToString("F1") + "s");
    }
}
