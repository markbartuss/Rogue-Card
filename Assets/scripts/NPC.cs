using UnityEngine;
using UnityEngine.InputSystem;

public class NPC : MonoBehaviour
{
    public RichPresence richPresence;
    public GameObject interactionUI;
    public Key interactKey = Key.E;

    private bool playerNearby = false;

    void Start()
    {
        interactionUI.SetActive(false);
    }
    void Update()
    {
        if (playerNearby && Keyboard.current != null)
        {
            if (Keyboard.current[interactKey].wasPressedThisFrame)
            {
                interactionUI.SetActive(true);
                Time.timeScale = 0f;

                if (richPresence != null)
                {
                    richPresence.SetFighting();
                }
            }
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            interactionUI.SetActive(false);
        }
    }
}