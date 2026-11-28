using UnityEngine;

public class RegistrarConclusaoMundo2 : MonoBehaviour
{
    [Header("Chave de Conclusão do Mundo 2")]
    [Tooltip("Esta mesma chave deve ser usada na porta de saída (se houver) e no botão do Mundo 3.")]
    public string chaveConclusao = "Mundo2Concluido";

    // Chame este método quando o jogador vencer/concluir o desafio do Mundo 2
    public void ConcluirMundo2()
    {
        PlayerPrefs.SetInt(chaveConclusao, 1);
        PlayerPrefs.Save();
        Debug.Log(chaveConclusao + " salvo com sucesso!");
    }
}