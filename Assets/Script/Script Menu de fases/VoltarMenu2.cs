using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class VoltarMenu2 : MonoBehaviour
{
    [Header("Nome Exato da Cena Inicial")]
    public string nomeCenaInicial = "Menu Inicial";

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            VoltarParaTelaInicial();
        }
    }

    public void VoltarParaTelaInicial()
    {
        SceneManager.LoadScene(nomeCenaInicial);
    }
}