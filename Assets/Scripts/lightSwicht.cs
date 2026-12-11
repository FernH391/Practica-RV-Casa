using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class lightSwicht : MonoBehaviour
{
    [Header("Luces")]
    [SerializeField] List<GameObject> lights = new List<GameObject>();
    [SerializeField] InputAction lightSwitchAction;
    [SerializeField] Canvas interCanvas;
    
    [Header("AudiosFX")]
    [SerializeField] AudioSource med;

    private bool playerInZone = false;

    private void OnEnable()
    {
        lightSwitchAction.Enable();
    }

    private void OnDisable() // Corregido (antes decía Oisable)
    {
        lightSwitchAction.Disable();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = false;
        }
    }

    private void Update()
    {
        // Leemos el input en Update para no perder ningún frame de pulsación
        if (playerInZone && lightSwitchAction.WasPressedThisFrame())
        {
            foreach (GameObject l in lights)
            {
                if (l != null)
                {
                    // Invierte el estado actual: si está encendida la apaga, y viceversa
                    l.SetActive(!l.activeSelf);
                }
            }
        }
    }
}