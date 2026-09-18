using UnityEngine;

public class SpawnerCorvos : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject prefabCorvo;

    [Header("Tempo entre corvos")]
    [SerializeField] private float tempoMinimo = 8f;
    [SerializeField] private float tempoMaximo = 20f;

    [Header("Altura")]
    [SerializeField] private float alturaMinima = 2f;
    [SerializeField] private float alturaMaxima = 5f;

    [Header("Distância fora da tela")]
    [SerializeField] private float distanciaForaDaTela = 2f;

    private Camera cam;

    private void Start()
    {
        cam = Camera.main;

        AgendarProximoCorvo();
    }

    private void AgendarProximoCorvo()
    {
        float tempo = Random.Range(tempoMinimo, tempoMaximo);

        Invoke(nameof(CriarCorvo), tempo);
    }

    private void CriarCorvo()
    {
        if (prefabCorvo == null)
        {
            Debug.LogError("Prefab do corvo não foi colocado!");
            return;
        }

        // 50% de chance para cada direção
        int direcao = Random.value < 0.5f ? 1 : -1;

        // Limites horizontais da câmera
        float esquerda = cam.ViewportToWorldPoint(
            new Vector3(0, 0, Mathf.Abs(cam.transform.position.z))
        ).x;

        float direita = cam.ViewportToWorldPoint(
            new Vector3(1, 0, Mathf.Abs(cam.transform.position.z))
        ).x;

        // Sorteia a altura
        float altura = Random.Range(
            cam.transform.position.y + alturaMinima,
            cam.transform.position.y + alturaMaxima
        );

        float posicaoX;

        if (direcao == 1)
        {
            // Nasce fora da esquerda
            posicaoX = esquerda - distanciaForaDaTela;
        }
        else
        {
            // Nasce fora da direita
            posicaoX = direita + distanciaForaDaTela;
        }

        Vector3 posicao = new Vector3(
            posicaoX,
            altura,
            0f
        );

        GameObject corvo = Instantiate(
            prefabCorvo,
            posicao,
            Quaternion.identity
        );

        CorvoVoador corvoScript = corvo.GetComponent<CorvoVoador>();

        if (corvoScript != null)
        {
            corvoScript.ConfigurarDirecao(direcao);
        }

        Debug.Log(
            "Corvo criado | Direção: " +
            (direcao == 1 ? "Direita" : "Esquerda") +
            " | Posição: " + posicao
        );

        // Agenda o próximo
        AgendarProximoCorvo();
    }
}