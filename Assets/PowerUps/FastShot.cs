using System.Collections;
using UnityEngine;

public class FastShot : PowerUp
{
    private GameObject player;
    private bool hasStarted = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        if(!isActive)
        {
            transform.position += Vector3.up * Time.deltaTime * speed;
        }
       
        if(isActive && !hasStarted) {
            StartFastShot();
        }
    }

    private void StartFastShot()
    {
        hasStarted = true;
        StartCoroutine(InstantiateCoroutine());
    }

    IEnumerator InstantiateCoroutine()
    {
        while(true)
        {
            yield return new WaitForSeconds(0.2f);
            player.GetComponent<TwinBee>().SetMustShot(true);
        }
    }
}
