using UnityEngine;
using UnityEngine.SceneManagement;

public class BotoesMenu : MonoBehaviour
{
    public void BotaoJogar()
    {
        SceneManager.LoadScene("Menu de fases");
    }

    public void BotaoConfigurar()
    {
        SceneManager.LoadScene("Configurar");
    }

    public void BotaoSair()
    {
        Debug.Log("Fechando o jogo...");
        Application.Quit();
    }
}