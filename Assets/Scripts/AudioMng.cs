using UnityEngine;

public class AudioMng : MonoBehaviour
{
    public AudioSource audioMusica;
    public AudioSource audioSFX;
    public AudioSource audioMarcha;

    private void Start()
    {
        Configuracao config = DBMng.ObterConfiguracao();

        AtualizarVolumesSemSalvar(
            config.volumeMusica,
            config.volumeSFX
        );
    }

    public void AtualizarVolumes(float volumeMusica, float volumeSFX)
    {
        AtualizarVolumesSemSalvar(volumeMusica, volumeSFX);

        DBMng.SalvarVolumes(volumeMusica, volumeSFX);
    }

    private void AtualizarVolumesSemSalvar(float volumeMusica, float volumeSFX)
    {
        // Garante que valores muito próximos de zero sejam realmente zero
        if (volumeMusica <= 0.01f)
            volumeMusica = 0f;

        if (volumeSFX <= 0.01f)
            volumeSFX = 0f;

        if (audioMusica != null)
        {
            audioMusica.volume = volumeMusica;
        }

        if (audioSFX != null)
        {
            audioSFX.volume = volumeSFX;
        }

        if (audioMarcha != null)
        {
            audioMarcha.volume = volumeSFX;
        }
    }

    public void TocarMusica(AudioClip musica)
    {
        if (audioMusica == null || musica == null)
            return;

        audioMusica.Stop();

        audioMusica.clip = musica;
        audioMusica.loop = true;
        audioMusica.Play();
    }

    public void TocarMusicaUmaVez(AudioClip musica)
    {
        if (audioMusica == null || musica == null)
            return;

        audioMusica.Stop();

        audioMusica.clip = musica;
        audioMusica.loop = false;
        audioMusica.Play();
    }

    public void PararMusica()
    {
        if (audioMusica == null)
            return;

        audioMusica.Stop();
        audioMusica.clip = null;
    }

    public void TocarSom(AudioClip som)
    {
        if (audioSFX != null && som != null)
        {
            audioSFX.PlayOneShot(som);
        }
    }

    public void IniciarMarcha()
    {
        if (audioMarcha == null)
            return;

        if (!audioMarcha.isPlaying)
        {
            audioMarcha.loop = true;
            audioMarcha.Play();
        }
    }

    public void PararMarcha()
    {
        if (audioMarcha == null)
            return;

        audioMarcha.Stop();
        audioMarcha.clip = null;
    }

    private void OnDisable()
    {
        PararMarcha();
    }

    private void OnDestroy()
    {
        PararMarcha();
    }
}