using UnityEngine;
using UnityEngine.AI; // Wajib ditambahkan untuk mengontrol sistem navigasi AI

public class DoorScript : MonoBehaviour
{
    [Header("Door Settings")]
    public float openAngle = 90f; 
    public float speed = 3f;      
    
    private bool isOpen = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    // Referensi ke komponen NavMeshObstacle yang ada pada daun pintu
    private NavMeshObstacle navMeshObstacle;

    void Start()
    {
        closedRotation = transform.rotation;
        openRotation = closedRotation * Quaternion.Euler(0, openAngle, 0);

        // Otomatis mencari komponen NavMeshObstacle di objek ini atau anaknya
        navMeshObstacle = GetComponentInChildren<NavMeshObstacle>();
        
        // Kondisi awal game: pintu tertutup = Obstacle harus aktif menghalangi hantu
        if (navMeshObstacle != null)
        {
            navMeshObstacle.enabled = true;
        }
    }

    void Update()
    {
        if (isOpen)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, openRotation, Time.deltaTime * speed);
        }
        else
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, closedRotation, Time.deltaTime * speed);
        }
    }

    public void ToggleDoor()
    {
        isOpen = !isOpen;

        // MANIPULASI JALUR HANTU:
        if (navMeshObstacle != null)
        {
            // Jika pintu terbuka (isOpen = true), jalurnya terbuka (enabled = false)
            // Jika pintu tertutup (isOpen = false), jalurnya terblokir (enabled = true)
            navMeshObstacle.enabled = !isOpen;
        }
    }
}