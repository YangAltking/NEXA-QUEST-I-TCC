using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

public class DialogoIntroducaoTutorial3 : MonoBehaviour
{
    [System.Serializable]
    public class FalaIntroducao
    {
        public string nomePersonagem = "Mentor";
        public Sprite fotoPersonagem;
        [TextArea(3, 5)]
        public string textoFala;
    }

    [Header("UI do Painel de Diálogo")]
    public GameObject painelDialogo;        // O fundo escuro que cobre a tela
    public GameObject caixaTextoDialogo;    // <-- NOVO: Arraste aqui a caixinha/imagem de fundo dos textos
    public TextMeshProUGUI textoNomePersonagem;
    public Image imagemPersonagem;
    public TextMeshProUGUI textoFalaUI;
    public TextMeshProUGUI textoDicaTecla;

    [Header("Configuração das Falas deste Tutorial")]
    public FalaIntroducao[] falas;
    public Key teclaAvancar = Key.E;
    public float velocidadeDigitacao = 0.025f;

    private int indiceFalaAtual = 0;
    private bool dialogoAtivo = false;
    private bool digitando = false;
    private Coroutine rotinaDigitacao;

    public bool EstaAberto => dialogoAtivo;

    void Awake()
    {
        if (falas != null && falas.Length > 0)
        {
            IniciarDialogo();
        }
        else
        {
            if (painelDialogo != null) painelDialogo.SetActive(false);
            if (caixaTextoDialogo != null) caixaTextoDialogo.SetActive(false);
        }
    }

    void Update()
    {
        if (!dialogoAtivo) return;

        if (Keyboard.current != null && Keyboard.current[teclaAvancar].wasPressedThisFrame)
        {
            if (digitando)
            {
                CompletarFalaAtual();
            }
            else
            {
                ProximaFala();
            }
        }
    }

    public void IniciarDialogo()
    {
        indiceFalaAtual = 0;
        dialogoAtivo = true;

        Time.timeScale = 0f;

        if (painelDialogo != null)
            painelDialogo.SetActive(true);

        if (caixaTextoDialogo != null)
            caixaTextoDialogo.SetActive(true);

        if (textoDicaTecla != null)
            textoDicaTecla.text = "Pressione [E] para continuar";

        MostrarFala(indiceFalaAtual);
    }

    void MostrarFala(int indice)
    {
        FalaIntroducao fala = falas[indice];

        if (textoNomePersonagem != null)
            textoNomePersonagem.text = fala.nomePersonagem;

        if (imagemPersonagem != null)
        {
            if (fala.fotoPersonagem != null)
            {
                imagemPersonagem.gameObject.SetActive(true);
                imagemPersonagem.sprite = fala.fotoPersonagem;
            }
            else
            {
                imagemPersonagem.gameObject.SetActive(false);
            }
        }

        if (rotinaDigitacao != null)
            StopCoroutine(rotinaDigitacao);

        rotinaDigitacao = StartCoroutine(DigitarTexto(fala.textoFala));
    }

    IEnumerator DigitarTexto(string textoCompleto)
    {
        digitando = true;
        textoFalaUI.text = "";

        foreach (char letra in textoCompleto)
        {
            textoFalaUI.text += letra;
            yield return new WaitForSecondsRealtime(velocidadeDigitacao);
        }

        digitando = false;
    }

    void CompletarFalaAtual()
    {
        if (rotinaDigitacao != null)
            StopCoroutine(rotinaDigitacao);

        textoFalaUI.text = falas[indiceFalaAtual].textoFala;
        digitando = false;
    }

    void ProximaFala()
    {
        indiceFalaAtual++;

        if (indiceFalaAtual < falas.Length)
        {
            MostrarFala(indiceFalaAtual);
        }
        else
        {
            FinalizarDialogo();
        }
    }

    void FinalizarDialogo()
    {
        dialogoAtivo = false;

        if (painelDialogo != null)
            painelDialogo.SetActive(false);

        if (caixaTextoDialogo != null)
            caixaTextoDialogo.SetActive(false);

        Time.timeScale = 1f;
    }
}