using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class MenuPause7 : MonoBehaviour
{
    [Header("Painel e Botão do Menu de Pause")]
    [Tooltip("Arraste o objeto PainelPause da Hierarchy para cá.")]
    public GameObject painelPause;

    [Tooltip("Opcional: Se tiver um botão de pause na tela, arraste aqui para ele ficar desativado durante o diálogo.")]
    public Button botaoAbrirPauseUI;

    [Header("Bloqueio Durante Diálogo")]
    [Tooltip("Arraste o GameObject do Painel de Diálogo para cá. Enquanto ele estiver ativo na tela, o pause fica bloqueado.")]
    public GameObject painelDialogo;

    [Header("Configurações de Tecla")]
    public Key teclaPause = Key.Escape;
    public bool permitirTeclaPause = true;

    [Header("Destinos dos Botões (Nomes exatos das cenas)")]
    [Tooltip("Nome da cena do mapa do mundo atual (ex: MapaMundo1, MapaMundo2, MapaMundo3).")]
    public string nomeCenaMapaAtual = "MapaMundo1";

    [Tooltip("Nome da cena do menu geral de seleção de fases/mundos.")]
    public string nomeCenaMenuFases = "SelecaoFases";

    private bool estaPausado = false;

    public bool EstaPausado => estaPausado;

    // Bloqueia sempre que o Painel de Diálogo estiver visível/ativo na tela
    private bool DialogoEstaBloqueando => painelDialogo != null && painelDialogo.activeInHierarchy;

    void Start()
    {
        if (!DialogoEstaBloqueando)
            Time.timeScale = 1f;

        estaPausado = false;

        if (painelPause != null)
            painelPause.SetActive(false);
    }

    void Update()
    {
        if (botaoAbrirPauseUI != null)
            botaoAbrirPauseUI.interactable = !DialogoEstaBloqueando;

        if (DialogoEstaBloqueando)
            return;

        if (permitirTeclaPause && Keyboard.current != null && Keyboard.current[teclaPause].wasPressedThisFrame)
        {
            AlternarPause();
        }
    }

    // --- FUNÇÕES PARA LIGAR NOS BOTÕES (ON CLICK) ---

    public void AlternarPause()
    {
        if (DialogoEstaBloqueando) return;

        if (estaPausado)
            ContinuarJogo();
        else
            PausarJogo();
    }

    public void PausarJogo()
    {
        if (DialogoEstaBloqueando) return;

        if (painelPause != null)
            painelPause.SetActive(true);

        Time.timeScale = 0f;
        estaPausado = true;
    }

    public void ContinuarJogo()
    {
        if (painelPause != null)
            painelPause.SetActive(false);

        Time.timeScale = 1f;
        estaPausado = false;
    }

    public void ReiniciarFase()
    {
        Time.timeScale = 1f;
        estaPausado = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VoltarParaMapaAtual()
    {
        Time.timeScale = 1f;
        estaPausado = false;

        if (!string.IsNullOrEmpty(nomeCenaMapaAtual))
            SceneManager.LoadScene(nomeCenaMapaAtual);
        else
            Debug.LogWarning("MenuPause: Preencha o campo 'Nome Cena Mapa Atual' no Inspector!");
    }

    public void VoltarParaMenuFases()
    {
        Time.timeScale = 1f;
        estaPausado = false;

        if (!string.IsNullOrEmpty(nomeCenaMenuFases))
            SceneManager.LoadScene(nomeCenaMenuFases);
        else
            Debug.LogWarning("MenuPause: Preencha o campo 'Nome Cena Menu Fases' no Inspector!");
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}