using UnityEngine;
using GameUnivers;
public class SpawnPipe : MonoBehaviour
{
    public GameObject pipe;
    public GameObject ussr;
    public GameObject sky;
    public float spawnRate = 3;
    private float timer = 0;
    public float heightOffset = 3f;

    void Update()
    {
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            float low = transform.position.y - heightOffset;
            float high = transform.position.y + heightOffset;
            Instantiate(pipe, new Vector3(transform.position.x, Random.Range(low, high), 0), transform.rotation);
            timer = 0;
        }
        if (GameUniversal.score >= 30 & GameUniversal.nine == false)
        {
            Instantiate(ussr, new Vector3(transform.position.x, 0, 0), Quaternion.Euler(0, 0, 90));
            Destroy(gameObject);
        }
        if (GameUniversal.score >= 30 & GameUniversal.nine == true)
        {
            Instantiate(sky, new Vector3(transform.position.x, 0, 0), Quaternion.Euler(0, 0, 0));
            Destroy(gameObject);
        }
    }
}