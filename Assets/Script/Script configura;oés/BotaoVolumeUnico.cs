using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem; // Biblioteca do novo Input System

public class BotaoVolumeUnico : MonoBehaviour
{
    [Header("Componentes")]
    public Image imagemDoBotao;
    public List<Sprite> spritesVolume;

    private int nivelAtual;

    void Start()
    {
        int maximo = spritesVolume.Count - 1;
        nivelAtual = PlayerPrefs.GetInt("VolumeGeral", maximo);
        nivelAtual = Mathf.Clamp(nivelAtual, 0, maximo);

        AtualizarBotaoEVolume();
    }

    void Update()
    {
        // Garante que existe um teclado conectado
        if (Keyboard.current == null) return;

        // Seta Direita ou Cima aumenta o volume
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            AumentarVolume();
        }
        // Seta Esquerda ou Baixo diminui o volume
        else if (Keyboard.current.leftArrowKey.wasPressedThisFrame || Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            DiminuirVolume();
        }
    }

    public void AumentarVolume()
    {
        if (nivelAtual < spritesVolume.Count - 1)
        {
            nivelAtual++;
            AtualizarBotaoEVolume();
        }
    }

    public void DiminuirVolume()
    {
        if (nivelAtual > 0)
        {
            nivelAtual--;
            AtualizarBotaoEVolume();
        }
    }

    void AtualizarBotaoEVolume()
    {
        if (spritesVolume.Count == 0) return;

        imagemDoBotao.sprite = spritesVolume[nivelAtual];

        float maximo = spritesVolume.Count - 1;
        AudioListener.volume = nivelAtual / maximo;

        PlayerPrefs.SetInt("VolumeGeral", nivelAtual);
        PlayerPrefs.Save();
    }
}