using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    [SerializeField] protected float speed = -2f;
    [SerializeField] private float lifeTime = 10f;

    protected bool isActive = false;

    void Start()
    {

    }

    void Update()
    {
        if(!isActive)
        {
            transform.position += Vector3.up * Time.deltaTime * speed;
        }
    }

    protected void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ActivePowerUp();
            isActive = true;
            Debug.Log(transform.gameObject.name.ToString());
            if(transform.gameObject.name.ToString() != "ExtraLife_PowerUp(Clone)")
            {
                AudioManager.Instance.PlayPowerUp();
            }
            
            transform.position = new Vector3(12f, 0f, 0f);
        }
    }

    private void ActivePowerUp()
    {
        Debug.Log("empieza el powerup");
        StartCoroutine(InstantiateCoroutine());
    }

    IEnumerator InstantiateCoroutine()
    {
        yield return new WaitForSeconds(10f);
        Debug.Log("termina el powerup");
        Destroy(gameObject);
    }
}
