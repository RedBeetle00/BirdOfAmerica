using UnityEngine;
using UnityEngine.SceneManagement;

public class USSR : MonoBehaviour
{
    float ussrSpeed = 15;
    void Update()
    {
        transform.position += (Vector3.right * ussrSpeed) * Time.deltaTime;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        SceneManager.LoadScene("Win");
    }
}