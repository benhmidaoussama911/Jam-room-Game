using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DoorInteraction : MonoBehaviour
{
    bool playerNear;
    public string sceneToLoad = "MusicStudio";
    public string message = "Press E to enter";

    // The player walks into the zone
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<CharacterController>() != null) playerNear = true;
    }

    // The player leaves the zone
    void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<CharacterController>() != null) playerNear = false;
    }

    // Checks the E key every frame
    void Update()
    {
        if (playerNear && Keyboard.current.eKey.wasPressedThisFrame)
            SceneManager.LoadScene(sceneToLoad);
    }

    // Shows the message on screen
    void OnGUI()
    {
        if (playerNear)
            GUI.Box(new Rect(Screen.width / 2 - 100, Screen.height - 80, 200, 30), message);    }
}