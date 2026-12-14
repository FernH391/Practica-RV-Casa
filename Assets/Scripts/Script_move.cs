using UnityEngine;
using UnityEngine.InputSystem;

public class Script_move : MonoBehaviour
{
    [Header("InputSystem")]
    [SerializeField] InputActionReference moveValues;
    [SerializeField] InputActionReference mLook;

    [Header("Camera")]
    [SerializeField] Transform cameraTransform;

    [Header("Speeds")]
    [SerializeField] float speed = 5f;
    [SerializeField] float rotSpeed = 0.5f;
    [SerializeField] float gravity = -9.8f;

    [Header("AudioClips")]
    [SerializeField] AudioClip steps;
    [SerializeField] AudioClip applause;

    CharacterController characterController;
    AudioSource audioS;
    Vector2 moveTo;
    Vector2 mLookV;
    float verticalVelocity;
    float cameraRot = 0f;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();
        audioS = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        moveValues.action.Enable();
        mLook.action.Enable();
        moveValues.action.performed += MoveAction;
        moveValues.action.canceled += StopPlayer;
        mLook.action.performed += MouseMotion;
        mLook.action.canceled += MouseStop;
    }

    private void OnDisable()
    {
        moveValues.action.Disable();
        mLook.action.Disable();
        moveValues.action.performed -= MoveAction;
        moveValues.action.canceled -= StopPlayer;
        mLook.action.performed -= MouseMotion;
        mLook.action.canceled -= MouseStop;
    }

    private void MouseMotion(InputAction.CallbackContext obj) => mLookV = obj.ReadValue<Vector2>();
    private void MouseStop(InputAction.CallbackContext obj) => mLookV = Vector2.zero;
    private void MoveAction(InputAction.CallbackContext obj) => moveTo = obj.ReadValue<Vector2>();

    private void StopPlayer(InputAction.CallbackContext obj)
    {
        moveTo = Vector2.zero;
        if (audioS.isPlaying && audioS.clip == steps)
        {
            audioS.Stop();
            audioS.clip = null;
        }
    }

    // Método público que llamarán todos los interruptores
    public void PlayApplause()
    {
        if (applause != null && audioS != null)
        {
            audioS.PlayOneShot(applause);
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
    Rigidbody body = hit.collider.attachedRigidbody;

    // Si el objeto con el que chocamos no tiene Rigidbody o es cinemático, no hacer nada
    if (body == null || body.isKinematic)
        return;

    // Evitar empujar objetos hacia abajo cuando caminamos encima de ellos
    if (hit.moveDirection.y < -0.3f)
        return;

    // Calcular dirección horizontal de empuje y aplicar fuerza proporcional
    Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
    float fuerzaEmpuje = 2.0f;
    body.AddForce(pushDir * fuerzaEmpuje, ForceMode.Impulse);
    }

    void RotatePlayer()
    {
        float mouseX = mLookV.x * rotSpeed;
        float mouseY = mLookV.y * rotSpeed;

        transform.Rotate(Vector3.up * mouseX);

        cameraRot -= mouseY;
        cameraRot = Mathf.Clamp(cameraRot, -75f, 75f);
        cameraTransform.localRotation = Quaternion.Euler(cameraRot, 0, 0);
    }

    void Update()
    {
        RotatePlayer();

        Vector3 direction = transform.right * moveTo.x + transform.forward * moveTo.y;

        if (characterController.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 finalVelocity = (direction * speed) + (Vector3.up * verticalVelocity);
        characterController.Move(finalVelocity * Time.deltaTime);

        // Reproducción de pasos solo al caminar en el suelo
        bool isMoving = moveTo.sqrMagnitude > 0.01f && characterController.isGrounded;

        if (isMoving)
        {
            if (audioS.clip != steps || !audioS.isPlaying)
            {
                audioS.clip = steps;
                audioS.loop = true;
                audioS.Play();
            }
        }
        else if (audioS.clip == steps)
        {
            audioS.Stop();
            audioS.clip = null;
        }
    }
}