using UnityEngine;
using UnityEngine.SceneManagement;

public class PularCena : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void PularACena(string nomeCena)
    {
         SceneManager.LoadScene(nomeCena);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
