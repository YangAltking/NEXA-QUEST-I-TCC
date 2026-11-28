using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class PostItUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [HideInInspector] public CategoriaPasta categoriaCorreta;
    [HideInInspector] public GerenciadorTutorial1 gerenciador;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Canvas canvasPrincipal;
    private Vector2 posicaoInicial;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        canvasPrincipal = GetComponentInParent<Canvas>();
    }

    public void Configurar(Sprite sprite, CategoriaPasta categoria, GerenciadorTutorial1 gerenciadorRef)
    {
        GetComponent<Image>().sprite = sprite;
        categoriaCorreta = categoria;
        gerenciador = gerenciadorRef;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        posicaoInicial = rectTransform.anchoredPosition;
        canvasGroup.blocksRaycasts = false;
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (canvasPrincipal != null)
        {
            rectTransform.anchoredPosition += eventData.delta / canvasPrincipal.scaleFactor;

            RectTransform canvasRect = canvasPrincipal.GetComponent<RectTransform>();

            float metadeLarguraPostIt = rectTransform.rect.width * 0.5f;
            float metadeAlturaPostIt = rectTransform.rect.height * 0.5f;

            float limiteX = (canvasRect.rect.width * 0.5f) - metadeLarguraPostIt;
            float limiteY = (canvasRect.rect.height * 0.5f) - metadeAlturaPostIt;

            Vector2 posTravada = rectTransform.anchoredPosition;
            posTravada.x = Mathf.Clamp(posTravada.x, -limiteX, limiteX);
            posTravada.y = Mathf.Clamp(posTravada.y, -limiteY, limiteY);

            rectTransform.anchoredPosition = posTravada;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
    }

    public void VoltarParaMesa()
    {
        rectTransform.anchoredPosition = posicaoInicial;
    }
}