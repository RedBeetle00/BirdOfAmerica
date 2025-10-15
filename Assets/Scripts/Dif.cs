using UnityEngine;
using UnityEngine.UI;
using GameUnivers;

public class Dif : MonoBehaviour
{
    public Text scoreText;
    private string show;
    public void showDif()
    {
        if (GameUniversal.scoreMult == 0)
        {
            show = "Hard";
        }
        if (GameUniversal.scoreMult == 1)
        {
            show = "Normal";
        }
        if (GameUniversal.scoreMult == 2)
        {
            show = "Easy";
        }
        scoreText.text = show;
        Debug.Log(GameUniversal.scoreMult);
    }
}