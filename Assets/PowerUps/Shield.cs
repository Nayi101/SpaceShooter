using Unity.VisualScripting;
using UnityEngine;

public class Shield : PowerUp
{
    private GameObject player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        transform.GetChild(0).transform.position = player.transform.position;
        transform.GetChild(0).gameObject.SetActive(false);
    }


    void Update()
    {
        if (!isActive)
        {
            transform.position += Vector3.up * Time.deltaTime * speed;
        }
        else
        {
            transform.GetChild(0).gameObject.SetActive(true);
            transform.GetChild(0).transform.position = player.transform.position;
        }
    }
}
