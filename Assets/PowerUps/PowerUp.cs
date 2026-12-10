using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    [SerializeField] protected float speed = -2f;
    [SerializeField] private float lifeTime = 10f;

    protected bool move = true;
    protected bool needsTime = true;

    void Start()
    {

    }

    void Update()
    {
        if(move)
        {
            transform.position += Vector3.up * Time.deltaTime * speed;
        }
    }

    public void SetNeedsTime(bool needs)
    {
        needsTime = needs;
    }
    protected void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ActivePowerUp();
            move = false;
            transform.position = new Vector3(12f, 0f, 0f);
        }
    }

    private void ActivePowerUp()
    {
        if(needsTime)
        {
            Debug.Log("empieza el powerup");
            StartCoroutine(InstantiateCoroutine());
        }
    }

    IEnumerator InstantiateCoroutine()
    {
        yield return new WaitForSeconds(10f);
        Debug.Log("termina el powerup");
        Destroy(gameObject);
    }
}
