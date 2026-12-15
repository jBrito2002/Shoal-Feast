using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Paneles")]
    public ControlsPanel controlsPanel;

    public void Jugar()
    {
        SceneManager.LoadScene("Nivel 1");
    }

    public void AbrirControles()
    {
        controlsPanel.Open();
    }

    public void CerrarControles()
    {
        if (controlsPanel != null) controlsPanel.Close();
    }

    public void Salir()
    {
#if UNITY_EDITOR
        // Application.Quit() no hace nada dentro del editor: aquí se detiene el modo Play.
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}