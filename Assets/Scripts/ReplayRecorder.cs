using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ParkourPlayerController))]
public class ReplayRecorder : MonoBehaviour
{
    public bool recording = true;
    public bool autoStartRecording = true;
    public KeyCode toggleRecordKey = KeyCode.F9;
    public KeyCode playBackKey = KeyCode.F10;

    class FrameData { public float t; public Vector3 pos; public Quaternion rot; public Vector3 vel; public string action; }

    List<FrameData> frames = new List<FrameData>();
    ParkourPlayerController player;
    float startTime;

    void OnEnable() { ParkourPlayerController.OnPlayerAction += HandleAction; }
    void OnDisable() { ParkourPlayerController.OnPlayerAction -= HandleAction; }

    void Start()
    {
        player = GetComponent<ParkourPlayerController>();
        if (autoStartRecording) StartRecording();
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleRecordKey))
        {
            if (recording) StopRecording(); else StartRecording();
        }
        if (Input.GetKeyDown(playBackKey))
        {
            StartCoroutine(PlaybackCoroutine());
        }

        if (recording)
        {
            var f = new FrameData()
            {
                t = Time.time - startTime,
                pos = transform.position,
                rot = transform.rotation,
                vel = player.GetVelocity(),
                action = "" // filled by events
            };
            frames.Add(f);
        }
    }

    void HandleAction(string action)
    {
        if (!recording || frames.Count == 0) return;
        frames[frames.Count - 1].action = action;
    }

    public void StartRecording()
    {
        frames.Clear();
        recording = true;
        startTime = Time.time;
        Debug.Log("Recording started");
    }

    public void StopRecording()
    {
        recording = false;
        Debug.Log($"Recording stopped. Frames: {frames.Count}");
    }

    System.Collections.IEnumerator PlaybackCoroutine()
    {
        if (frames.Count < 2) yield break;
        Debug.Log("Playback started");
        // disable player control during playback
        var controller = GetComponent<CharacterController>();
        controller.enabled = false;

        for (int i = 0; i < frames.Count; i++)
        {
            transform.position = frames[i].pos;
            transform.rotation = frames[i].rot;
            // optional: handle actions (spawn effects, etc.)
            yield return null;
        }

        controller.enabled = true;
        Debug.Log("Playback finished");
    }

    // Exposes frames for exporter
    public List<(float t, Vector3 pos, Quaternion rot, Vector3 vel, string action)> GetFrames()
    {
        var outList = new List<(float, Vector3, Quaternion, Vector3, string)>();
        foreach (var f in frames) outList.Add((f.t, f.pos, f.rot, f.vel, f.action));
        return outList;
    }
}
