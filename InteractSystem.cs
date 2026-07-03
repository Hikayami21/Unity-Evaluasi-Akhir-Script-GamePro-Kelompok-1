using UnityEngine;
using TMPro;

public class InteractSystem : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactRange = 3f;      // Jarak maksimal interaksi
    public LayerMask interactLayer;       // Layer target (opsional)
    
    [Header("UI Reference")]
    public TextMeshProUGUI promptText;    // Teks instruksi (misal: "Tekan E")

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
        if (promptText != null) promptText.gameObject.SetActive(false);
    }

    void Update()
    {
        // Membuat Ray tepat di tengah-tengah layar kamera
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        // Tembakkan Raycast
        if (Physics.Raycast(ray, out hit, interactRange, interactLayer))
        {
            // Kasus 1: Menatap BUKU
            if (hit.collider.CompareTag("Book"))
            {
                ShowPrompt("Tekan [E] Ambil Buku");
                if (Input.GetKeyDown(KeyCode.E))
                {
                    BookCollector.Instance.AddBook(hit.collider.gameObject);
                }
            }
            // Kasus 2: Menatap PINTU BIASA
            else if (hit.collider.CompareTag("Door"))
            {
                ShowPrompt("Tekan [E] Buka/Tutup Pintu");
                if (Input.GetKeyDown(KeyCode.E))
                {
                    DoorScript door = hit.collider.GetComponentInParent<DoorScript>();
                    if (door != null) door.ToggleDoor();
                }
            }
            // Kasus 3: Menatap PINTU KELUAR (Exit Door) -> PERBAIKAN DI SINI
            else if (hit.collider.CompareTag("ExitDoor"))
            {
                // Cek sisa buku langsung ke BookCollector secara gaib
                int booksLeft = BookCollector.Instance.totalBooks - BookCollector.Instance.booksCollected;

                if (booksLeft <= 0)
                {
                    ShowPrompt("Pintu Terbuka! Silakan Keluar");
                }
                else
                {
                    ShowPrompt("Pintu Terkunci! Butuh " + booksLeft + " buku lagi.");
                }
            }
            // Jika menatap objek lain yang tidak punya Tag di atas
            else
            {
                HidePrompt();
            }
        }
        // Jika Raycast tidak mengenai objek apa pun di depannya
        else
        {
            HidePrompt();
        }
    }

    void ShowPrompt(string message)
    {
        if (promptText != null)
        {
            promptText.text = message;
            promptText.gameObject.SetActive(true);
        }
    }

    void HidePrompt()
    {
        if (promptText != null) promptText.gameObject.SetActive(false);
    }
}