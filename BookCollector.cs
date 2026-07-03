using UnityEngine;
using TMPro; // <-- PASTIKAN TULISANNYA SEPERTI INI (huruf 'o' kecil)

public class BookCollector : MonoBehaviour
{
    public static BookCollector Instance { get; private set; }

    [Header("Game Progress")]
    public int booksCollected = 0;
    public int totalBooks = 7;

    [Header("UI Reference")]
    public TextMeshProUGUI bookCounterText;

    [Header("Door Reference")]
    public DoorScript exitDoorScript; // Hubungkan ke Door_Hinge_03

    private bool isDoorAlreadyOpened = false; // Pengunci agar tidak memicu pintu berkali-kali

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddBook(GameObject bookObject)
    {
        booksCollected++;
        UpdateUI();
        
        Destroy(bookObject); 

        // KONDISI AMAN: Pintu hanya terbuka jika buku BENAR-BENAR sudah sama atau lebih dari totalBooks (7)
        if (booksCollected >= totalBooks && !isDoorAlreadyOpened)
        {
            isDoorAlreadyOpened = true; // Kunci aktif
            Debug.Log("Buku lengkap! Membuka pintu keluar.");
            
            if (exitDoorScript != null)
            {
                exitDoorScript.ToggleDoor(); // Membuka pintu secara otomatis via DoorScript
            }
        }
    }

    void UpdateUI()
    {
        if (bookCounterText != null)
        {
            bookCounterText.text = "Buku: " + booksCollected + " / " + totalBooks;
        }
    }
}