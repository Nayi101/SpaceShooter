using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TwinBee : MonoBehaviour
{
    [Header("Shot")]
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPosition;

    [Header("Lifes")]
    [SerializeField] int totalLifes =3;
    private int actualLifes;
    [SerializeField] GameObject[] lifes;

    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [Space()]
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;

    private void Awake()
    {

    }
    private void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shot.action.started += OnShot;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        actualLifes = totalLifes;
    }

    // Update is called once per frame
    void Update()
    {
        if(mustShot)
        {
            mustShot = false;
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity); //quaternion controla la rotacion
        }
        //transform.position += (Vector3)(rawMovement * 10f)*Time.deltaTime;
    }
    void FixedUpdate()
    {
        transform.position += (Vector3)(rawMovement * 10f) * Time.deltaTime;
    }

    private void OnDisable()
    {
        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shot.action.started -= OnShot;
    }

    Vector2 rawMovement;
    private void OnMove(InputAction.CallbackContext ctx)
    {
        //Debug.Log($"OnMove {ctx.action} - {ctx.phase}");
        rawMovement = ctx.ReadValue<Vector2>();
    }

    bool mustShot = false;
    private void OnShot(InputAction.CallbackContext context)
    {
        mustShot = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Enemy"))
        {
            LoseLife();
        }
    }
    private void LoseLife()
    {
        actualLifes --;
        if(actualLifes>=0)
        {
            lifes[actualLifes].SetActive(false);
        }
        if(actualLifes<=0)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        Debug.Log("GameOver");
    }

    //public void RestartGame()
    //{
    //    Time.timeScale = 1f;
    //    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    //}
}
