using UnityEngine;

public class RegistrarConclusaoMundo4 : MonoBehaviour
{
    [Header("Chave de Conclusão do Mundo 4")]
    [Tooltip("Esta mesma chave pode ser usada na porta de saída ou para liberar o próximo nível/tela final.")]
    public string chaveConclusao = "Mundo4Concluido";

    // Chame este método quando o jogador vencer/concluir o desafio do Mundo 4
    public void ConcluirMundo4()
    {
        PlayerPrefs.SetInt(chaveConclusao, 1);
        PlayerPrefs.Save();
        Debug.Log(chaveConclusao + " salvo com sucesso!");
    }
}