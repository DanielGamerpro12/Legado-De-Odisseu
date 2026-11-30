
using UnityEngine;

public class MusicaFase : MonoBehaviour
{
    [Header("Áudio da fase")]
    public AudioClip musicaDaFase;
    public AudioClip somDaChuva;

    private void Start()
    {
        GameManager.Audios.TocarMusica(musicaDaFase);

        GameManager.Audios.TocarChuva(somDaChuva);
    }
}
