using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class GerenciadorFase2 : MonoBehaviour
{
    [System.Serializable]
    public class DadosDepartamento
    {
        public string nomeCargo;          // Ex: "Carlos Mendes — Editor-Chefe"
        public string enderecoEmail;      // Ex: "carlos.editor@jornal.com"
        public Sprite fotoPerfil;         // Foto/avatar do personagem desse setor
    }

    [System.Serializable]
    public class CasoEmail
    {
        public string assuntoEmail = "URGENTE: Edição da Capa";

        [Header("Conteúdo das 5 Abas (0=Editor, 1=Redação, 2=Arte, 3=Revisão, 4=Alerta Assistente)")]
        [TextArea(3, 5)] public string emailEditor;     // Aba 0
        [TextArea(3, 5)] public string emailRedacao;    // Aba 1
        [TextArea(3, 5)] public string emailArte;       // Aba 2
        [TextArea(3, 5)] public string emailRevisao;    // Aba 3

        [Header("Aba 4 - E-mail de Alerta do Assistente")]
        public string assuntoAlertaAssistente = "ALERTA: Problema identificado!";
        [TextArea(3, 5)] public string emailAlertaAssistente; // Aba 4

        [Header("As 8 Palavras no Painel Lateral")]
        public List<string> oitoPalavras;

        [Header("Índice (0 a 7) da palavra ERRADA")]
        [Range(0, 7)]
        public int indicePalavraErrada;
    }

    [Header("Perfis dos 5 Remetentes (0=Editor, 1=Redação, 2=Arte, 3=Revisão, 4=Assistente)")]
    public List<DadosDepartamento> departamentos;

    [Header("Casos / Rodadas da Fase 2")]
    public List<CasoEmail> casos;
    private int indiceCasoAtual = 0;

    [Header("Bloqueio Durante Diálogo")]
    [Tooltip("Arraste o GameObject do Painel de Diálogo para cá. Enquanto ele estiver ativo, o tempo e os botões ficam travados.")]
    public GameObject painelDialogo;

    [Header("Cronômetro (3 Minutos = 180s)")]
    public TextMeshProUGUI textoCronometro;
    public float tempoInicialSegundos = 180f;
    public float penalidadeErroSegundos = 20f;
    private float tempoRestante;

    [Header("UI - Janela de E-mail do PC")]
    public Image imagemFotoRemetente;
    public TextMeshProUGUI textoNomeRemetente;
    public TextMeshProUGUI textoEnderecoEmail;
    public TextMeshProUGUI textoAssunto;
    public TextMeshProUGUI textoCorpoEmail;

    [Header("UI - 5 Abas na Barra Inferior (0 a 4)")]
    public List<Image> fundosAbasEmail;

    [Header("UI - Painel Lateral (8 Palavras)")]
    public List<Button> botoesPalavras;

    [Header("UI - Feedback e Telas Finais")]
    public TextMeshProUGUI textoFeedback;
    public GameObject painelDerrota;
    public GameObject painelVitoria;
    public string nomeProximaCena = "Fase3";

    private bool jogoAtivo = true;

    private bool DialogoEstaAtivo => painelDialogo != null && painelDialogo.activeInHierarchy;

    void Start()
    {
        if (!DialogoEstaAtivo)
            Time.timeScale = 1f;

        tempoRestante = tempoInicialSegundos;
        jogoAtivo = true;

        if (painelDerrota != null) painelDerrota.SetActive(false);
        if (painelVitoria != null) painelVitoria.SetActive(false);
        if (textoFeedback != null) textoFeedback.text = "";

        AtualizarTextoCronometro();

        if (casos != null && casos.Count > 0)
            CarregarCaso(0);
    }

    void Update()
    {
        if (!jogoAtivo) return;
        if (DialogoEstaAtivo) return;

        tempoRestante -= Time.deltaTime;

        if (tempoRestante <= 0f)
        {
            tempoRestante = 0f;
            AtualizarTextoCronometro();
            Derrota();
            return;
        }

        AtualizarTextoCronometro();
    }

    void AtualizarTextoCronometro()
    {
        if (textoCronometro == null) return;

        int minutos = Mathf.FloorToInt(tempoRestante / 60f);
        int segundos = Mathf.FloorToInt(tempoRestante % 60f);
        textoCronometro.text = string.Format("{0:00}:{1:00}", minutos, segundos);

        textoCronometro.color = (tempoRestante <= 30f) ? Color.red : Color.white;
    }

    void CarregarCaso(int indice)
    {
        indiceCasoAtual = indice;
        CasoEmail caso = casos[indiceCasoAtual];

        // Abre direto na aba 4 (Alerta do Assistente) para contextualizar o jogador
        AplicarAbaEmail(4);

        // Configura os 8 botões do painel lateral
        for (int i = 0; i < botoesPalavras.Count; i++)
        {
            int indiceBotao = i;

            if (i < caso.oitoPalavras.Count)
            {
                botoesPalavras[i].gameObject.SetActive(true);
                botoesPalavras[i].interactable = true;

                TextMeshProUGUI txt = botoesPalavras[i].GetComponentInChildren<TextMeshProUGUI>();
                if (txt != null)
                    txt.text = caso.oitoPalavras[i];

                botoesPalavras[i].onClick.RemoveAllListeners();
                botoesPalavras[i].onClick.AddListener(() => AoClicarNaPalavra(indiceBotao));
            }
            else
            {
                botoesPalavras[i].gameObject.SetActive(false);
            }
        }
    }

    // --- Ligue os 5 botões da barra inferior aqui (0, 1, 2, 3 ou 4) ---
    public void SelecionarAbaEmail(int indiceAba)
    {
        if (DialogoEstaAtivo) return;
        AplicarAbaEmail(indiceAba);
    }

    void AplicarAbaEmail(int indiceAba)
    {
        if (casos == null || casos.Count == 0) return;

        CasoEmail caso = casos[indiceCasoAtual];

        if (departamentos != null && indiceAba >= 0 && indiceAba < departamentos.Count)
        {
            DadosDepartamento dep = departamentos[indiceAba];

            if (textoNomeRemetente != null)
                textoNomeRemetente.text = dep.nomeCargo;

            if (textoEnderecoEmail != null)
                textoEnderecoEmail.text = dep.enderecoEmail;

            if (imagemFotoRemetente != null && dep.fotoPerfil != null)
                imagemFotoRemetente.sprite = dep.fotoPerfil;
        }

        if (textoAssunto != null)
        {
            if (indiceAba == 4)
                textoAssunto.text = "Assunto: " + caso.assuntoAlertaAssistente;
            else
                textoAssunto.text = "Assunto: " + caso.assuntoEmail;
        }

        if (textoCorpoEmail != null)
        {
            switch (indiceAba)
            {
                case 0: textoCorpoEmail.text = caso.emailEditor; break;
                case 1: textoCorpoEmail.text = caso.emailRedacao; break;
                case 2: textoCorpoEmail.text = caso.emailArte; break;
                case 3: textoCorpoEmail.text = caso.emailRevisao; break;
                case 4: textoCorpoEmail.text = caso.emailAlertaAssistente; break;
            }
        }
    }

    public void AoClicarNaPalavra(int indiceClicado)
    {
        if (!jogoAtivo || DialogoEstaAtivo) return;

        CasoEmail caso = casos[indiceCasoAtual];

        if (indiceClicado == caso.indicePalavraErrada)
        {
            MostrarFeedback("<color=#00FF00>Ruído identificado!</color>");

            if (indiceCasoAtual + 1 < casos.Count)
                CarregarCaso(indiceCasoAtual + 1);
            else
                Vitoria();
        }
        else
        {
            tempoRestante -= penalidadeErroSegundos;
            MostrarFeedback("<color=#FF3333>-20s! Essa palavra está correta.</color>");
            botoesPalavras[indiceClicado].interactable = false;

            if (tempoRestante <= 0f)
            {
                tempoRestante = 0f;
                AtualizarTextoCronometro();
                Derrota();
            }
            else
            {
                AtualizarTextoCronometro();
            }
        }
    }

    void MostrarFeedback(string mensagem)
    {
        if (textoFeedback == null) return;
        StopAllCoroutines();
        StartCoroutine(RotinaFeedback(mensagem));
    }

    IEnumerator RotinaFeedback(string mensagem)
    {
        textoFeedback.text = mensagem;
        yield return new WaitForSeconds(1.5f);
        textoFeedback.text = "";
    }

    void Derrota()
    {
        jogoAtivo = false;
        if (painelDerrota != null) painelDerrota.SetActive(true);
    }

    void Vitoria()
    {
        jogoAtivo = false;
        PlayerPrefs.SetInt("Tutorial2Concluido", 1);
        PlayerPrefs.Save();
        if (painelVitoria != null) painelVitoria.SetActive(true);
    }

    public void ReiniciarFase()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IrProximaFase()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeProximaCena);
    }
}