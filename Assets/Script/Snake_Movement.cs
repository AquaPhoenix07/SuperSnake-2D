using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Snake_Movement : MonoBehaviour
{
    private int snakeDirectionX = 0;
    private int snakeDirectionY = 0;

    private float timeCounter = 0f;
    private const float TIME_COUNTER_MAX = 0.15f; 
    
    //List
    private LinkedList<Vector2> snakeBodyList;

    private void Awake()
    {
        snakeBodyList = new LinkedList<Vector2>();
    }
    private void Start()
    {
        GridSystem.OnSnakeCollision += SnakeCollision;
    }

    private void Update()
    {
        InputHandling();
        SnakeMovement();
    }

    private void InputHandling()
    {
        //Up
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (snakeDirectionY != -1)
            {
                snakeDirectionX = 0;
                snakeDirectionY = 1;
            }
        }
        //Left
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (snakeDirectionX != 1)
            {
                snakeDirectionX = -1;
                snakeDirectionY = 0;
            }
        }
        //Right
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (snakeDirectionX != -1)
            {
                snakeDirectionX = 1;
                snakeDirectionY = 0;
            }
        }
        //Down
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (snakeDirectionY != 1)
            {
                snakeDirectionX = 0;
                snakeDirectionY = -1;
            }
        }
    }

    private void SnakeMovement()
    {
        timeCounter += Time.deltaTime;
        if (timeCounter >= TIME_COUNTER_MAX)
        {
            transform.position += new Vector3(snakeDirectionX, snakeDirectionY, 0);
            timeCounter = 0f;
        }
    }

    private void SnakeCollision()
    {
        Destroy(this.gameObject);
    }
}
