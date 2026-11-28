using UnityEngine;
using UnityEngine.SceneManagement;

public class IrParaCreditos : MonoBehaviour
{
    [Header("Nome Exato da Cena de Créditos")]
    public string nomeCenaCreditos = "Creditos"; // Confira se o nome da cena na pasta Scenes é idêntico

    // Função para ligar no evento On Click () do botão "Créditos"
    public void AbrirCreditos()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeCenaCreditos);
    }
}