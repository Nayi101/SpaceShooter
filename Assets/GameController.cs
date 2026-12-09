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


    [SerializeField] GameObject lifes;
    private int actualLifes;
    [SerializeField] int totalLifes=3;

    public bool stopGame=true;

    void Start()
    {
        StartGame();
    }
    public void StartGame()
    {
        actualLifes = totalLifes;
        //Poner todos los corazones visibles
        for (int i = 0; i < lifes.transform.childCount; i++)
        {
            lifes.transform.GetChild(i).gameObject.SetActive(true);
        }

        Time.timeScale = 1f;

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

        Time.timeScale = 0f; // Detiene el tiempo del juego
    }
}
