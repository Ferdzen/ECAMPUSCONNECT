using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teste4 : MonoBehaviour
{
    private Animator playerAnimator;
    private Rigidbody2D playerRigidbody2D;


    public float speed;
    private Vector2 movement;
    private string currentAnimation;

    // Animation States
    const string WALK_UP = "WALK_UP";
    const string WALK_DOWN = "WALK_DOWN";
    const string WALK_LEFT = "WALK_LEFT";
    const string WALK_RIGHT = "WALK_RIGHT";
    const string IDLE_UP = "IDLE_CIMA";
    const string IDLE_DOWN = "IDLE_BAIXO";
    const string IDLE_LEFT = "IDLE_ESQUERDA";
    const string IDLE_RIGHT = "IDLE_DIREITA";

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
    }

    private void FixedUpdate()
    {

        if (movement.x < 0)
        {
            MovePlayer(movement);
            ChangeAnimationState(WALK_LEFT);
        }
        else if (movement.x > 1)
        {
            MovePlayer(movement);
            ChangeAnimationState(WALK_RIGHT);
        }
        else
        {
            movement.x = 0;
            // Define a animação de idle com base na última direção
            if (playerAnimator.GetCurrentAnimatorStateInfo(0).IsName("WALK_RIGHT"))
            {
                playerAnimator.Play("IDLE_DIREITA");
            }
            else if (playerAnimator.GetCurrentAnimatorStateInfo(0).IsName("WALK_LEFT"))
            {
                playerAnimator.Play("IDLE_ESQUERDA");
            }
        }

        if (movement.y < 0)
        {
            MovePlayer(movement);
            ChangeAnimationState(WALK_DOWN);
        }
        else if (movement.y > 1)
        {
            MovePlayer(movement);
            ChangeAnimationState(WALK_UP);
        }
        else
        {
            if (playerAnimator.GetCurrentAnimatorStateInfo(0).IsName("WALK_DOWN"))
            {
                playerAnimator.Play("IDLE_BAIXO");
            }
            else if (playerAnimator.GetCurrentAnimatorStateInfo(0).IsName("WALK_UP"))
            {
                playerAnimator.Play("IDLE_CIMA");
            }
        }


        
    }
    void MovePlayer(Vector2 movement)
    {
        playerRigidbody2D.velocity = movement * speed;
    }

    void ChangeAnimationState(string newState)
    {
        // para a mesma animação de interromper a si mesma
        if (currentAnimation == newState) return;

        // Play na animação
        playerAnimator.Play(newState);

        // muda a variavel
        currentAnimation = newState;
    }
    
    //void UpdateAnimatorParameters()
    //{
    //    bool isMoving = movement != Vector2.zero;

    //    if (isMoving)
    //    {
    //        if (movement.x > 0)
    //        {
    //            ChangeAnimationState(WALK_RIGHT);
    //        }
    //        else if (movement.x < 0)
    //        {
    //            ChangeAnimationState(WALK_LEFT);
    //        }
    //        else if (movement.y > 0)
    //        {
    //            ChangeAnimationState(WALK_UP);
    //        }
    //        else if (movement.y < 0)
    //        {
    //            ChangeAnimationState(WALK_DOWN);
    //        }
    //    }
    //    //else
    //    //{
    //    //    if (currentState == WALK_RIGHT)
    //    //    {
    //    //        ChangeAnimationState(IDLE_RIGHT);
    //    //    }
    //    //    else if (currentState == WALK_LEFT)
    //    //    {
    //    //        ChangeAnimationState(IDLE_LEFT);
    //    //    }
    //    //    else if (currentState == WALK_UP)
    //    //    {
    //    //        ChangeAnimationState(IDLE_UP);
    //    //    }
    //    //    else if (currentState == WALK_DOWN)
    //    //    {
    //    //        ChangeAnimationState(IDLE_DOWN);
    //    //    }
    //    //}
    //}


}
