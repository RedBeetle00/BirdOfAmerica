using UnityEngine;
using UnityEngine.SceneManagement;
using GameUnivers;
public class ButtonActions : MonoBehaviour
{
    public void LoadScene()
    {
        GameUniversal.nine = false;
        GameUniversal.score = 0;
        SceneManager.LoadScene("SomeGame");
    }

    public void EnterTheMenu()
    {
        SceneManager.LoadScene("OpenScreen");
    }
    public void NineEleven()
    {
        GameUniversal.nine = true;
    }
    public void ChangeDif()
    {
        if (GameUniversal.scoreMult >= 2)
        {
            GameUniversal.scoreMult = 0;
        }
        else
        {
            GameUniversal.scoreMult += 1;
        }
    }
}