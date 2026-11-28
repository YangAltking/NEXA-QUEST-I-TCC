using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PortaSaidaMundo4 : MonoBehaviour
{
    [Header("Aviso Visual (Exclamação / Botão E)")]
    public GameObject iconeInteracao;

    [Header("Tela de Vitória (Quando concluiu a fase e apertou E na porta)")]
    public GameObject painelVitoria;
    public Button botaoVoltarVitoria;

    [Header("Painel de Aviso (Quando ainda não concluiu o Mundo 4)")]
    public GameObject painelAvisoBloqueado;
    public TextMeshProUGUI textoAvisoBloqueado;
    [TextArea(2, 4)]
    public string mensagemBloqueado = "Conclua o desafio do Mundo 4 para sair!";
    public Button botaoFecharAviso;

    [Header("Chave Salva do Desafio do Mundo 4 (PlayerPrefs)")]
    public string chaveMundo4 = "Mundo4Concluido";

    [Header("Chave de Conclusão Final do Mundo 4")]
    public string chaveMundo4Finalizado = "Mundo4Finalizado";

    [Header("Destino ao Clicar na Setinha da Vitória")]
    public string nomeCenaDestino = "SelecaoFases";
    public Key teclaInteracao = Key.E;

    private bool jogadorNaPorta = false;
    private bool avisoAberto = false;
    private bool vitoriaAberta = false;
    private int frameQueAbriuPainel = -1;

    void Start()
    {
        if (iconeInteracao != null)
            iconeInteracao.SetActive(false);

        if (painelVitoria != null)
            painelVitoria.SetActive(false);

        if (painelAvisoBloqueado != null)
            painelAvisoBloqueado.SetActive(false);

        if (botaoVoltarVitoria != null)
        {
            botaoVoltarVitoria.onClick.RemoveAllListeners();
            botaoVoltarVitoria.onClick.AddListener(VoltarParaSelecaoDeFases);
        }

        if (botaoFecharAviso != null)
        {
            botaoFecharAviso.onClick.RemoveAllListeners();
            botaoFecharAviso.onClick.AddListener(FecharPainelAviso);
        }
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (vitoriaAberta) return;

        if (avisoAberto && Time.frameCount != frameQueAbriuPainel)
        {
            if (Keyboard.current[teclaInteracao].wasPressedThisFrame ||
                Keyboard.current.spaceKey.wasPressedThisFrame ||
                Keyboard.current.enterKey.wasPressedThisFrame)
            {
                FecharPainelAviso();
            }
            return;
        }

        if (jogadorNaPorta && !avisoAberto && Keyboard.current[teclaInteracao].wasPressedThisFrame)
        {
            if (Mundo4Concluido())
            {
                AbrirTelaVitoria();
            }
            else
            {
                AbrirPainelAviso();
            }
        }
    }

    public bool Mundo4Concluido()
    {
        return PlayerPrefs.GetInt(chaveMundo4, 0) == 1;
    }

    void AbrirTelaVitoria()
    {
        vitoriaAberta = true;
        frameQueAbriuPainel = Time.frameCount;

        PlayerPrefs.SetInt(chaveMundo4Finalizado, 1);
        PlayerPrefs.Save();

        if (iconeInteracao != null)
            iconeInteracao.SetActive(false);

        if (painelVitoria != null)
            painelVitoria.SetActive(true);

        Time.timeScale = 0f;
    }

    public void VoltarParaSelecaoDeFases()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeCenaDestino);
    }

    void AbrirPainelAviso()
    {
        avisoAberto = true;
        frameQueAbriuPainel = Time.frameCount;

        if (iconeInteracao != null)
            iconeInteracao.SetActive(false);

        if (textoAvisoBloqueado != null)
            textoAvisoBloqueado.text = mensagemBloqueado;

        if (painelAvisoBloqueado != null)
            painelAvisoBloqueado.SetActive(true);

        Time.timeScale = 0f;
    }

    public void FecharPainelAviso()
    {
        avisoAberto = false;

        if (painelAvisoBloqueado != null)
            painelAvisoBloqueado.SetActive(false);

        Time.timeScale = 1f;

        if (jogadorNaPorta && iconeInteracao != null)
            iconeInteracao.SetActive(true);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.gameObject.name != "Player") return;

        jogadorNaPorta = true;

        if (!avisoAberto && !vitoriaAberta && iconeInteracao != null)
            iconeInteracao.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.gameObject.name != "Player") return;

        jogadorNaPorta = false;

        if (iconeInteracao != null)
            iconeInteracao.SetActive(false);

        if (avisoAberto)
            FecharPainelAviso();
    }
}