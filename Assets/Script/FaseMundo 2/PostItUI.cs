using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PostItUIMundo2 : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [HideInInspector] public CategoriaPastaMundo2 categoriaCorreta;
    [HideInInspector] public GerenciadorMundo2 gerenciador;

    private RectTransform rectTransform;
    private RectTransform paiRectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private Image imagemPostIt;

    private Vector2 posicaoOriginalNaMesa;
    private Vector2 offsetClique;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        imagemPostIt = GetComponent<Image>();
        canvas = GetComponentInParent<Canvas>();
        paiRectTransform = transform.parent as RectTransform;
    }

    public void Configurar(Sprite spriteArte, CategoriaPastaMundo2 categoria, GerenciadorMundo2 gerenciadorRef)
    {
        categoriaCorreta = categoria;
        gerenciador = gerenciadorRef;

        if (imagemPostIt == null)
            imagemPostIt = GetComponent<Image>();

        if (imagemPostIt != null && spriteArte != null)
            imagemPostIt.sprite = spriteArte;

        // Salva a posição inicial na mesa para poder voltar caso erre a pasta
        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();

        posicaoOriginalNaMesa = rectTransform.anchoredPosition;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (canvas == null) canvas = GetComponentInParent<Canvas>();
        if (paiRectTransform == null) paiRectTransform = transform.parent as RectTransform;

        posicaoOriginalNaMesa = rectTransform.anchoredPosition;

        // Traz o post-it para frente dos outros na mesa
        transform.SetAsLastSibling();

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false;
            canvasGroup.alpha = 0.85f;
        }

        // Calcula o ponto exato onde o mouse clicou dentro do post-it
        Camera cam = (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay) ? canvas.worldCamera : null;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(paiRectTransform, eventData.position, cam, out Vector2 pontoLocalMouse))
        {
            offsetClique = rectTransform.anchoredPosition - pontoLocalMouse;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (paiRectTransform == null) return;

        Camera cam = (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay) ? canvas.worldCamera : null;

        // Converte a posição real do mouse para a escala exata do Canvas
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(paiRectTransform, eventData.position, cam, out Vector2 pontoLocalMouse))
        {
            rectTransform.anchoredPosition = pontoLocalMouse + offsetClique;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
            canvasGroup.alpha = 1f;
        }
    }

    public void VoltarParaMesa()
    {
        if (rectTransform != null)
            rectTransform.anchoredPosition = posicaoOriginalNaMesa;
    }
}