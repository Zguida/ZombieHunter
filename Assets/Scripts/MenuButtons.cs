using StarterAssets;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public StarterAssetsInputs inputs;
    public GameObject GameOverUI;
    
    public void PlayGame()
    {
        SceneManager.LoadScene("LevelOne");
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    
    public void QuitGame()
    {
        Application.Quit();
    }

    public void ResetScene()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentScene);
        GameOverUI.SetActive(false);
        inputs.cursorInputForLook = true;
        inputs.cursorLocked = false;
        Time.timeScale = 1f;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

}
