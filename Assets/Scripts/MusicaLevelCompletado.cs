using UnityEngine;

public class MusicaLevelCompletado : MonoBehaviour
{
    public AudioClip musicaLevelCompletado;

    public void TocarMusicaLevelCompletado()
    {
        GameManager.Audios.TocarMusica(musicaLevelCompletado);
    }
}