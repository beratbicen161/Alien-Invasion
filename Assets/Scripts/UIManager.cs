using TMPro;

using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI collectableAmountText;
    [SerializeField] Transform healthBar;
    [SerializeField] PlayerController player;
    [Space]
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject winPanel;
    [SerializeField] GameObject losePanel;

    private void Awake()
    {
        if (Time.timeScale <= 0) { Time.timeScale = 1; }
    }
    private void Start()
    {
        RefreshCollectables();
    }

    public void RefreshCollectables()
    {
        collectableAmountText.text = player.collectableAmount.ToString();
    }

    private void Update()
    {
        RefreshHealthBar();
        PauseGame();
        LoseGame();
        WinGame();
    }

     void RefreshHealthBar()
    {
        float percent;
        percent = player.currentHealth / player.maxHealth;
        healthBar.localScale = new Vector3(percent, 1, 1);
    }

    void PauseGame()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (player.currentHealth > 0 && player.collectableAmount < player.winAmount)
            {
                if (!pausePanel.activeSelf)
                {
                    pausePanel.SetActive(true);
                    Time.timeScale = 0;
                    return;
                }
                else
                {
                    UnpauseGame();
                }
            }
        }
    }

    public void UnpauseGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1;
    }
    void LoseGame()
    {
        if (player.currentHealth <= 0)
        {
            Time.timeScale = 0;
            losePanel.SetActive(true);
        }
    }

    void WinGame()
    {
        
        if (player.collectableAmount == player.winAmount)
        {
            
            Time.timeScale = 0;
            winPanel.SetActive(true);
        }
    }

}