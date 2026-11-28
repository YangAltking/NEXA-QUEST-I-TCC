using UnityEngine;

public class AplicarSkinPlayer : MonoBehaviour
{
    [Header("Controlador da Skin Dourada")]
    [Tooltip("Arraste aqui o Animator Override Controller da skin dourada (Player_Dourado).")]
    public RuntimeAnimatorController animatorSkinDourada;

    private Animator animator;
    private RuntimeAnimatorController animatorComum;

    void Start()
    {
        animator = GetComponent<Animator>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator != null)
        {
            // Guarda o Animator original (Skin Comum) que já está no Player
            animatorComum = animator.runtimeAnimatorController;

            int skinEscolhida = PlayerPrefs.GetInt("SkinSelecionada", 0);

            if (skinEscolhida == 1 && animatorSkinDourada != null)
            {
                animator.runtimeAnimatorController = animatorSkinDourada;
            }
            else
            {
                animator.runtimeAnimatorController = animatorComum;
            }
        }
    }
}