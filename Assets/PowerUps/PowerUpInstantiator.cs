using UnityEngine;
using System.Collections;

public class PowerUpInstantiator : MonoBehaviour
{
    [SerializeField] PowerUp[] powerUpArray;

    [SerializeField] GameController gameController;

    void Start()
    {
        StartCoroutine(InstantiateCoroutine());
    }

    IEnumerator InstantiateCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(15f);

            float randX = Random.Range(-8f, 8f);

            Vector3 instantiationPosition = new Vector3(randX, transform.position.y, 0f);

            int child = Random.Range(0, powerUpArray.Length);
            //Instantiate(powerupPrefab, instantiationPosition, Quaternion.identity);
            Instantiate(powerUpArray[child], instantiationPosition, Quaternion.identity);
            if(powerUpArray[child].name=="ExtraLife")
            {
                powerUpArray[child].SetNeedsTime(false);
            }
        }
    }
}
