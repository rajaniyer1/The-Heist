using UnityEngine;
using TMPro;
public class PanelsManager : MonoBehaviour
{
    public GameObject startPanel;
    public GameObject gamePanel;
    public GameObject pausePanel;
    public GameObject endPanel;
    public GameObject losePanel;
    public GameManager gameManager;
    public TMP_Text orbText;
    public TMP_Text alertText;
    public TMP_Text livesText;
    bool paused = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPanel.SetActive(true);

        gamePanel.SetActive(false);

        pausePanel.SetActive(false);

        endPanel.SetActive(false);
        losePanel.SetActive(false);
        Time.timeScale = 0;

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            pause();
        }

        orbText.text = "ORBS: " + gameManager.orbsReturned + " /5";
        alertText.text = "SECURITY LEVEL: " + gameManager.alertLevel;
        livesText.text = "LIVES: " + gameManager.lives;
    }
    public void start()
    {
        startPanel.SetActive(false);
        gamePanel.SetActive(true);
        Time.timeScale = 1;
    }
    public void pause()
    {
        paused = !paused;

        pausePanel.SetActive(paused);

        if (paused)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }
    }
    public void win()
    {
        endPanel.SetActive(true);
        gamePanel.SetActive(false);
        Time.timeScale = 0;
    }
    public void lose()
    {
        losePanel.SetActive(true);
        gamePanel.SetActive(false);
        Time.timeScale = 0;
    }
    public void quit()
    {
        Application.Quit();
    }
}
