using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class PastaDestinoMundo2 : MonoBehaviour, IDropHandler
{
    public CategoriaPastaMundo2 categoriaDestaPasta;

    [Header("Contador desta Pasta")]
    public TextMeshProUGUI textoContadorPasta;
    public int totalNestaPasta = 10;
    private int quantidadeAtual = 0;

    void Start()
    {
        AtualizarContador();
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            PostItUIMundo2 postIt = eventData.pointerDrag.GetComponent<PostItUIMundo2>();

            if (postIt != null)
            {
                bool acertou = (postIt.categoriaCorreta == categoriaDestaPasta);

                if (postIt.gerenciador != null)
                {
                    postIt.gerenciador.AoClassificarPostIt(postIt, acertou);
                }

                if (acertou)
                {
                    quantidadeAtual++;
                    AtualizarContador();
                    Destroy(postIt.gameObject);
                }
                else
                {
                    postIt.VoltarParaMesa();
                }
            }
        }
    }

    void AtualizarContador()
    {
        if (textoContadorPasta != null)
        {
            textoContadorPasta.text = $"{quantidadeAtual}/{totalNestaPasta}";
        }
    }
}