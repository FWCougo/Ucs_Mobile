
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PROJETIL_TORRETA : MonoBehaviour
{
    public PROJECTILE_DATA Dados { get; private set; }

    private Rigidbody rb;
    private Transform alvo;
    private float dano;
    private float tempoDestruicao;

    private Vector3 direcao;
    private bool ativo;

    private readonly Collider[] buffer = new Collider[32];

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.isKinematic = true;
        rb.useGravity = false;
    }

    public void DefinirDados(PROJECTILE_DATA _dados)
    {
        Dados = _dados;
    }

    public void Inicializar(Transform _alvo, float _dano)
    {
        alvo = _alvo;
        dano = _dano;

        direcao = transform.forward;

        tempoDestruicao = Time.time + Dados.tempoVida;

        ativo = true;
    }

    private void FixedUpdate()
    {
        if (!ativo) return;

        if (Time.time >= tempoDestruicao)
        {
            Finalizar();
            return;
        }

        if (Dados.tipoMovimento == TipoMovimentoProjetil.Homing)
        {
            AtualizarMira();
        }

        Mover();
    }

    private void AtualizarMira()
    {
        if (alvo == null || !alvo.gameObject.activeInHierarchy)
            return;

        Vector3 _direcaoAlvo =
            (alvo.position - transform.position).normalized;

        direcao = Vector3.RotateTowards(
            direcao,
            _direcaoAlvo,
            Dados.velocidadeRotacao * Mathf.Deg2Rad * Time.fixedDeltaTime,
            0f
        );
    }

    private void Mover()
    {
        if (direcao.sqrMagnitude < 0.0001f) return;

        Quaternion _rotacao = Quaternion.LookRotation(direcao);

        rb.MoveRotation(_rotacao);

        rb.MovePosition(
            rb.position + direcao * Dados.velocidade * Time.fixedDeltaTime
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!ativo) return;

        INIMIGO _inimigo = other.GetComponentInParent<INIMIGO>();

        if (_inimigo == null || _inimigo.HP <= 0) return;

        if (Dados.explosivo)
            Explodir();
        else
            AplicarDano(_inimigo);

        if (Dados.explosivo)
            CriarEfeito(Dados.efeitoExplosao);
        else
            CriarEfeito(Dados.efeitoImpacto);

        Finalizar();
    }

    private void AplicarDano(INIMIGO _inimigo)
    {
        if (_inimigo.TryGetComponent(out IDamageable _damageable))
        {
            _damageable.ReceberDano(dano);
        }
    }

    private void Explodir()
    {
        int _quantidade = Physics.OverlapSphereNonAlloc(
            transform.position,
            Dados.raioExplosao,
            buffer,
            Dados.camadaInimigos
        );

        for (int i = 0; i < _quantidade; i++)
        {
            INIMIGO _inimigo = buffer[i].GetComponentInParent<INIMIGO>();

            if (_inimigo == null || _inimigo.HP <= 0) continue;

            // Evita atingir o mesmo inimigo mais de uma vez
            bool _jaAtingido = false;

            for (int j = 0; j < i; j++)
            {
                if (buffer[j].GetComponentInParent<INIMIGO>() == _inimigo)
                {
                    _jaAtingido = true;
                    break;
                }
            }

            if (_jaAtingido) continue;

            AplicarDano(_inimigo);
        }
    }

    private void CriarEfeito(GameObject _efeito)
    {
        if (_efeito == null) return;

        // Posteriormente, substitua por um pool de efeitos.
        GameObject _obj = Instantiate(
            _efeito,
            transform.position,
            Quaternion.identity
        );

        Destroy(_obj, 3f);
    }

    private void Finalizar()
    {
        if (!ativo) return;

        ativo = false;
        alvo = null;

        PROJECTILE_MANAGER.Instance.DevolverProjetil(this);
    }

    private void OnDisable()
    {
        ativo = false;
        alvo = null;
    }
}
