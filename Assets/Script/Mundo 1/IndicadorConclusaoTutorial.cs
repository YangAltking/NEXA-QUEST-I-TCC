using UnityEngine;
using UnityEngine.UI;

public class IndicadorConclusaoTutorial : MonoBehaviour
{
    [Header("Qual tutorial este objeto representa? (1, 2 ou 3)")]
    [Range(1, 3)]
    public int numeroTutorial = 1;

    [Header("Objeto de Concluído em Cima (Troféu, Check, Selo, etc.)")]
    [Tooltip("Arraste aqui o objeto (troféu/check) que fica em cima da entrada. Ele começa desativado e acende quando concluir.")]
    public GameObject objetoConcluido;

    [Tooltip("Opcional: Objeto que deve SUMIR quando concluir (ex: ícone de 'Novo' ou exclamação).")]
    public GameObject objetoPendente;

    [Header("Troca de Sprite da Entrada (Opcional)")]
    [Tooltip("Use se esta entrada for um objeto 2D no mapa (SpriteRenderer).")]
    public SpriteRenderer spriteRendererEntrada;
    [Tooltip("Use se esta entrada for um botão/imagem na UI (Image).")]
    public Image imagemEntradaUI;

    public Sprite spriteNormal;
    public Sprite spriteConcluido;

    [Header("Bloquear Reentrada Após Concluir? (Opcional)")]
    [Tooltip("Marque se quiser impedir que o jogador entre novamente no tutorial depois de já ter concluído.")]
    public bool desativarBotaoAoConcluir = false;
    public Button botaoEntradaUI;

    void Start()
    {
        AtualizarVisual();
    }

    // Atualiza também caso o objeto seja reativado na cena
    void OnEnable()
    {
        AtualizarVisual();
    }

    public void AtualizarVisual()
    {
        string chave = "RegistrarConclusaoTutorial" + numeroTutorial;
        bool concluido = PlayerPrefs.GetInt(chave, 0) == 1;

        // 1. Ativa/desativa o troféu ou check em cima da entrada
        if (objetoConcluido != null)
            objetoConcluido.SetActive(concluido);

        if (objetoPendente != null)
            objetoPendente.SetActive(!concluido);

        // 2. Troca o sprite da entrada (2D ou UI)
        Sprite spriteAlvo = concluido ? spriteConcluido : spriteNormal;
        if (spriteAlvo != null)
        {
            if (spriteRendererEntrada != null)
                spriteRendererEntrada.sprite = spriteAlvo;

            if (imagemEntradaUI != null)
                imagemEntradaUI.sprite = spriteAlvo;
        }

        // 3. Opcional: desativa o botão se não quiser que jogue de novo
        if (desativarBotaoAoConcluir && botaoEntradaUI != null)
            botaoEntradaUI.interactable = !concluido;
    }

    // Atalho nos 3 pontinhos do componente no Inspector para testar
    [ContextMenu("Testar: Marcar Este Tutorial Como Concluído")]
    public void TestarMarcarConcluido()
    {
        PlayerPrefs.SetInt("RegistrarConclusaoTutorial" + numeroTutorial, 1);
        PlayerPrefs.Save();
        AtualizarVisual();
    }

    [ContextMenu("Testar: Resetar Este Tutorial")]
    public void TestarResetar()
    {
        PlayerPrefs.DeleteKey("RegistrarConclusaoTutorial" + numeroTutorial);
        PlayerPrefs.Save();
        AtualizarVisual();
    }
}