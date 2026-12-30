using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class MixingTable : MonoBehaviour
{
    public Transform player;
    public MonoBehaviour playerMovement;
    public float range = 3f;

    AudioSource source;
    bool open;

    void Start()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
    }

    bool IsNear()
    {
        return Vector3.Distance(player.position, transform.position) < range;
    }

    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame && (open || IsNear()))
        {
            open = !open;
            playerMovement.enabled = !open;
            Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = open;
            if (!open) StopPlayback();
        }
    }

    void StopPlayback()
    {
        StopAllCoroutines();
        source.Stop();
    }

    IEnumerator PlayRecording(Recorder.Recording recording)
    {
        float start = Time.time;
        foreach (Recorder.Hit hit in recording.hits)
        {
            while (Time.time - start < hit.time) yield return null;
            source.PlayOneShot(hit.clip);
        }
    }

    void OnGUI()
    {
        if (!open)
        {
            if (IsNear())
                GUI.Box(new Rect(Screen.width / 2 - 150, Screen.height - 80, 300, 30), "Press E to use the mixing table");
            return;
        }

        GUILayout.BeginArea(new Rect(Screen.width / 2 - 180, 60, 360, Screen.height - 120), GUI.skin.box);
        GUILayout.Label("My recordings (E to close)");

        if (Recorder.recordings.Count == 0)
            GUILayout.Label("No recordings yet. Play the drums and press R.");

        for (int i = 0; i < Recorder.recordings.Count; i++)
        {
            Recorder.Recording recording = Recorder.recordings[i];
            GUILayout.BeginHorizontal();
            GUILayout.Label(recording.name);
            if (GUILayout.Button("Play", GUILayout.Width(70)))
            {
                StopPlayback();
                StartCoroutine(PlayRecording(recording));
            }
            if (GUILayout.Button("Delete", GUILayout.Width(70)))
            {
                StopPlayback();
                Recorder.recordings.RemoveAt(i);
                GUILayout.EndHorizontal();
                break;
            }
            GUILayout.EndHorizontal();
        }

        if (GUILayout.Button("Stop")) StopPlayback();
        GUILayout.EndArea();
    }
}
