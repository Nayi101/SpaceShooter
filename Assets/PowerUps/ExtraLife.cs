using UnityEngine;

public class ExtraLife : PowerUp
{
    private GameController gameController;
    private bool extraLifeAdded = false;

    void Start()
    {
        GameObject gameControllerAux =GameObject.FindGameObjectWithTag("GameController");
        gameController = gameControllerAux.GetComponent<GameController>();
    }

    void Update()
    {
        if (move)
        {
            transform.position += Vector3.up * Time.deltaTime * speed;
        }
        else if(!move && !extraLifeAdded)
        {
            extraLifeAdded = true;
            gameController.GainLife();
        }
    }
    
}
