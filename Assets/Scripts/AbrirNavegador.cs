
    using UnityEngine;

public class AbrirSite : MonoBehaviour
{
    public void Abrir(string url)
    {
        Application.OpenURL(url);
    }
}
