using UnityEngine;
using UnityEngine.SceneManagement;

public class Sky : MonoBehaviour
{
    float skySpeed = 15;
    void Update()
    {
        transform.position += (Vector3.right * skySpeed) * Time.deltaTime;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        SceneManager.LoadScene("Gray");
    }
}