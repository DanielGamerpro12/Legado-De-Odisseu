
using System.Collections.Generic;
using UnityEngine;

public class AudioMng : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource audioMusica;
    public AudioSource audioSFX;
    public AudioSource audioMarcha;
    public AudioSource audioChuva;

    [Header("Volumes")]
    [Range(0f, 1f)]
    public float volumeAmbiente = 0.7f;

    private HashSet<GameObject> inimigosMarchando =
        new HashSet<GameObject>();

    private void Start()
    {
        Configuracao config = DBMng.ObterConfiguracao();

        AtualizarVolumesSemSalvar(
            config.volumeMusica,
            config.volumeSFX
        );

        AtualizarVolumeAmbiente(volumeAmbiente);
    }

    // -------------------------
    // VOLUMES
    // -------------------------

    public void AtualizarVolumes(float volumeMusica, float volumeSFX)
    {
        AtualizarVolumesSemSalvar(volumeMusica, volumeSFX);

        DBMng.SalvarVolumes(volumeMusica, volumeSFX);
    }

    private void AtualizarVolumesSemSalvar(
        float volumeMusica,
        float volumeSFX)
    {
        if (audioMusica != null)
            audioMusica.volume = volumeMusica;

        if (audioSFX != null)
            audioSFX.volume = volumeSFX;

        if (audioMarcha != null)
            audioMarcha.volume = volumeSFX;

        if (audioChuva != null)
            audioChuva.volume = volumeAmbiente;
    }

    public void AtualizarVolumeAmbiente(float volume)
    {
        volumeAmbiente = Mathf.Clamp01(volume);

        if (audioChuva != null)
            audioChuva.volume = volumeAmbiente;
    }

    // -------------------------
    // MÚSICAS
    // -------------------------

    public void TocarMusica(AudioClip musica)
    {
        if (audioMusica == null || musica == null)
            return;

        if (audioMusica.clip == musica && audioMusica.isPlaying)
            return;

        audioMusica.Stop();
        audioMusica.clip = musica;
        audioMusica.loop = true;
        audioMusica.Play();
    }

    public void PararMusica()
    {
        if (audioMusica == null)
            return;

        audioMusica.Stop();
        audioMusica.clip = null;
    }

    // -------------------------
    // EFEITOS SONOROS
    // -------------------------

    public void TocarSom(AudioClip som)
    {
        if (audioSFX != null && som != null)
            audioSFX.PlayOneShot(som);
    }

    // -------------------------
    // MARCHA DOS INIMIGOS
    // -------------------------

    public void RegistrarInimigoMarchando(GameObject inimigo)
    {
        if (inimigo == null)
            return;

        bool adicionou = inimigosMarchando.Add(inimigo);

        if (adicionou && inimigosMarchando.Count == 1)
            IniciarMarcha();
    }

    public void RemoverInimigoMarchando(GameObject inimigo)
    {
        if (inimigo == null)
            return;

        inimigosMarchando.Remove(inimigo);

        if (inimigosMarchando.Count == 0)
            PararMarcha();
    }

    private void IniciarMarcha()
    {
        if (audioMarcha == null || audioMarcha.isPlaying)
            return;

        audioMarcha.loop = true;
        audioMarcha.Play();
    }

    private void PararMarcha()
    {
        if (audioMarcha != null)
            audioMarcha.Stop();
    }

    // -------------------------
    // CHUVA
    // -------------------------

    public void IniciarChuva()
    {
        if (audioChuva == null || audioChuva.isPlaying)
            return;

        audioChuva.loop = true;
        audioChuva.Play();
    }

    public void PararChuva()
    {
        if (audioChuva != null)
            audioChuva.Stop();
    }

    public void TocarChuva(AudioClip chuva)
    {
        if (audioChuva == null || chuva == null)
            return;

        audioChuva.clip = chuva;
        audioChuva.loop = true;
        audioChuva.Play();
    }
}
