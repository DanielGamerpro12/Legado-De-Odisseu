using UnityEngine;

public class MusicaGameOver : MonoBehaviour
{
    public AudioClip musicaGameOver;

    public void TocarMusicaGameOver()
    {
        GameManager.Audios.TocarMusica(musicaGameOver);
    }
}