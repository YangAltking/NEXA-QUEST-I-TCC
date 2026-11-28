using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float velocidade = 5f;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Vector2 movimento;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Lê o teclado pelo Novo Input System (WASD e Setas)
        movimento = Vector2.zero;
        var teclado = Keyboard.current;

        if (teclado != null)
        {
            if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) movimento.x -= 1;
            if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) movimento.x += 1;
            if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed) movimento.y -= 1;
            if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed) movimento.y += 1;
        }

        // Normaliza para não andar mais rápido na diagonal
        movimento = movimento.normalized;

        // Verifica se está andando
        bool estaAndando = (movimento.x != 0 || movimento.y != 0);
        anim.SetBool("EstaAndando", estaAndando);

        // Atualiza a direção no Animator apenas enquanto estiver se movendo
        if (estaAndando)
        {
            anim.SetFloat("Horizontal", movimento.x);
            anim.SetFloat("Vertical", movimento.y);
        }

        // Espelha o personagem para a esquerda ou direita
        if (movimento.x > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (movimento.x < 0)
        {
            spriteRenderer.flipX = true;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movimento * velocidade;
    }
}
