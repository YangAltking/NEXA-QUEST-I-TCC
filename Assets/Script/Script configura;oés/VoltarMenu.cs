using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class VoltarMenu : MonoBehaviour
{
    [Header("Nome Exato da Cena Inicial")]
    public string nomeCenaInicial = "Menu inicial"; // Troque pelo nome exato da sua cena inicial

    void Update()
    {
        // Opcional: volta para o menu inicial se apertar a tecla ESC
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            VoltarParaTelaInicial();
        }
    }

    // Função para ligar no botão "Voltar"
    public void VoltarParaTelaInicial()
    {
        SceneManager.LoadScene("Menu Inicial");
    }
}