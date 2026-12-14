using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void Jugar()
    {
        if (AudioManager.instance != null) AudioManager.instance.PlayClick();
        SceneManager.LoadScene("Nivel 1");
    }
}