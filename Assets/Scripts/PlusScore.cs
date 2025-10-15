using UnityEngine;
using GameUnivers;
public class PlusScore : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        GameUniversal.score += GameUniversal.scoreMult + 1;
    }
}