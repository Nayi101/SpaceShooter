using TMPro;
using Unity.Tutorials.Editor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [Header("Controllers")]
    [SerializeField] TwinBee player;
    [SerializeField] EnemyInstantiator enemyInstantiator;

    [Header("Menu")]
    [SerializeField] GameObject gameOverMenu;
    [SerializeField] GameObject playerScore;

    [Header("Lifes and progress")]
    [SerializeField] GameObject lifes;
    private int actualLifes;
    [SerializeField] int totalLifes=3;
    [SerializeField] TextMeshProUGUI progressText;
    private int progress;

    [Space]
    public bool stopGame=true;

    void Start()
    {
        StartGame();
    }
    public void StartGame()
    {
        actualLifes = totalLifes;
        progress = 0;
        progressText.text =progress.ToString();
        //Poner todos los corazones visibles
        for (int i = 0; i < lifes.transform.childCount; i++)
        {
            lifes.transform.GetChild(i).gameObject.SetActive(true);
        }

        Time.timeScale = 1f;

        Enemy[] enemy = FindObjectsByType<Enemy>();
        if (enemy != null)
        {
            for(int i=0; i<enemy.Length;i++)
            {
                enemy[i].gameObject.SetActive(false);
                Destroy(enemy[i], 0);
            }
        }

        gameOverMenu.SetActive(false);
        stopGame = false;
    }

    void Update()
    {
        
    }

    public void LoseLife()
    {
        actualLifes--;
        Debug.Log(actualLifes);
        if (actualLifes >= 0)
        {
            lifes.transform.GetChild(actualLifes).gameObject.SetActive(false);
        }
        if (actualLifes <= 0)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        Debug.Log("GameOver");
        gameOverMenu.SetActive(true);
        stopGame = true;
        playerScore.GetComponent<TextMeshProUGUI>().text = progress.ToString();

        Time.timeScale = 0f; // Detiene el tiempo del juego
    }

    public void IncreaseProgress() {
        progress++;
        progressText.text = progress.ToString();
    }
}
