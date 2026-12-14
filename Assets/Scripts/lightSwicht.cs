using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class lightSwicht : MonoBehaviour
{
    [Header("Luces")]
    [SerializeField] List<GameObject> lights = new List<GameObject>();
    [SerializeField] InputAction lightSwitchAction;
    [SerializeField] Canvas interCanvas;

    private bool playerInZone = false;
    private Script_move playerScript;

    private void Start()
    {
        // Oculta el aviso al iniciar la escena
        if (interCanvas != null)
        {
            interCanvas.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        lightSwitchAction.Enable();
    }

    private void OnDisable()
    {
        lightSwitchAction.Disable();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = true;

            // Muestra el mensaje "Presiona E"
            if (interCanvas != null)
            {
                interCanvas.gameObject.SetActive(true);
            }

            if (playerScript == null)
            {
                playerScript = other.GetComponentInParent<Script_move>();
                if (playerScript == null)
                {
                    playerScript = other.GetComponentInChildren<Script_move>();
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = false;

            // Oculta el mensaje al alejarse
            if (interCanvas != null)
            {
                interCanvas.gameObject.SetActive(false);
            }
        }
    }

    private void Update()
    {
        if (playerInZone && lightSwitchAction.WasPressedThisFrame())
        {
            foreach (GameObject l in lights)
            {
                if (l != null)
                {
                    l.SetActive(!l.activeSelf);
                }
            }

            if (playerScript != null)
            {
                playerScript.PlayApplause();
            }
        }
    }
}