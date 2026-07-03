using UnityEngine;
using UnityEngine.SceneManagement; // Wajib untuk memanipulasi perpindahan scene game

public class MainMenu : MonoBehaviour
{
    void Start()
    {
        // Memastikan kursor mouse muncul dan bisa digerakkan saat berada di Main Menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Fungsi untuk tombol PLAY / RESTART
    public void PlayGame()
    {
        // Memulihkan kecepatan waktu dunia menjadi normal (mencegah bug game membeku saat restart)
        Time.timeScale = 1f;
        
        // Memuat scene nomor indeks 1 (GameScene utama kamu)
        SceneManager.LoadScene(1); 
    }

    // Fungsi untuk tombol KELUAR GAME
    public void QuitGame()
    {
        Debug.Log("Aplikasi ditutup (Hanya berfungsi saat game sudah di-build menjadi .exe)");
        Application.Quit();
    }

    // Fungsi opsional untuk kembali ke Main Menu dari dalam Game Over / Win Panel
    public void LoadMainMenuScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0); // Memuat scene nomor indeks 0 (Main Menu)
    }

    // Fungsi untuk kembali ke halaman Menu Utama (Scene Main Menu = indeks 0)
    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // PENTING BANGET: Mengembalikan waktu dunia menjadi normal!
                             // Karena saat Game Over waktu dibekukan (0f), jika tidak di-set ke 1f,
                             // halaman Main Menu kamu nanti akan ikut membeku/macet total.
                             
        SceneManager.LoadScene(0); // Memuat scene nomor indeks 0 (Main Menu)
    }

}