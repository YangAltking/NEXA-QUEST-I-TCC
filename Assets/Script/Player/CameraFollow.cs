using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform alvo;          // O objeto que a câmera vai seguir (Player)
    public float suavidade = 0.15f; // Quanto menor, mais rápido ela acompanha (0 = colada)

    private Vector3 velocidadeAtual = Vector3.zero;

    void LateUpdate()
    {
        if (alvo == null) return;

        // Mantém o Z original da câmera (-10) para não sumir com o cenário 2D
        Vector3 posicaoDesejada = new Vector3(alvo.position.x, alvo.position.y, transform.position.z);

        // Move a câmera suavemente até o personagem
        transform.position = Vector3.SmoothDamp(transform.position, posicaoDesejada, ref velocidadeAtual, suavidade);
    }
}