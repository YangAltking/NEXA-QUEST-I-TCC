using UnityEngine;
using UnityEngine.SceneManagement;

public class IrParaTelaFinal : MonoBehaviour
{
    [Header("Nome Exato da Cena Final")]
    public string nomeCenaFinal = "TelaFinal"; // Confira se o nome da cena na pasta Scenes é idêntico

    // Função para ligar no evento On Click () do botão
    public void AbrirTelaFinal()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeCenaFinal);
    }
}