using UnityEngine;
using UnityEngine.SceneManagement;

public class NavegarMundos : MonoBehaviour
{
    [Header("Nomes Exatos das Cenas dos Mundos")]
    public string nomeCenaMundo1 = "Mundo1";
    public string nomeCenaMundo2 = "Mundo2";
    public string nomeCenaMundo3 = "Mundo3";
    public string nomeCenaMundo4 = "Mundo4";

    public void SelecionarMundo1()
    {
        SceneManager.LoadScene(nomeCenaMundo1);
    }

    public void SelecionarMundo2()
    {
        SceneManager.LoadScene(nomeCenaMundo2);
    }

    public void SelecionarMundo3()
    {
        SceneManager.LoadScene(nomeCenaMundo3);
    }

    public void SelecionarMundo4()
    {
        SceneManager.LoadScene(nomeCenaMundo4);
    }
}