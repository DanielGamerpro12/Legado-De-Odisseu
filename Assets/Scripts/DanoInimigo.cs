using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DanoInimigo : MonoBehaviour
{
    public float vidaInimigo;
    public int valorInimigo;
    public Slider sldVidaInimigo;

    // Som tocado quando o inimigo morrer
    public AudioClip somMorte;

    private Animator animator;
    private bool estaMorto = false;

    private MarchaInimigosMng marchaInimigos;

    void Start()
    {
        animator = GetComponent<Animator>();

        sldVidaInimigo.maxValue = vidaInimigo;
        sldVidaInimigo.value = vidaInimigo;

        // Encontra o gerenciador da marcha
        marchaInimigos = FindFirstObjectByType<MarchaInimigosMng>();

        if (marchaInimigos != null)
        {
            marchaInimigos.AdicionarInimigo();
        }
    }

    public void EfetuarDanoAoInimigo(float valorDano)
    {
        if (CanvasGameMng.PannelGamePlay.FimDeJogo == true)
            return;

        if (estaMorto)
            return;

        vidaInimigo -= valorDano;

        if (vidaInimigo <= 0)
        {
            DestruirInimigo();
        }

        sldVidaInimigo.value = vidaInimigo;
    }

    public void DestruirInimigo()
    {
        if (estaMorto)
            return;

        estaMorto = true;
        vidaInimigo = 0;

        // Som de morte
        if (GameManager.Audios != null && somMorte != null)
        {
            GameManager.Audios.TocarSom(somMorte);
        }

        // Gerar moedas para o Player
        CanvasGameMng.PannelGamePlay.AdicionarMoedas(valorInimigo);

        CanvasGameMng.PannelGamePlay.TotalInimigosMortosPeloJogador += 1;

        CanvasGameMng.PannelGamePlay.ContarInimigoMorto();

        // Para o movimento
        InimigoIA ia = GetComponent<InimigoIA>();

        if (ia != null)
        {
            ia.CongelarInimigo();
        }

        // Descobre a direção que o inimigo estava andando
        float direcaoX = animator.GetFloat("DirecaoX");

        if (direcaoX < -0.1f)
        {
            animator.SetInteger("DirecaoMorte", 1);
        }
        else if (direcaoX > 0.1f)
        {
            animator.SetInteger("DirecaoMorte", 2);
        }
        else
        {
            animator.SetInteger("DirecaoMorte", 0);
        }

        // Ativa a animação de morte
        animator.SetTrigger("Morte");

        StartCoroutine(EsperarMorte());
    }

    private IEnumerator EsperarMorte()
    {
        yield return new WaitForSeconds(
            animator.GetCurrentAnimatorStateInfo(0).length
        );

        // Informa que o inimigo foi removido
        if (marchaInimigos != null)
        {
            marchaInimigos.RemoverInimigo();
        }

        // Destrói o inimigo
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Projetil"))
        {
            ProjetilControle projetil = collision.GetComponent<ProjetilControle>();

            if (projetil != null)
            {
                float valorDano = projetil.Dano;

                EfetuarDanoAoInimigo(valorDano);
            }

            Destroy(collision.gameObject);
        }
    }

    public float CalcularDanoAoJogador()
    {
        return valorInimigo * Constants.PORCENTAGEM_DANO_INIMIGO;
    }
}
