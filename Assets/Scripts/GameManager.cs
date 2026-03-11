using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static int coins = 0;
    public int coinsNeeded = 5;

    public TextMeshProUGUI coinText;
    public GameObject winText;
    public GameObject loseText;

    void Start()
    {
        UpdateCoinText();
    }

    public void AddCoin()
    {
        coins++;
        UpdateCoinText();
    }

    void UpdateCoinText()
    {
        coinText.text = "Coins: " + coins + " / " + coinsNeeded;
    }

    public bool CanWin()
    {
        return coins >= coinsNeeded;
    }

    public void WinGame()
    {
        winText.SetActive(true);
        Time.timeScale = 0;
    }

    public void LoseGame()
    {
        loseText.SetActive(true);
        Time.timeScale = 0;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}