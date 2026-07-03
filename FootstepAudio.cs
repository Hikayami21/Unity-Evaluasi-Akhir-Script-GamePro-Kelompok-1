using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(Rigidbody))]
public class FootstepAudio : MonoBehaviour
{
    [Header("Footstep Timings")]
    public float walkStepInterval = 0.6f;
    public float runStepInterval = 0.35f; // Jeda lebih singkat karena kaki melangkah lebih cepat

    [Header("Audio Clips")]
    public AudioClip[] footstepClips;      // Masukkan beberapa variasi SFX langkah kaki agar tidak monoton

    private AudioSource audioSource;
    private Rigidbody rb;
    private float stepTimer;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
        
        // Memastikan Audio Source tersetting sebagai 2D untuk langkah kaki sendiri
        audioSource.spatialBlend = 0f; 
    }

    void Update()
    {
        // Menghitung kecepatan horizontal player (mengabaikan lompatan/jatuh pada sumbu Y)
        Vector3 horizontalVelocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);
        
        // Player dianggap melangkah jika bergerak di atas lantai (kecepatan > 0.1)
        if (horizontalVelocity.magnitude > 0.1f)
        {
            bool isRunning = Input.GetKey(KeyCode.LeftShift);
            float currentInterval = isRunning ? runStepInterval : walkStepInterval;

            stepTimer += Time.deltaTime;

            if (stepTimer >= currentInterval)
            {
                PlayFootstepSound();
                stepTimer = 0f;
            }
        }
        else
        {
            // Reset timer jika player berhenti diam
            stepTimer = currentIntervalTimeNeeded(); 
        }
    }

    void PlayFootstepSound()
    {
        if (footstepClips.Length == 0) return;

        // Memilih clip secara acak dari array agar suara langkah bervariasi
        int randomIndex = Random.Range(0, footstepClips.Length);
        audioSource.clip = footstepClips[randomIndex];
        
        // Putar suara sekali
        audioSource.PlayOneShot(audioSource.clip);
    }

    float currentIntervalTimeNeeded()
    {
        return Input.GetKey(KeyCode.LeftShift) ? runStepInterval : walkSpeedInterval();
    }
    
    // Shortcut pembantu penyeimbang nilai awal timer
    float walkSpeedInterval() { return walkStepInterval; }
}