using UnityEngine;

public class SomBotao : MonoBehaviour
{
    public AudioClip somClique;

    public void Clique()
    {
        AudioMng.instance.TocarSom(somClique);
    }
}