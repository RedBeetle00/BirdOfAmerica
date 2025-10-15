using UnityEngine;
using GameUnivers;

public class killbbird : MonoBehaviour
{
    void Update()
    {
        if (GameUniversal.score >= 20)
        {
            Destroy(gameObject);
        }
    }
}