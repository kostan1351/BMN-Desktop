using System;
using System.Collections;
using System.IO;
using System.Reflection;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>Measures fixed camera views in a disposable benchmark player.</summary>
public sealed class PerformanceRun : MonoBehaviour
{
    private const string Output = "/private/tmp/bmn-perf-results";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        new GameObject("PerformanceRun").AddComponent<PerformanceRun>();
    }

    private IEnumerator Start()
    {
        Application.runInBackground = true;
        Application.targetFrameRate = -1;
        QualitySettings.vSyncCount = 0;
        Screen.SetResolution(1600, 1000, FullScreenMode.Windowed);
        foreach (var controller in FindObjectsByType<FlyingController>(FindObjectsSortMode.None))
        {
            controller.enabled = false;
            var body = controller.GetComponent<Rigidbody>();
            body.isKinematic = true;
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        yield return new WaitForSecondsRealtime(5);
        var camera = Camera.main;
        camera.transform.SetParent(null, true);
        var originalPosition = camera.transform.position;
        var originalRotation = camera.transform.rotation;
        var pipeline = (UniversalRenderPipelineAsset)QualitySettings.renderPipeline;
        var positions = new[] { originalPosition, new Vector3(650, 650, -500), new Vector3(200, 200, 250) };
        var names = new[] { "start", "overview", "close" };
        Directory.CreateDirectory(Output);
        File.WriteAllText(Output + "/hardware.txt", SystemInfo.operatingSystem + "\n" + SystemInfo.processorType + "\n" + SystemInfo.graphicsDeviceName + "\n" + SystemInfo.graphicsDeviceVersion + "\nUnity " + Application.unityVersion + "\nResolution " + Screen.width + "x" + Screen.height);
        using var writer = new StreamWriter(Output + "/frames.csv");
        writer.WriteLine("round,view,variant,width,height,frame_ms,draw_calls,batches,triangles,main_thread_ns,render_thread_ns");
        using var draws = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
        using var batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        using var triangles = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
        using var main = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread");
        using var render = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Render Thread");
        for (var round = 0; round < 2; round++)
        {
            for (var view = 0; view < positions.Length; view++)
            {
                camera.transform.position = positions[view];
                if (view == 0) camera.transform.rotation = originalRotation;
                else camera.transform.LookAt(new Vector3(0, 180, 316));
                var variants = round == 0 ? new[] { "baseline", "no_shadows", "optimized" } : new[] { "optimized", "baseline" };
                foreach (var variant in variants)
                {
                    Screen.SetResolution(1600, 1000, FullScreenMode.Windowed);
                    pipeline.shadowDistance = variant == "baseline" ? 900 : variant == "no_shadows" ? 0 : 300;
                    typeof(UniversalRenderPipelineAsset).GetField("m_SoftShadowQuality", BindingFlags.Instance | BindingFlags.NonPublic)
                        .SetValue(pipeline, variant == "optimized" ? SoftShadowQuality.Low : SoftShadowQuality.High);
                    yield return new WaitForSecondsRealtime(3);
                    var until = Time.realtimeSinceStartupAsDouble + 7;
                    while (Time.realtimeSinceStartupAsDouble < until)
                    {
                        yield return null;
                        writer.WriteLine(FormattableString.Invariant($"{round},{names[view]},{variant},{Screen.width},{Screen.height},{Time.unscaledDeltaTime * 1000:F4},{draws.LastValue},{batches.LastValue},{triangles.LastValue},{main.LastValue},{render.LastValue}"));
                    }
                    writer.Flush();
                    if (round == 0)
                    {
                        ScreenCapture.CaptureScreenshot(Output + "/" + names[view] + "-" + variant + ".png");
                        yield return new WaitForSecondsRealtime(1);
                    }
                }
            }
        }
        Application.Quit(0);
    }
}
