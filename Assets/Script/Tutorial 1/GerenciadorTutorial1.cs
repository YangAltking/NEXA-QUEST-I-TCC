using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public enum CategoriaPasta
{
    Urgente,
    Falacia,
    Revisar
}

[System.Serializable]
public class DadosPostIt
{
    public Sprite artePostIt; // Arraste aqui o sprite de cada Post-it (1 a 6)
    public CategoriaPasta categoriaCorreta;
}

public class GerenciadorTutorial1 : MonoBehaviour
{
    [Header("Diálogo Introdutório")]
    public DialogoIntroducaoTutorial dialogoIntroducao;

    [Header("Lista dos 6 Post-its (Sprites prontos)")]
    public List<DadosPostIt> listaPostIts;
    public bool embaralharOrdem = true; // Sorteia a ordem sem nunca repetir nenhum sprite

    [Header("Spawn na UI")]
    public GameObject prefabPostIt;
    public RectTransform areaSpawn;

    [Header("Barra de Estresse")]
    public Slider barraEstresse;
    public int estresseMaximo = 10;
    public float intervaloEstresse = 2f;

    [Header("Fim do Desafio")]
    public GameObject painelVitoria;
    public GameObject painelDerrota;

    private List<DadosPostIt> baralhoDePostIts;
    private int estresseAtual;
    private int postItsNaTela = 0;
    private int postItsConcluidos = 0;
    private float cronometroEstresse = 0f;
    private bool jogoAtivo = true;

    void Start()
    {
        if (dialogoIntroducao == null)
            dialogoIntroducao = FindFirstObjectByType<DialogoIntroducaoTutorial>();

        estresseAtual = estresseMaximo;
        if (barraEstresse != null)
        {
            barraEstresse.maxValue = estresseMaximo;
            barraEstresse.value = estresseAtual;
        }

        if (painelVitoria != null) painelVitoria.SetActive(false);
        if (painelDerrota != null) painelDerrota.SetActive(false);

        PrepararBaralhoSemRepeticao();
        StartCoroutine(RotinaGerarPostIts());
    }

    void PrepararBaralhoSemRepeticao()
    {
        baralhoDePostIts = new List<DadosPostIt>(listaPostIts);

        if (embaralharOrdem)
        {
            for (int i = baralhoDePostIts.Count - 1; i > 0; i--)
            {
                int indiceAleatorio = Random.Range(0, i + 1);
                DadosPostIt temp = baralhoDePostIts[i];
                baralhoDePostIts[i] = baralhoDePostIts[indiceAleatorio];
                baralhoDePostIts[indiceAleatorio] = temp;
            }
        }
    }

    void Update()
    {
        if (!jogoAtivo) return;
        if (dialogoIntroducao != null && dialogoIntroducao.EstaAberto) return;

        if (postItsNaTela > 1)
        {
            cronometroEstresse += Time.deltaTime;
            if (cronometroEstresse >= intervaloEstresse)
            {
                cronometroEstresse = 0f;
                PerderEstresse(1);
            }
        }
        else
        {
            cronometroEstresse = 0f;
        }
    }

    IEnumerator RotinaGerarPostIts()
    {
        // Fica travado aqui até o diálogo terminar
        yield return new WaitWhile(() => dialogoIntroducao != null && dialogoIntroducao.EstaAberto);

        while (baralhoDePostIts.Count > 0)
        {
            if (!jogoAtivo) yield break;

            DadosPostIt proximo = baralhoDePostIts[0];
            baralhoDePostIts.RemoveAt(0);

            CriarPostIt(proximo);
            yield return new WaitForSeconds(2f);
        }
    }

    void CriarPostIt(DadosPostIt dados)
    {
        GameObject novoObj = Instantiate(prefabPostIt, areaSpawn);
        RectTransform rt = novoObj.GetComponent<RectTransform>();

        float metadeLargura = (areaSpawn.rect.width / 2f) - 100f;
        float metadeAltura = (areaSpawn.rect.height / 2f) - 100f;
        rt.anchoredPosition = new Vector2(
            Random.Range(-metadeLargura, metadeLargura),
            Random.Range(-metadeAltura, metadeAltura)
        );

        PostItUI postIt = novoObj.GetComponent<PostItUI>();
        postIt.Configurar(dados.artePostIt, dados.categoriaCorreta, this);

        postItsNaTela++;
    }

    public void AoClassificarPostIt(PostItUI postIt, bool acertou)
    {
        if (!jogoAtivo) return;
        if (dialogoIntroducao != null && dialogoIntroducao.EstaAberto) return;

        if (!acertou)
        {
            PerderEstresse(1);
            return;
        }

        postItsNaTela--;
        postItsConcluidos++;

        if (postItsConcluidos >= listaPostIts.Count && estresseAtual > 0)
        {
            jogoAtivo = false;
            if (painelVitoria != null) painelVitoria.SetActive(true);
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

    public void ReiniciarCena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VoltarParaMundo1()
    {
        // Troque "Mundo1" pelo nome EXATO da sua cena do Mundo 1
        SceneManager.LoadScene("Mundo1");
    }
}