using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class VideoCena : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string cenaDestino;

    private void Start()
    {
        videoPlayer.loopPointReached += VideoTerminou;
        videoPlayer.Play();
    }

    private void VideoTerminou(VideoPlayer vp)
    {
        SceneManager.LoadScene(cenaDestino);
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= VideoTerminou;
        }
    }
}