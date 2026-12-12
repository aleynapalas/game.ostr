using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Text scoreText;
    public GameObject winPanel;
    public Text winTitleText;
    public Text scoreResultText;
    public GameObject nextButton;

    private int score = 0;

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Score: " + score;
    }

    public void FinishLevel()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        bool isLastLevel = next >= SceneManager.sceneCountInBuildSettings;

        winPanel.SetActive(true);
        scoreResultText.text = "Score: " + score;

        if (isLastLevel)
        {
            winTitleText.text = "You Win!";
            nextButton.SetActive(false);
        }
        else
        {
            winTitleText.text = "Congratulations!";
            nextButton.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}