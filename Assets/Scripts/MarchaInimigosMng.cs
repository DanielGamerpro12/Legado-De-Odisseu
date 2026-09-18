using UnityEngine;

public class MarchaInimigosMng : MonoBehaviour
{
    private int quantidadeInimigos = 0;

    public void AdicionarInimigo()
    {
        quantidadeInimigos++;

        if (quantidadeInimigos == 1)
        {
            GameManager.Audios.IniciarMarcha();
        }
    }

    public void RemoverInimigo()
    {
        quantidadeInimigos--;

        if (quantidadeInimigos <= 0)
        {
            quantidadeInimigos = 0;
            GameManager.Audios.PararMarcha();
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Audios != null)
        {
            GameManager.Audios.PararMarcha();
        }
    }
}