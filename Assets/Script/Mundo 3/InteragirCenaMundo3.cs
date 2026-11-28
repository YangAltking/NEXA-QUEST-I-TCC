using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class InteragirCenaMundo3 : MonoBehaviour
{
    [Header("Configuração da Cena")]
    public string nomeCenaDestino = "FaseMundo3"; // Nome exato da cena que vai abrir

    [Header("Aviso Visual (Opcional)")]
    public GameObject avisoInteracao; // Ex: um texto ou ícone de "[E]" em cima do objeto

    private bool jogadorPerto = false;

    void Start()
    {
        if (avisoInteracao != null)
            avisoInteracao.SetActive(false);
    }

    void Update()
    {
        if (jogadorPerto && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(nomeCenaDestino);
        }
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Player"))
        {
            jogadorPerto = true;
            if (avisoInteracao != null)
                avisoInteracao.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D outro)
    {
        if (outro.CompareTag("Player"))
        {
            jogadorPerto = false;
            if (avisoInteracao != null)
                avisoInteracao.SetActive(false);
        }
    }
}