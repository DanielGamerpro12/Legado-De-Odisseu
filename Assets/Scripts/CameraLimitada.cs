using UnityEngine;
using UnityEngine.InputSystem;

public class CameraLimitada : MonoBehaviour
{
    [Header("Velocidade")]
    public float velocidadeMouse = 0.02f;
    public float velocidadeToque = 0.02f;

    [Header("Limites Verticais")]
    public float limiteCima = 10f;
    public float limiteBaixo = -10f;

    [Header("Limites Horizontais")]
    public float limiteDireita = 10f;
    public float limiteEsquerda = -10f;

    private Vector3 posicaoInicial;

    private void Start()
    {
        posicaoInicial = transform.position;
    }

    private void Update()
    {
        MoverCamera();
        LimitarCamera();
    }

    void MoverCamera()
    {
        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.isPressed)
            {
                Vector2 movimento = Mouse.current.delta.ReadValue();

                transform.position -= new Vector3(
                    movimento.x * velocidadeMouse,
                    movimento.y * velocidadeMouse,
                    0
                );
            }
        }

        if (Touchscreen.current != null)
        {
            var toque = Touchscreen.current.primaryTouch;

            if (toque.press.isPressed)
            {
                Vector2 movimento = toque.delta.ReadValue();

                transform.position -= new Vector3(
                    movimento.x * velocidadeToque,
                    movimento.y * velocidadeToque,
                    0
                );
            }
        }
    }

    void LimitarCamera()
    {
        Vector3 posicao = transform.position;

        // Limite esquerda/direita
        posicao.x = Mathf.Clamp(
            posicao.x,
            posicaoInicial.x + limiteEsquerda,
            posicaoInicial.x + limiteDireita
        );

        // Limite baixo/cima
        posicao.y = Mathf.Clamp(
            posicao.y,
            posicaoInicial.y + limiteBaixo,
            posicaoInicial.y + limiteCima
        );

        transform.position = posicao;
    }
}