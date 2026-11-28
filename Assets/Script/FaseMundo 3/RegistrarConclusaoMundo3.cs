using UnityEngine;

public class RegistrarConclusaoMundo3 : MonoBehaviour
{
    [Header("Chave de Conclusão do Mundo 3")]
    [Tooltip("Esta mesma chave pode ser usada na porta de saída ou para liberar o próximo nível/tela final.")]
    public string chaveConclusao = "Mundo3Concluido";

    // Chame este método quando o jogador vencer/concluir o desafio do Mundo 3
    public void ConcluirMundo3()
    {
        PlayerPrefs.SetInt(chaveConclusao, 1);
        PlayerPrefs.Save();
        Debug.Log(chaveConclusao + " salvo com sucesso!");
    }
}