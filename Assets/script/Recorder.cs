using System.Collections.Generic;
using UnityEngine;

// Keeps all recordings in memory. Do not attach it to any object.
public static class Recorder
{
    public struct Hit { public float time; public AudioClip clip; }
    public class Recording { public string name; public List<Hit> hits = new List<Hit>(); }

    public static List<Recording> recordings = new List<Recording>();
    static Recording current;
    static float startTime;
    static int count;

    public static bool IsRecording { get { return current != null; } }

    public static void StartRecording(string instrument)
    {
        count++;
        current = new Recording { name = instrument + " " + count };
        startTime = Time.time;
    }

    public static void Add(AudioClip clip)
    {
        if (current != null)
            current.hits.Add(new Hit { time = Time.time - startTime, clip = clip });
    }

    public static void StopRecording()
    {
        if (current != null && current.hits.Count > 0) recordings.Add(current);
        current = null;
    }
}
