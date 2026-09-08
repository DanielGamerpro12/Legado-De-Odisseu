using UnityEngine;

public class AudioMng : MonoBehaviour
{
    public AudioSource audioMusica;
    public AudioSource audioSFX;

    public static AudioMng instance;
    private AudioSource audioSource;

    void Awake()
    {
        instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public void AtualizarVolumes(float volumeMusica, float volumeSFX)
    {
        audioMusica.volume = volumeMusica;
        audioSFX.volume = volumeSFX;

        //Atualizar volumes na memoria
        DBMng.SalvarVolumes(volumeMusica, volumeSFX);
    }

    public void TocarSom(AudioClip som)
    {
        audioSource.PlayOneShot(som);
    }


}
