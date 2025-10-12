using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    bool gameHasEnded = false;
    public GameObject completeLevelUI;
    public void CompleteLevel(){
        Debug.Log("Level Won");
        completeLevelUI.SetActive(true);
    }
    public Text gameOverText;
 public void EndGame(){
    if(gameHasEnded)
        return;
    
    if(gameOverText != null)
        gameOverText.text = "Game Over";
    
    Debug.Log("Game Over");
    gameHasEnded = true;
    StartCoroutine(RestartAfterDelay());
}

IEnumerator RestartAfterDelay(){
    yield return new WaitForSeconds(0.7f);
    
    if(gameOverText != null)
        gameOverText.text = "";
    
    Restart();
}
    void Restart(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}