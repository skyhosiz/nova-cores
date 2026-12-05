using UnityEngine;
using UnityEngine.SceneManagement; 

public class MainMenu : MonoBehaviour
{
    // ปุ่มเริ่มเกม
    public void StartGame()
    {
        SceneManager.LoadScene("Level1"); 
        
    }

    public void OpenSettings()
    {
        Debug.Log("Settings Clicked!");
    }

  
    public void QuitGame()
    {
        Debug.Log("Game Closed");
        Application.Quit(); 
    }
}
