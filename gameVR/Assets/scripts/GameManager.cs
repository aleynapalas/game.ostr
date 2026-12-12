using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Text scoreText;
    public Text levelText;
    public Text levelIntroText;
    public GameObject winPanel;
    public Text winTitleText;
    public Text scoreResultText;
    public Text nextLevelText;
    public GameObject nextButton;

    private int score = 0;
    private int totalCoins = 0;
    private string levelName;

    void Start()
    {
        levelName = "Level " + (SceneManager.GetActiveScene().buildIndex + 1);
        totalCoins = GameObject.FindGameObjectsWithTag("Coin").Length;

        levelText.text = levelName;
        levelIntroText.text = levelName;
        levelIntroText.gameObject.SetActive(true);
        Invoke("HideIntro", 2f);

        UpdateScoreUI();
    }

    void HideIntro()
    {
        levelIntroText.gameObject.SetActive(false);
    }

    void UpdateScoreUI()
    {
        scoreText.text = "Score: " + score + "/" + totalCoins;
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }
    public void FinishLevel()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        bool isLastLevel = next >= SceneManager.sceneCountInBuildSettings;

        levelIntroText.gameObject.SetActive(false);
        winPanel.SetActive(true);

        winTitleText.text = isLastLevel ? "Congratulations, You Win!" : "Congratulations!";
        scoreResultText.text = levelName + " Complete\nScore: " + score + "/" + totalCoins;

        nextButton.SetActive(!isLastLevel);
        nextLevelText.gameObject.SetActive(!isLastLevel);
        nextLevelText.text = "Next: Level " + (next + 1);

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