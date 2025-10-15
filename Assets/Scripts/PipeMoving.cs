using UnityEngine;
using GameUnivers;

public class PipeMoving : MonoBehaviour
{
    public float pipeSpeed = 6f;
    private float deadZone = 25f;
    private float speedMultiplier = 1f;
    void Start()
    {
        
    }

    void Update()
    {
        if (GameUniversal.score >= 10 & GameUniversal.score < 20)
        {
            speedMultiplier = 1.7f;
        }
        if (GameUniversal.score >= 20)
        {
            speedMultiplier = 2.5f;
        }
        transform.position += (Vector3.right * pipeSpeed) * speedMultiplier * Time.deltaTime;
        if (transform.position.x > deadZone)
        {
            Destroy(gameObject);
        }
    }
}