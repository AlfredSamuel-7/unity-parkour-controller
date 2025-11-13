using System.IO;
using System.Text;
using UnityEngine;

[RequireComponent(typeof(ReplayRecorder))]
public class TelemetryExporter : MonoBehaviour
{
    public string fileName = "telemetry.csv";
    public KeyCode exportKey = KeyCode.F11;

    ReplayRecorder recorder;

    void Start()
    {
        recorder = GetComponent<ReplayRecorder>();
    }

    void Update()
    {
        if (Input.GetKeyDown(exportKey))
        {
            Export();
        }
    }

    public void Export()
    {
        var frames = recorder.GetFrames();
        if (frames == null || frames.Count == 0)
        {
            Debug.LogWarning("No frames to export");
            return;
        }

        var sb = new StringBuilder();
        sb.AppendLine("time,pos_x,pos_y,pos_z,rot_x,rot_y,rot_z,rot_w,vel_x,vel_y,vel_z,action");

        foreach (var f in frames)
        {
            sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11}\n",
                f.Item1,
                f.Item2.x, f.Item2.y, f.Item2.z,
                f.Item3.x, f.Item3.y, f.Item3.z, f.Item3.w,
                f.Item4.x, f.Item4.y, f.Item4.z,
                string.IsNullOrEmpty(f.Item5) ? "None" : f.Item5.Replace(",", ";")
            );
        }

        string path = Path.Combine(Application.dataPath, fileName);
        File.WriteAllText(path, sb.ToString());
        Debug.Log($"Telemetry exported to: {path}");
    }
}
