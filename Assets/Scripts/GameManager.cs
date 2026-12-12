using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour

{
    [Header("Win")]
    public GameObject winUI; 
    
    [Header("Next Level")]
    public GameObject nextLevelUI;
    
    public void TriggerWin()
    {
        winUI.SetActive(true);
    
    }

    public void TriggerNextLevel()
    {
        nextLevelUI.SetActive(true);
    }
    
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextLevel()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
    }
    
}