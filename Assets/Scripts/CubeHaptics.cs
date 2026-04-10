using System.Collections;
using UnityEngine;

public class CubeHaptics : MonoBehaviour
{
    public AudioSource soundToPlay;
    [Header("Haptic Settings")]
    [Range(0f, 1f)] public float frequency = 0.5f; // How fast it vibrates
    [Range(0f, 1f)] public float amplitude = 0.5f; // How hard it vibrates
    public float duration = 0.1f;                  // How long it lasts in seconds

    [Header("Which Controller?")]
    // Defaults to the Right controller, but you can change this in the Unity Inspector
    public OVRInput.Controller targetController = OVRInput.Controller.RTouch;

    // This built-in Unity function runs the exact frame another collider touches this object
    private void OnTriggerEnter(Collider other)
    {
        // Optional: You can check tags here to make sure ONLY the player's hand triggers it
        // if (other.CompareTag("Player")) 
        if (soundToPlay != null)
        {
            soundToPlay.Play();
        }

        StartCoroutine(TriggerVibration());
    }

    // A Coroutine lets us wait for a specific amount of time before executing the next line
    private IEnumerator TriggerVibration()
    {
        // 1. Turn the vibration on
        OVRInput.SetControllerVibration(frequency, amplitude, targetController);

        // 2. Wait for the set duration
        yield return new WaitForSeconds(duration);

        // 3. Turn the vibration off (CRUCIAL: otherwise it vibrates forever!)
        OVRInput.SetControllerVibration(0, 0, targetController);
    }
}