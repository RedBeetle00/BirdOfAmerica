using UnityEngine;
using UnityEngine.SceneManagement;
public class KillPipe : MonoBehaviour
{
    public AudioSource bum;
    public float timer = 1f;
    public float timeRemaining = 5f;
    public bool timerIsRunning;

    void Start()
    {
        bum = GetComponent<AudioSource>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        bum.Play();
        SceneManager.LoadScene("OpenScreen");
    }
}