using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Teste2 : MonoBehaviour
{
    private Animator playerAnimator;
    private Rigidbody2D playerRigidbody2D;

    public float speed;
    private Vector2 movement;

    private enum Direction { Idle, Up, Down, Left, Right }
    private Direction currentDirection = Direction.Idle;

    // Start is called before the first frame update
    void Start()
    {
        playerAnimator = GetComponent<Animator>();
        playerRigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        // Atualiza a direção do movimento
        UpdateDirection();

        // Atualiza as animações
        ExecutaMovimentos();
    }

    private void FixedUpdate()
    {
        MovePlayer(movement);
    }

    void UpdateDirection()
    {
        if (movement.x > 0)
        {
            currentDirection = Direction.Right;
        }
        else if (movement.x < 0)
        {
            currentDirection = Direction.Left;
        }
        else if (movement.y > 0)
        {
            currentDirection = Direction.Up;
        }
        else if (movement.y < 0)
        {
            currentDirection = Direction.Down;
        }
        else
        {
            currentDirection = Direction.Idle;
        }
    }

    void ExecutaMovimentos()
    {
        switch (currentDirection)
        {
            case Direction.Right:
                playerAnimator.Play("WALK_RIGHT");
                break;
            case Direction.Left:
                playerAnimator.Play("WALK_LEFT");
                break;
            case Direction.Up:
                playerAnimator.Play("WALK_UP");
                break;
            case Direction.Down:
                playerAnimator.Play("WALK_DOWN");
                break;
            case Direction.Idle:
                if (movement == Vector2.zero)
                {
                    // Define a animação de idle com base na última direção
                    if (playerAnimator.GetCurrentAnimatorStateInfo(0).IsName("WALK_RIGHT"))
                    {
                        playerAnimator.Play("IDLE_DIREITA");
                    }
                    else if (playerAnimator.GetCurrentAnimatorStateInfo(0).IsName("WALK_LEFT"))
                    {
                        playerAnimator.Play("IDLE_ESQUERDA");
                    }
                    else if (playerAnimator.GetCurrentAnimatorStateInfo(0).IsName("WALK_UP"))
                    {
                        playerAnimator.Play("IDLE_CIMA");
                    }
                    else if (playerAnimator.GetCurrentAnimatorStateInfo(0).IsName("WALK_DOWN"))
                    {
                        playerAnimator.Play("IDLE_BAIXO");
                    }
                }
                break;
        }
    }

    void MovePlayer(Vector2 movement)
    {
        playerRigidbody2D.velocity = movement * speed;
    }
}
