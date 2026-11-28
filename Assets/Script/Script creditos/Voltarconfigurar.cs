using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Voltarconfigurar : MonoBehaviour
{
    [Header("Nome Exato da Cena de Configurações")]
    public string nomeCenaConfigurar = "Configurar"; // Nome exato da cena na pasta Scenes

    void Update()
    {
        // Volta para a tela de configurações ao apertar ESC
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            VoltarParaConfigurar();
        }
    }

    // Função para ligar no botão "Voltar"
    public void VoltarParaConfigurar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeCenaConfigurar);
    }
}