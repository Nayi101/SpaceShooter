using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = -10f;
    [SerializeField] private float lifeTime = 10f;
    [SerializeField] private float zigzagSpeed = 2f;
    [SerializeField] private float zigzagDistance = 5f;
    private float elapsedTime;
    private float initialX;

    [SerializeField] GameObject shotPrefab;
    private bool startShooting;

    [SerializeField] GameController gameController;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {        
        Destroy(gameObject, lifeTime);

        gameController = FindAnyObjectByType<GameController>();

        initialX = transform.position.x;
    }

    IEnumerator InstantiateCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);

            mustShot = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        //transform.position += Vector3.up * Time.deltaTime * speed;
        elapsedTime += Time.deltaTime;
        float x = initialX + Mathf.Sin(elapsedTime * zigzagSpeed) * zigzagDistance;
        float y = transform.position.y + Time.deltaTime * speed;
        transform.position = new Vector3(x, y, transform.position.z);

        if (mustShot)
        {
            mustShot = false;
            Instantiate(shotPrefab, new Vector3(transform.position.x, transform.position.y-1, transform.position.z), Quaternion.Euler(180f,0,0)); //quaternion controla la rotacion
        }

        if(transform.position.y<=5 && !startShooting)
        {
            startShooting = true;
            StartCoroutine(InstantiateCoroutine());

        }
    }

    //private void OnTriggerEnter(Collider other)
    //{
    //    Destroy(gameObject);
    //}
    private void OnTriggerEnter2D(Collider2D other)
    {
        //Destroy(gameObject);
        if (startShooting && !other.CompareTag("Enemy"))
        {
            AudioManager.Instance.PlayExplosion();
            Destroy(gameObject);
            gameController.IncreaseProgress();
        }
    }

    bool mustShot = false;
}
