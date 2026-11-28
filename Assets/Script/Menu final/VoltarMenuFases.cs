using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class VoltarMenuFases : MonoBehaviour
{
    [Header("Nome Exato da Cena de Seleção de Fases")]
    public string nomeCenaMenuFases = "Menu de fases"; // Confira se o nome da cena na pasta Scenes é idêntico

    [Header("Atalho de Teclado")]
    public bool permitirEsc = true;

    void Update()
    {
        if (permitirEsc && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            VoltarParaMenuDeFases();
        }
    }

    // Função para ligar no evento On Click () do botão "Voltar"
    public void VoltarParaMenuDeFases()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeCenaMenuFases);
    }
}