using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AnimacaoTrocaSprites4 : MonoBehaviour
{
    [Header("Sprites da Animação")]
    [Tooltip("Arraste aqui os sprites na ordem em que devem alternar (ex: 2 sprites).")]
    public Sprite[] sprites;

    [Header("Configuração de Tempo")]
    [Tooltip("Tempo em segundos que cada sprite fica na tela antes de trocar.")]
    public float tempoPorFrame = 0.4f;

    [Tooltip("Atraso inicial em segundos para o Chefe e o Mike não trocarem exatamente juntos.")]
    public float atrasoInicial = 0f;

    private SpriteRenderer spriteRenderer;
    private int indiceAtual = 0;
    private float cronometro = 0f;
    private bool iniciou = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        if (sprites != null && sprites.Length > 0)
        {
            spriteRenderer.sprite = sprites[0];
        }

        if (atrasoInicial <= 0f)
        {
            iniciou = true;
        }
    }

    void Update()
    {
        if (sprites == null || sprites.Length <= 1) return;

        // Aguarda o atraso inicial antes de começar a alternar
        if (!iniciou)
        {
            cronometro += Time.deltaTime;
            if (cronometro >= atrasoInicial)
            {
                cronometro = 0f;
                iniciou = true;
            }
            return;
        }

        // Alterna entre os sprites no tempo definido
        cronometro += Time.deltaTime;
        if (cronometro >= tempoPorFrame)
        {
            cronometro = 0f;
            indiceAtual = (indiceAtual + 1) % sprites.Length;
            spriteRenderer.sprite = sprites[indiceAtual];
        }
    }
}