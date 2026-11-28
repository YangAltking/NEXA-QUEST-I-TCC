using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class InteragirCena4 : MonoBehaviour
{
    [Header("Configuração da Cena")]
    public string Tutorial3; // Escreva o nome exato da cena que vai abrir

    [Header("Aviso Visual (Opcional)")]
    public GameObject avisoInteracao2; // Ex: um texto ou ícone de "[E]" em cima do objeto

    private bool jogadorPerto = false;

    void Start()
    {
        // Garante que o ícone de aviso comece escondido
        if (avisoInteracao2 != null)
            avisoInteracao2.SetActive(false);
    }

    void Update()
    {
        // Se o jogador estiver dentro da área e apertar a tecla E
        if (jogadorPerto && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(Tutorial3);
        }
    }

    // Detecta quando o Player entra na área do objeto
    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Player"))
        {
            jogadorPerto = true;
            if (avisoInteracao2 != null)
                avisoInteracao2.SetActive(true);
        }
    }

    // Detecta quando o Player sai de perto do objeto
    void OnTriggerExit2D(Collider2D outro)
    {
        if (outro.CompareTag("Player"))
        {
            jogadorPerto = false;
            if (avisoInteracao2 != null)
                avisoInteracao2.SetActive(false);
        }
    }
}