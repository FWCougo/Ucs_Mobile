
using UnityEngine;

public enum TipoMovimentoProjetil
{
    Linear,
    Homing
}

[CreateAssetMenu(
    fileName = "ProjectileData",
    menuName = "Game/Projectile Data"
)]
public class PROJECTILE_DATA : ScriptableObject
{
    [Header("Prefab")]
    public GameObject prefab;

    [Header("Movimento")]
    public TipoMovimentoProjetil tipoMovimento;
    public float velocidade = 12f;
    public float velocidadeRotacao = 360f;
    public float tempoVida = 5f;

    [Header("Explosao")]
    public bool explosivo;
    public float raioExplosao = 2f;
    public LayerMask camadaInimigos;

    [Header("Pool")]
    public int tamanhoInicial = 10;
    public int tamanhoMaximo = 30;

    [Header("Efeitos")]
    public GameObject efeitoImpacto;
    public GameObject efeitoExplosao;
}
