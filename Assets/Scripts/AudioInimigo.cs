
using UnityEngine;

public class AudioInimigo : MonoBehaviour
{
    private void OnEnable()
    {
        if (GameManager.Audios != null)
        {
            GameManager.Audios.RegistrarInimigoMarchando(
                gameObject
            );
        }
    }

    private void OnDisable()
    {
        if (GameManager.Audios != null)
        {
            GameManager.Audios.RemoverInimigoMarchando(
                gameObject
            );
        }
    }
}
