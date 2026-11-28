using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public enum CategoriaPastaMundo2
{
    Urgente,
    Falacia,
    Revisar
}

[System.Serializable]
public class DadosPostItMundo2
{
    public Sprite artePostIt; // Arraste aqui o sprite de cada Post-it
    public CategoriaPastaMundo2 categoriaCorreta;
}

public class GerenciadorMundo2 : MonoBehaviour
{
    [Header("Lista dos Post-its (Sprites prontos)")]
    public List<DadosPostItMundo2> listaPostIts;
    public bool embaralharOrdem = true; // Sorteia a ordem sem nunca repetir nenhum sprite

    [Header("Spawn na UI")]
    public GameObject prefabPostIt;
    public RectTransform areaSpawn;
    public float intervaloSpawn = 2f;

    [Header("Contador na UI")]
    public TextMeshProUGUI textoContadorPostIts;

    [Header("Barra de Estresse")]
    public Slider barraEstresse;
    public int estresseMaximo = 10;
    [Tooltip("A partir de quantos post-its na tela o estresse começa a cair.")]
    public int limitePostItsParaPerderEstresse = 3;
    [Tooltip("A cada quantos segundos perde 1 de estresse quando há 3 ou mais post-its na tela.")]
    public float intervaloPerdaEstresse = 2f;
    [Tooltip("A cada quantos segundos recupera 1 de estresse quando há menos de 3 post-its na tela.")]
    public float intervaloRecuperacaoEstresse = 2f;

    [Header("Fim do Desafio")]
    public GameObject painelVitoria;
    public GameObject painelDerrota;

    [Header("Cena de Retorno")]
    public string nomeCenaMundo2 = "Mundo2";

    private List<DadosPostItMundo2> baralhoDePostIts;
    private int estresseAtual;
    private int postItsNaTela = 0;
    private int postItsConcluidos = 0;
    private float cronometroEstresse = 0f;
    private float cronometroRecuperacao = 0f;
    private bool jogoAtivo = true;

    void Start()
    {
        Time.timeScale = 1f;

        estresseAtual = estresseMaximo;
        if (barraEstresse != null)
        {
            barraEstresse.maxValue = estresseMaximo;
            barraEstresse.value = estresseAtual;
        }

        if (painelVitoria != null) painelVitoria.SetActive(false);
        if (painelDerrota != null) painelDerrota.SetActive(false);

        AtualizarTextoContador();
        PrepararBaralhoSemRepeticao();
        StartCoroutine(RotinaGerarPostIts());
    }

    void PrepararBaralhoSemRepeticao()
    {
        baralhoDePostIts = new List<DadosPostItMundo2>(listaPostIts);

        if (embaralharOrdem)
        {
            for (int i = baralhoDePostIts.Count - 1; i > 0; i--)
            {
                int indiceAleatorio = Random.Range(0, i + 1);
                DadosPostItMundo2 temp = baralhoDePostIts[i];
                baralhoDePostIts[i] = baralhoDePostIts[indiceAleatorio];
                baralhoDePostIts[indiceAleatorio] = temp;
            }
        }
    }

    void Update()
    {
        if (!jogoAtivo) return;

        // 3 ou mais post-its na tela -> perde estresse
        if (postItsNaTela >= limitePostItsParaPerderEstresse)
        {
            cronometroRecuperacao = 0f;
            cronometroEstresse += Time.deltaTime;

            if (cronometroEstresse >= intervaloPerdaEstresse)
            {
                cronometroEstresse = 0f;
                PerderEstresse(1);
            }
        }
        // Menos de 3 post-its na tela -> recupera estresse de volta até o máximo
        else
        {
            cronometroEstresse = 0f;

            if (estresseAtual < estresseMaximo)
            {
                cronometroRecuperacao += Time.deltaTime;
                if (cronometroRecuperacao >= intervaloRecuperacaoEstresse)
                {
                    cronometroRecuperacao = 0f;
                    RecuperarEstresse(1);
                }
            }
            else
            {
                cronometroRecuperacao = 0f;
            }
        }
    }

    IEnumerator RotinaGerarPostIts()
    {
        while (baralhoDePostIts.Count > 0)
        {
            if (!jogoAtivo) yield break;

            DadosPostItMundo2 proximo = baralhoDePostIts[0];
            baralhoDePostIts.RemoveAt(0);

            CriarPostIt(proximo);
            yield return new WaitForSeconds(intervaloSpawn);
        }
    }

    void CriarPostIt(DadosPostItMundo2 dados)
    {
        GameObject novoObj = Instantiate(prefabPostIt, areaSpawn);
        RectTransform rt = novoObj.GetComponent<RectTransform>();

        float metadeLargura = (areaSpawn.rect.width / 2f) - 100f;
        float metadeAltura = (areaSpawn.rect.height / 2f) - 100f;
        rt.anchoredPosition = new Vector2(
            Random.Range(-metadeLargura, metadeLargura),
            Random.Range(-metadeAltura, metadeAltura)
        );

        PostItUIMundo2 postIt = novoObj.GetComponent<PostItUIMundo2>();
        postIt.Configurar(dados.artePostIt, dados.categoriaCorreta, this);

        postItsNaTela++;
    }

    public void AoClassificarPostIt(PostItUIMundo2 postIt, bool acertou)
    {
        if (!jogoAtivo) return;

        if (!acertou)
        {
            PerderEstresse(1);
            return;
        }

        postItsNaTela--;
        postItsConcluidos++;
        AtualizarTextoContador();

        if (postItsConcluidos >= listaPostIts.Count && estresseAtual > 0)
        {
            jogoAtivo = false;
            if (painelVitoria != null) painelVitoria.SetActive(true);
        }
    }

    void AtualizarTextoContador()
    {
        if (textoContadorPostIts != null)
        {
            textoContadorPostIts.text = $"{postItsConcluidos}/{listaPostIts.Count}";
        }
    }

    void PerderEstresse(int quantidade)
    {
        estresseAtual = Mathf.Max(0, estresseAtual - quantidade);
        if (barraEstresse != null)
            barraEstresse.value = estresseAtual;

        if (estresseAtual <= 0)
        {
            jogoAtivo = false;
            if (painelDerrota != null) painelDerrota.SetActive(true);
        }
    }

    void RecuperarEstresse(int quantidade)
    {
        estresseAtual = Mathf.Min(estresseMaximo, estresseAtual + quantidade);
        if (barraEstresse != null)
            barraEstresse.value = estresseAtual;
    }

    public void ReiniciarCena()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VoltarParaMundo2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeCenaMundo2);
    }
}