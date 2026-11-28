using UnityEngine;

public class RegistrarConclusaoTutorial1 : MonoBehaviour
{
    [Header("Qual tutorial é esta cena? (1, 2 ou 3)")]
    [Range(1, 3)]
    public int numeroDesteTutorial = 1;

    // Chame este método quando o jogador vencer/concluir o tutorial
    public void ConcluirTutorial()
    {
        string chave = "RegistrarConclusaoTutorial" + numeroDesteTutorial;
        PlayerPrefs.SetInt(chave, 1);
        PlayerPrefs.Save();
        Debug.Log(chave + " salvo com sucesso!");
    }
}