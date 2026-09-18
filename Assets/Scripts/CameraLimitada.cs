
using UnityEngine;

public class CameraMouseLook : MonoBehaviour
{
    [Header("Sensibilidade")]
    public float sensibilidade = 3f;

    [Header("Limites do eixo X")]
    public float limiteXMin = -30f;
    public float limiteXMax = 30f;

    [Header("Limites do eixo Y")]
    public float limiteYMin = -45f;
    public float limiteYMax = 45f;

    private float rotacaoX;
    private float rotacaoY;

    private float rotacaoInicialX;
    private float rotacaoInicialY;

    void Start()
    {
        Vector3 rotacaoInicial = transform.eulerAngles;

        rotacaoInicialX = rotacaoInicial.x;
        rotacaoInicialY = rotacaoInicial.y;

        rotacaoX = 0f;
        rotacaoY = 0f;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        rotacaoY += mouseX * sensibilidade;
        rotacaoX -= mouseY * sensibilidade;

        rotacaoX = Mathf.Clamp(rotacaoX, limiteXMin, limiteXMax);
        rotacaoY = Mathf.Clamp(rotacaoY, limiteYMin, limiteYMax);

        transform.rotation = Quaternion.Euler(
            rotacaoInicialX + rotacaoX,
            rotacaoInicialY + rotacaoY,
            0f
        );
    }
}