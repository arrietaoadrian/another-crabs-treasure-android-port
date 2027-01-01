using System;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;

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

        LoadHotUpdate();
    }

    private void LoadHotUpdate()
    {
#if !UNITY_EDITOR
        try
        {
            string path = Path.Combine(Application.streamingAssetsPath, "HotUpdate.dll.bytes");
            if (!File.Exists(path))
            {
                _hotUpdateResult = "HotUpdate.dll.bytes missing";
                return;
            }
            Assembly asm = Assembly.Load(File.ReadAllBytes(path));
            Type type = asm.GetType("Hello");
            MethodInfo method = type != null ? type.GetMethod("Run", BindingFlags.Public | BindingFlags.Static) : null;
            _hotUpdateResult = method != null ? "HotUpdate: " + method.Invoke(null, null) : "Hello.Run not found";
        }
        catch (Exception ex)
        {
            _hotUpdateResult = "HotUpdate error: " + ex.GetType().Name + ": " + ex.Message;
        }
#else
        _hotUpdateResult = "HotUpdate skipped in Editor";
#endif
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
