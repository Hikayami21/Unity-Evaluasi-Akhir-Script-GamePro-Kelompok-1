using UnityEngine;

public class GameOverTrigger : MonoBehaviour
{
    [Header("UI Reference")]
    public GameObject gameOverPanel;

    [Header("Audio Settings")]
    public AudioSource ghostAudioSource; // Slot untuk menyeret 3D_Audio_Source hantu
    public AudioClip caughtClip;         // Slot untuk memasukkan sound tertangkap/jumpscare

    private void OnTriggerEnter(Collider other)
    {
        // Cek apakah yang menabrak/menyentuh hantu adalah Player
        if (other.CompareTag("Player"))
        {
            TriggerGameOver();
        }
    }

    void TriggerGameOver()
    {
        // 1. EKSEKUSI SUARA: Matikan suara lari, mainkan suara ketangkap
        if (ghostAudioSource != null && caughtClip != null)
        {
            ghostAudioSource.Stop(); // Hentikan sound run/chase secara instan
            ghostAudioSource.PlayOneShot(caughtClip); // Putar sound jumpscare/caught
        }

        // 2. Munculkan panel UI Game Over di layar
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // 3. Bebaskan kursor mouse agar pemain bisa mengklik tombol Retry/Menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 4. Bekukan waktu dunia game
        Time.timeScale = 0f;
    }
}