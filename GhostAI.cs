using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class GhostAI : MonoBehaviour
{
    [Header("AI Targets")]
    public Transform player;              
    public Transform[] patrolWaypoints;   

    [Header("AI Jarak Logik")]
    public float chaseRange = 8f;         
    public float attackRange = 1.5f;      

    [Header("Audio Setup (Boleh Kosong)")]
    public AudioSource audioSource3D; 
    public AudioSource audioSource2D; 
    [Space]
    public AudioClip walkClip;
    public AudioClip spotStingClip;   
    public AudioClip runClip;
    public AudioClip caughtClip;      

    private NavMeshAgent agent;
    private Animator anim;
    private int currentWaypointIndex;

    private enum GhostState { Walk = 0, Idle = 1, Run = 2 }
    private GhostState currentState;
    private GhostState lastState;
    private bool isChasing = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        
        currentState = GhostState.Walk;
        lastState = currentState;
        
        PlayStateAudio(currentState);

        if (patrolWaypoints != null && patrolWaypoints.Length > 0 && agent != null && agent.isOnNavMesh)
        {
            agent.destination = patrolWaypoints[currentWaypointIndex].position;
        }
    }

    void Update()
    {
        if (player == null || agent == null || !agent.isOnNavMesh) return;

        // PERBAIKAN UTAMA: Jika sedang dalam fase kaget (Idle), biarkan selesai dulu, jangan diinterupsi!
        if (currentState == GhostState.Idle) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // --- STATE MACHINE MACHINE LOGIC ---
        
        // 1. Kondisi Menangkap (GAME OVER)
        if (distanceToPlayer <= attackRange)
        {
            TriggerGameOver();
            return;
        }
        // 2. Kondisi Pertama Kali Melihat Player (KAGET SEBENTAR)
        else if (distanceToPlayer <= chaseRange && !isChasing)
        {
            StartCoroutine(SpotPlayerRoutine());
            return;
        }
        // 3. Kondisi Mengejar (RUN)
        else if (isChasing)
        {
            currentState = GhostState.Run;
            agent.isStopped = false;
            agent.speed = 4.5f; 
            agent.destination = player.position;

            // Jika pemain berhasil kabur sangat jauh, hantu kembali patroli
            if (distanceToPlayer > chaseRange * 1.5f)
            {
                isChasing = false;
                currentState = GhostState.Walk;
            }
        }
        // 4. Kondisi Patroli biasa (WALK)
        else
        {
            currentState = GhostState.Walk;
            agent.isStopped = false;
            agent.speed = 2.5f;

            if (!agent.pathPending && agent.remainingDistance < 0.5f)
            {
                GoToNextWaypoint();
            }
        }

        // Deteksi perubahan state untuk animasi & audio
        if (currentState != lastState)
        {
            UpdateAnimator();
            PlayStateAudio(currentState);
            lastState = currentState;
        }
    }

    IEnumerator SpotPlayerRoutine()
    {
        currentState = GhostState.Idle;
        isChasing = true; 

        // Hentikan pergerakan agen dengan aman
        agent.velocity = Vector3.zero;
        agent.isStopped = true; 
        
        UpdateAnimator();
        PlayStateAudio(GhostState.Idle);

        // Jeda waktu hantu mematung menatap player (1.5 detik)
        yield return new WaitForSeconds(1.5f); 

        // Bangun dari kaget, langsung kunci ke state RUN untuk mengejar
        agent.isStopped = false; 
        currentState = GhostState.Run;
        lastState = GhostState.Run;
        UpdateAnimator();
        PlayStateAudio(GhostState.Run);
    }

    void GoToNextWaypoint()
    {
        if (patrolWaypoints == null || patrolWaypoints.Length == 0) return;
        
        // Proteksi jika ada element waypoint yang kosong (None) di Inspector
        if (patrolWaypoints[currentWaypointIndex] == null) return;

        currentWaypointIndex = (currentWaypointIndex + 1) % patrolWaypoints.Length;
        agent.destination = patrolWaypoints[currentWaypointIndex].position;
    }

    void UpdateAnimator()
    {
        if (anim != null)
        {
            anim.SetInteger("GhostState", (int)currentState);
        }
    }

    void PlayStateAudio(GhostState state)
    {
        if (audioSource3D == null) return; // Pengaman jika AudioSource belum dipasang

        audioSource3D.Stop();

        switch (state)
        {
            case GhostState.Walk:
                if (walkClip != null)
                {
                    audioSource3D.clip = walkClip;
                    audioSource3D.loop = true;
                    audioSource3D.Play();
                }
                break;

            case GhostState.Idle:
                if (audioSource2D != null && spotStingClip != null)
                {
                    audioSource2D.PlayOneShot(spotStingClip, 1.0f); 
                }
                break;

            case GhostState.Run:
                if (runClip != null)
                {
                    audioSource3D.clip = runClip;
                    audioSource3D.loop = true;
                    audioSource3D.Play();
                }
                break;
        }
    }

    void TriggerGameOver()
    {
        if (agent != null)
        {
            agent.velocity = Vector3.zero;
            agent.enabled = false;
        }

        if (audioSource3D != null) audioSource3D.Stop();

        if (audioSource2D != null && caughtClip != null && !audioSource2D.isPlaying)
        {
            audioSource2D.PlayOneShot(caughtClip, 1.0f);
        }

        Debug.Log("PLAYER TERTANGKAP! Game Over.");
        
        // Mencari script Game Over Trigger secara otomatis untuk memunculkan Panel UI Kematian
        GameOverTrigger got = GetComponent<GameOverTrigger>();
        if (got != null)
        {
            // Memicu fungsi internal bawaan GameOverTrigger.cs
            // (Pastikan objek GameOverPanel sudah kamu isi di komponen GameOverTrigger)
            got.SendMessage("ExecuteGameOver", SendMessageOptions.DontRequireReceiver);
        }

        this.enabled = false; 
    }
}