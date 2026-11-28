using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class BotaoFaseComRequisito : MonoBehaviour
{
    [Header("Configuração desta Fase")]
    [Tooltip("Nome exato da cena que será aberta quando o mundo estiver liberado.")]
    public string nomeCenaParaAbrir;

    [Tooltip("Deixe VAZIO para o Tutorial (já começa liberado). Nos outros, coloque a chave do mundo anterior (ex: TutorialConcluido).")]
    public string chaveRequisitoAnterior;

    [Header("Visual (Cinza = Bloqueado / Colorido = Liberado)")]
    public Sprite spriteBloqueadoCinza;
    public Sprite spriteLiberadoColorido;
    [Tooltip("Arraste aqui o objeto do cadeado (aparece quando cinza, some quando colorido).")]
    public GameObject iconeCadeado;

    [Header("Painel de Aviso quando Bloqueado")]
    public GameObject painelAvisoRequisito;
    public TextMeshProUGUI textoAvisoRequisito;
    [TextArea(2, 4)]
    public string mensagemQuandoBloqueado = "Requer fase anterior pronta!";
    [Tooltip("Opcional: Botão de fechar dentro do painel.")]
    public Button botaoFecharAviso;

    [Header("Tecla para Fechar o Aviso (igual aos diálogos)")]
    public Key teclaAvancarFechar = Key.E;

    private int frameQueAbriu = -1;

    void Start()
    {
        AtualizarVisual();

        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.transition = Selectable.Transition.ColorTint;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(AoClicarNoMundo);
        }

        if (botaoFecharAviso != null)
        {
            botaoFecharAviso.onClick.RemoveAllListeners();
            botaoFecharAviso.onClick.AddListener(FecharPainelAviso);
        }
    }

    void OnEnable()
    {
        AtualizarVisual();
    }

    void Update()
    {
        // Só escuta se o painel de aviso estiver aberto e não for o mesmo frame em que abriu
        if (painelAvisoRequisito == null || !painelAvisoRequisito.activeSelf) return;
        if (Time.frameCount == frameQueAbriu) return;

        // Fecha ao apertar E, Espaço, Enter ou Esc
        if (Keyboard.current != null &&
           (Keyboard.current[teclaAvancarFechar].wasPressedThisFrame ||
            Keyboard.current.spaceKey.wasPressedThisFrame ||
            Keyboard.current.enterKey.wasPressedThisFrame ||
            Keyboard.current.escapeKey.wasPressedThisFrame))
        {
            FecharPainelAviso();
            return;
        }

        // Fecha também se clicar em qualquer lugar da tela com o mouse
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            FecharPainelAviso();
        }
    }

    public bool EstaLiberado()
    {
        if (string.IsNullOrWhiteSpace(chaveRequisitoAnterior))
            return true;

        return PlayerPrefs.GetInt(chaveRequisitoAnterior, 0) == 1;
    }

    public void AtualizarVisual()
    {
        bool liberado = EstaLiberado();

        Image imagemUI = GetComponent<Image>();
        if (imagemUI != null)
        {
            if (liberado && spriteLiberadoColorido != null)
                imagemUI.sprite = spriteLiberadoColorido;
            else if (!liberado && spriteBloqueadoCinza != null)
                imagemUI.sprite = spriteBloqueadoCinza;
        }

        if (iconeCadeado != null)
        {
            iconeCadeado.SetActive(!liberado);
        }
    }

    public void AoClicarNoMundo()
    {
        if (EstaLiberado())
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(nomeCenaParaAbrir);
        }
        else
        {
            frameQueAbriu = Time.frameCount;

            if (textoAvisoRequisito != null)
                textoAvisoRequisito.text = mensagemQuandoBloqueado;

            if (painelAvisoRequisito != null)
                painelAvisoRequisito.SetActive(true);
        }
    }

    public void FecharPainelAviso()
    {
        if (painelAvisoRequisito != null)
            painelAvisoRequisito.SetActive(false);
    }
}