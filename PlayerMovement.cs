using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 3.5f;
    public float runSpeed = 6.5f;       // Kecepatan saat lari (lebih kencang dari jalan)

    [Header("Look Settings")]
    public Camera playerCamera;
    public float lookSpeed = 2.0f;
    public float lookXLimit = 60.0f; 

    [Header("Running Effects (Dynamic FOV)")]
    public float normalFOV = 60f;       // FOV kamera saat jalan santai
    public float runFOV = 70f;          // FOV kamera melebar saat lari (efek panik)
    public float fovLerpSpeed = 8f;     // Kecepatan transisi perubahan FOV

    private Rigidbody rb;
    private float rotationX = 0;
    private bool isRunning = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        // Set FOV awal kamera
        if (playerCamera != null) playerCamera.fieldOfView = normalFOV;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // 1. ROTASI KAMERA (MOUSE LOOK)
        if (playerCamera != null)
        {
            rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
            playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
            
            float mouseX = Input.GetAxis("Mouse X") * lookSpeed;
            transform.Rotate(0, mouseX, 0);
        }

        // 2. LOGIKA DETEKSI LARI
        // Lari hanya aktif jika menekan Left Shift DAN Player sedang bergerak (tombol WASD ditekan)
        bool isMoving = Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0;
        isRunning = Input.GetKey(KeyCode.LeftShift) && isMoving;

        // 3. EFEK VISUAL PANDANGAN MELEBAR (FOV KICK)
        if (playerCamera != null)
        {
            float targetFOV = isRunning ? runFOV : normalFOV;
            playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFOV, Time.deltaTime * fovLerpSpeed);
        }
    }

    void FixedUpdate()
    {
        // Mengunci rotasi tubuh agar tidak terguling
        transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);

        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        // Menentukan kecepatan berdasarkan status lari
        float targetSpeed = isRunning ? runSpeed : walkSpeed;

        float moveDirectionX = Input.GetAxis("Horizontal") * targetSpeed;
        float moveDirectionY = Input.GetAxis("Vertical") * targetSpeed;

        Vector3 targetVelocity = (forward * moveDirectionY) + (right * moveDirectionX);
        targetVelocity.y = rb.velocity.y; 

        rb.velocity = targetVelocity;
    }
}