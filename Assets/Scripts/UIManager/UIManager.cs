using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public bool isGameStop = false;

    public GameObject pausePanel;

    private GameManager gameManager;

    private void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    private void Start()
    {
        if (pausePanel) 
        {
            pausePanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            PausePanelOnOf();
    }

    public void PausePanelOnOf() 
    {
        if (gameManager.gameOver)
            return;

        isGameStop = !isGameStop;

        if (pausePanel) 
        {
            pausePanel.SetActive(isGameStop);

            if (SoundManager.instance) 
            {
                SoundManager.instance.fxEffectPlay(0);
                Time.timeScale = (isGameStop) ? 0 : 1;
            }
        }
    }

    public void rePlay() 
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
