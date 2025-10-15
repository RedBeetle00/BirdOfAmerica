using GameUnivers;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Jumpptiz : MonoBehaviour
{
    public float jumpForce = 5f;
    static public Rigidbody2D rb;
    private InputAction jumpAction;
    public AudioSource america;
    public GameObject neotkasatsa;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        jumpAction = InputSystem.actions.FindAction("Up");
        america = GetComponent<AudioSource>();
    }

    void Update()
    {
        Debug.Log(GameUniversal.score);
        if (jumpAction.WasPressedThisFrame())
        {
            Jump();
            america.Play();
        }
        if (transform.position.y > 10 | transform.position.y < -12 )
        {
            SceneManager.LoadScene("OpenScreen");
        }
        if (GameUniversal.score == 20 & GameUniversal.nine == false)
        {
            neotkasatsa.SetActive(true);
        }
        if (GameUniversal.score != 20 | GameUniversal.nine == true)
        {
            neotkasatsa.SetActive(false);
        }
    }
    void Jump()
    {
        rb.linearVelocity = Vector2.up * jumpForce;
    }
}