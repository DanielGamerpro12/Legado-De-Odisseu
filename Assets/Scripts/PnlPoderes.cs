using UnityEngine;
using UnityEngine.UI;

public class PnlPoderes : MonoBehaviour
{
    [SerializeField] private Image[] imgBtns;
    [SerializeField] private GameObject[] btnBloqueios;

    private Animator animator;
    private bool estaAberto = false;

    private Poder[] poderesPlayer;

    private void Start()
    {
        animator = GetComponent<Animator>();

        ConfigurarIcones();
        AtualizarPoderesPlayer();
    }

    private void ConfigurarIcones()
    {
        // Limpa os ícones primeiro
        for (int i = 0; i < imgBtns.Length; i++)
        {
            if (imgBtns[i] != null)
            {
                imgBtns[i].sprite = null;
            }
        }

        // Percorre os PoderSO
        foreach (PoderSO poderSO in GameManager.GameData.poderes)
        {
            if (poderSO == null)
                continue;

            if (poderSO.poder == null)
                continue;

            int id = poderSO.poder.id;

            // ID começa em 1, mas o array começa em 0
            int indice = id - 1;

            if (indice < 0 || indice >= imgBtns.Length)
            {
                Debug.LogWarning(
                    $"PnlPoderes: ID do poder {id} não possui slot correspondente."
                );

                continue;
            }

            if (imgBtns[indice] != null)
            {
                imgBtns[indice].sprite = poderSO.icone;
            }
        }
    }

    private void AtualizarPoderesPlayer()
    {
        poderesPlayer = DBMng.ObterTodosPoderesPlayer();

        BloquearPoderes();

        foreach (Poder poder in poderesPlayer)
        {
            if (poder == null)
                continue;

            if (poder.quantidade <= 0)
                continue;

            int id = poder.id;

            // ID 1 -> slot 0
            // ID 2 -> slot 1
            // ID 3 -> slot 2
            int indice = id - 1;

            if (indice < 0 || indice >= btnBloqueios.Length)
            {
                Debug.LogWarning(
                    $"PnlPoderes: ID do poder {id} não possui bloqueio correspondente."
                );

                continue;
            }

            if (btnBloqueios[indice] != null)
            {
                btnBloqueios[indice].SetActive(false);
            }
        }
    }

    public void ExibirOuOcultarPainel()
    {
        if (!estaAberto)
        {
            animator.SetBool("exibirPainel", true);
            estaAberto = true;
        }
        else
        {
            animator.SetBool("exibirPainel", false);
            estaAberto = false;
        }
    }

    public void InvocarPoder(int id)
    {
        // ID do poder começa em 1
        // Slot da interface começa em 0
        int indice = id - 1;

        if (indice < 0 || indice >= btnBloqueios.Length)
        {
            Debug.LogWarning(
                $"PnlPoderes: Não existe slot para o poder ID {id}."
            );

            return;
        }

        // Se estiver bloqueado, não faz nada
        if (btnBloqueios[indice] != null &&
            btnBloqueios[indice].activeSelf)
        {
            return;
        }

        // Tenta consumir o poder
        if (!DBMng.ConsumirPoder(id))
            return;

        switch (id)
        {
            case 1:

                FindFirstObjectByType<HordaInimigosControle>()
                    .DestruirInimigosInstanciados();

                break;

            case 2:

                CanvasGameMng.PannelGamePlay
                    .IncrementarVidaJogador(
                        Constants.PORCENTAGEM_RECUPERACAO_VIDA
                    );

                break;

            case 3:

                FindFirstObjectByType<HordaInimigosControle>()
                    .CongelarInimigos();

                break;

            default:

                Debug.LogWarning(
                    $"PnlPoderes: Poder com ID {id} não possui ação configurada."
                );

                return;
        }

        // Bloqueia novamente depois de usar
        if (btnBloqueios[indice] != null)
        {
            btnBloqueios[indice].SetActive(true);
        }

        // Atualiza os dados
        AtualizarPoderesPlayer();
    }

    private void BloquearPoderes()
    {
        foreach (GameObject btn in btnBloqueios)
        {
            if (btn != null)
            {
                btn.SetActive(true);
            }
        }
    }
}