using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerPlayer : MonoBehaviour
{
    private Animator playerAnimator;
    private Rigidbody2D playerRigidbody2D;

    public float speed;
    private Vector2 movement;

    PhotonView obj_photon;
    private enum Direction { Idle, Up, Down, Left, Right }
    private Direction currentDirection = Direction.Idle;

    [Header("Limite do Personagem")]
    public Transform limiteCima;
    public Transform limiteBaixo;
    public Transform limiteDireita;
    public Transform limiteEsquerda;

    // Start is called before the first frame update
    void Start()
    {
        obj_photon = GetComponent<PhotonView>();
        playerAnimator = GetComponent<Animator>();
        playerRigidbody2D = GetComponent<Rigidbody2D>();

        // Procurando os limites na cena
        limiteCima = GameObject.FindGameObjectWithTag("LimiteCima").transform;
        limiteBaixo = GameObject.FindGameObjectWithTag("LimiteBaixo").transform;
        limiteDireita = GameObject.FindGameObjectWithTag("LimiteDireita").transform;
        limiteEsquerda = GameObject.FindGameObjectWithTag("LimiteEsquerda").transform;

        if (limiteCima == null || limiteBaixo == null || limiteDireita == null || limiteEsquerda == null)
        {
            Debug.LogError("Limites não encontrados na cena. Certifique-se de que os objetos de limite têm as tags corretas.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (obj_photon.IsMine)
        {
            movement.x = Input.GetAxisRaw("Horizontal");
            movement.y = Input.GetAxisRaw("Vertical");

            UpdateDirection();
            ExecutaMovimentos();
            LimitaMovimentoPersonagem();
        }
    }

    private void FixedUpdate()
    {
        if (obj_photon.IsMine)
        {
            MovePlayer(movement);
        }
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
        if (movement != Vector2.zero)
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
            }
        }
        else
        {
            // Define a animacao de idle com base na ultima direcao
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
    }

    void MovePlayer(Vector2 movement)
    {
        playerRigidbody2D.velocity = movement * speed;
    }

    void LimitaMovimentoPersonagem()
    {
        float posicaoX = transform.position.x;
        float posicaoY = transform.position.y;

        if (posicaoX > limiteDireita.position.x)
        {
            transform.position = new Vector3(limiteDireita.position.x, transform.position.y, 0);
        }
        else if (posicaoX < limiteEsquerda.position.x)
        {
            transform.position = new Vector3(limiteEsquerda.position.x, transform.position.y, 0);
        }

        if (posicaoY > limiteCima.position.y)
        {
            transform.position = new Vector3(transform.position.x, limiteCima.position.y, 0);
        }
        else if (posicaoY < limiteBaixo.position.y)
        {
            transform.position = new Vector3(transform.position.x, limiteBaixo.position.y, 0);
        }
    }
}