using UnityEngine;
using GameUnivers;

public class killbird : MonoBehaviour
{
    void Update()
    {
        if (GameUniversal.score >= 10)
        {
            Destroy(gameObject);
        }
    }
}