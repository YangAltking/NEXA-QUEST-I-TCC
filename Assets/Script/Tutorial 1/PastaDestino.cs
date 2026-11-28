using UnityEngine;
using UnityEngine.EventSystems;

public class PastaDestino : MonoBehaviour, IDropHandler
{
    public CategoriaPasta categoriaDestaPasta;

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            PostItUI postIt = eventData.pointerDrag.GetComponent<PostItUI>();

            if (postIt != null)
            {
                bool acertou = (postIt.categoriaCorreta == categoriaDestaPasta);

                if (postIt.gerenciador != null)
                {
                    postIt.gerenciador.AoClassificarPostIt(postIt, acertou);
                }

                if (acertou)
                {
                    Destroy(postIt.gameObject);
                }
                else
                {
                    postIt.VoltarParaMesa();
                }
            }
        }
    }
}