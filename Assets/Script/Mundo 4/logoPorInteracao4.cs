using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class DialogoPorInteracao4 : MonoBehaviour
{
    [System.Serializable]
    public class LinhaDialogo
    {
        public string nomePersonagem;
        public Sprite fotoPersonagem;
        [TextArea(3, 6)]
        public string fala;
        [TextArea(1, 3)]
        public string dica;
    }

    [Header("Aviso Visual (Exclamação / Botão E)")]
    [Tooltip("Arraste aqui o objeto do ícone 'E' ou exclamação que aparece quando o jogador pisa no bloco.")]
    public GameObject iconeInteracao;

    [Header("UI da Tela de Diálogo (Idêntica à do início)")]
    public GameObject painelDialogo;
    [Tooltip("Arraste aqui a caixa/balão de fundo onde o diálogo aparece.")]
    public GameObject objetoCaixaDialogo;
    public Image imagemPersonagem;
    public TextMeshProUGUI textoNomePersonagem;
    public TextMeshProUGUI textoFala;
    public TextMeshProUGUI textoDica;

    [Tooltip("Opcional: Se a dica tiver uma caixinha/fundo próprio que deve sumir quando não houver dica.")]
    public GameObject objetoCaixaDica;

    [Tooltip("Opcional: Botão de 'Continuar / Próximo' dentro do painel de diálogo.")]
    public Button botaoAvancarDialogo;

    [Header("Falas deste Diálogo")]
    public List<LinhaDialogo> falas;

    [Header("Efeito de Digitação (Letra por Letra)")]
    [Tooltip("Tempo em segundos entre cada letra. Quanto menor, mais rápido digita.")]
    public float velocidadeDigitacao = 0.03f;

    [Header("Configurações de Interação")]
    public Key teclaInteracao = Key.E;
    [Tooltip("Se TRUE, este diálogo só pode ser ativado uma única vez.")]
    public bool ativarApenasUmaVez = false;
    [Tooltip("Pausa o jogo (Time.timeScale = 0) enquanto o diálogo estiver aberto.")]
    public bool pausarJogoNoDialogo = true;

    private bool jogadorNaArea = false;
    private bool dialogoAberto = false;
    private bool jaFoiAtivado = false;
    private bool estaDigitando = false;
    private int indiceFalaAtual = 0;
    private int frameQueAbriu = -1;
    private Coroutine corrotinaDigitacao;

    void Start()
    {
        if (iconeInteracao != null)
            iconeInteracao.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // 1. Jogador pisou no bloco invisível e apertou E
        if (jogadorNaArea && !dialogoAberto)
        {
            if (ativarApenasUmaVez && jaFoiAtivado) return;

            if (Keyboard.current[teclaInteracao].wasPressedThisFrame)
            {
                IniciarDialogo();
            }
            return;
        }

        // 2. Diálogo aberto: completa a digitação ou avança para a próxima fala
        if (dialogoAberto && Time.frameCount != frameQueAbriu)
        {
            if (Keyboard.current[teclaInteracao].wasPressedThisFrame ||
                Keyboard.current.spaceKey.wasPressedThisFrame ||
                Keyboard.current.enterKey.wasPressedThisFrame)
            {
                AvancarFala();
            }
        }
    }

    public void IniciarDialogo()
    {
        if (falas == null || falas.Count == 0)
        {
            Debug.LogWarning("DialogoPorInteracao: Nenhuma fala configurada neste objeto!");
            return;
        }

        dialogoAberto = true;
        jaFoiAtivado = true;
        indiceFalaAtual = 0;
        frameQueAbriu = Time.frameCount;

        if (iconeInteracao != null)
            iconeInteracao.SetActive(false);

        if (painelDialogo != null)
            painelDialogo.SetActive(true);

        if (objetoCaixaDialogo != null)
            objetoCaixaDialogo.SetActive(true);

        if (botaoAvancarDialogo != null)
        {
            botaoAvancarDialogo.onClick.RemoveAllListeners();
            botaoAvancarDialogo.onClick.AddListener(AvancarFala);
        }

        if (pausarJogoNoDialogo)
            Time.timeScale = 0f;

        MostrarFalaAtual();
    }

    public void AvancarFala()
    {
        if (!dialogoAberto) return;

        // Se ainda estiver digitando letra por letra, completa o texto inteiro na hora
        if (estaDigitando)
        {
            if (corrotinaDigitacao != null)
                StopCoroutine(corrotinaDigitacao);

            if (textoFala != null)
                textoFala.text = falas[indiceFalaAtual].fala;

            estaDigitando = false;
            return;
        }

        // Se já terminou de digitar, vai para a próxima fala
        indiceFalaAtual++;

        if (indiceFalaAtual < falas.Count)
        {
            MostrarFalaAtual();
        }
        else
        {
            EncerrarDialogo();
        }
    }

    void MostrarFalaAtual()
    {
        LinhaDialogo linha = falas[indiceFalaAtual];

        if (textoNomePersonagem != null)
            textoNomePersonagem.text = linha.nomePersonagem;

        if (objetoCaixaDialogo != null)
            objetoCaixaDialogo.SetActive(true);

        bool temDica = !string.IsNullOrWhiteSpace(linha.dica);
        if (objetoCaixaDica != null)
            objetoCaixaDica.SetActive(temDica);

        if (textoDica != null)
        {
            textoDica.gameObject.SetActive(temDica);
            textoDica.text = linha.dica;
        }

        if (imagemPersonagem != null)
        {
            if (linha.fotoPersonagem != null)
            {
                imagemPersonagem.gameObject.SetActive(true);
                imagemPersonagem.sprite = linha.fotoPersonagem;
            }
            else
            {
                imagemPersonagem.gameObject.SetActive(false);
            }
        }

        if (textoFala != null)
        {
            textoFala.gameObject.SetActive(true);

            if (corrotinaDigitacao != null)
                StopCoroutine(corrotinaDigitacao);

            corrotinaDigitacao = StartCoroutine(DigitarTexto(linha.fala));
        }
    }

    IEnumerator DigitarTexto(string fraseCompleta)
    {
        estaDigitando = true;
        textoFala.text = "";

        foreach (char letra in fraseCompleta)
        {
            textoFala.text += letra;
            yield return new WaitForSecondsRealtime(velocidadeDigitacao);
        }

        estaDigitando = false;
    }

    void EncerrarDialogo()
    {
        if (corrotinaDigitacao != null)
            StopCoroutine(corrotinaDigitacao);

        estaDigitando = false;
        dialogoAberto = false;

        if (objetoCaixaDialogo != null)
            objetoCaixaDialogo.SetActive(false);

        if (objetoCaixaDica != null)
            objetoCaixaDica.SetActive(false);

        if (painelDialogo != null)
            painelDialogo.SetActive(false);

        if (pausarJogoNoDialogo)
            Time.timeScale = 1f;

        if (jogadorNaArea && !ativarApenasUmaVez && iconeInteracao != null)
            iconeInteracao.SetActive(true);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.gameObject.name != "Player") return;
        if (ativarApenasUmaVez && jaFoiAtivado) return;

        jogadorNaArea = true;

        if (!dialogoAberto && iconeInteracao != null)
            iconeInteracao.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.gameObject.name != "Player") return;

        jogadorNaArea = false;

        if (iconeInteracao != null)
            iconeInteracao.SetActive(false);
    }
}