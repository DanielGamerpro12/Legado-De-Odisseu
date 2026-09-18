using UnityEngine;

public class CorvoVoador : MonoBehaviour
{
    [SerializeField] private float velocidade = 3f;

    private int direcao;
    private Animator animator;
    private Camera cam;

    public void ConfigurarDirecao(int novaDirecao)
    {
        direcao = novaDirecao;

        animator = GetComponent<Animator>();

        // Toca a animação correspondente
        if (direcao == 1)
        {
            animator.Play("Corvo_Direita");
        }
        else
        {
            animator.Play("Corvo_Esquerda");
        }
    }

    private void Start()
    {
        cam = Camera.main;
    }

    private void Update()
    {
        // Movimento
        transform.position += Vector3.right * direcao * velocidade * Time.deltaTime;

        // Verifica se saiu da tela
        Vector3 posicaoTela = cam.WorldToViewportPoint(transform.position);

        if (posicaoTela.x < -0.2f || posicaoTela.x > 1.2f)
        {
            Destroy(gameObject);
        }
    }
}