using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class Darbouka : MonoBehaviour
{
    public AudioClip doum, tak, ka;
    public Camera darboukaCamera;
    public Transform player;
    public MonoBehaviour playerMovement;
    public GameObject playerBody;
    public float range = 2f;

    AudioSource source;
    bool playing;

    void Start()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        darboukaCamera.enabled = false;
    }

    bool IsNear()
    {
        return Vector3.Distance(player.position, transform.position) < range;
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;

        if (kb.eKey.wasPressedThisFrame && (playing || IsNear()))
        {
            playing = !playing;
            darboukaCamera.enabled = playing;
            playerMovement.enabled = !playing;
            playerBody.SetActive(!playing);
            if (!playing) Recorder.StopRecording();
        }

        if (!playing) return;

        if (kb.rKey.wasPressedThisFrame)
        {
            if (Recorder.IsRecording) Recorder.StopRecording();
            else Recorder.StartRecording("Darbouka");
        }

        if (kb.jKey.wasPressedThisFrame) Play(doum);
        if (kb.kKey.wasPressedThisFrame) Play(tak);
        if (kb.lKey.wasPressedThisFrame) Play(ka);
    }

    void Play(AudioClip clip)
    {
        source.PlayOneShot(clip);
        Recorder.Add(clip);
    }

    void OnGUI()
    {
        string text = playing ? "J: Doum   K: Tak   L: Ka   R: Record   E: Leave"
                    : IsNear() ? "Press E to play darbouka" : "";
        if (text != "")
            GUI.Box(new Rect(Screen.width / 2 - 200, Screen.height - 80, 400, 30), text);

        if (playing && Recorder.IsRecording)
            GUI.Box(new Rect(Screen.width / 2 - 100, 20, 200, 30), "RECORDING (R to stop)");
    }
}
