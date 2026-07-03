using UnityEngine;

public class WinTrigger : MonoBehaviour
{
    [Header("Win UI Setup")]
    public GameObject winPanel; // Tempat menaruh WinPanel dari Canvas

    private void OnTriggerEnter(Collider other)
    {
        // KONDISI MUTLAK: Hanya aktif jika yang menabrak adalah Player DAN buku sudah lengkap 7/7
        if (other.CompareTag("Player") && BookCollector.Instance.booksCollected >= BookCollector.Instance.totalBooks)
        {
            TriggerWin();
        }
    }

    void TriggerWin()
    {
        Debug.Log("Selamat! Kamu berhasil lolos dari laboratorium!");
        
        if (winPanel != null)
        {
            winPanel.SetActive(true); // Memunculkan layar kemenangan
        }

        // Hentikan permainan dan munculkan kursor mouse
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}