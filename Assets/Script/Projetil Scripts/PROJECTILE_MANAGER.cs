
using System.Collections.Generic;
using UnityEngine;

public class PROJECTILE_MANAGER : MonoBehaviour
{
    public static PROJECTILE_MANAGER Instance { get; private set; }

    private class ProjectilePool
    {
        public Queue<PROJETIL_TORRETA> disponiveis = new();
        public int criados;
    }

    private Dictionary<PROJECTILE_DATA, ProjectilePool> pools = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        InicializarPools();
    }

    private void InicializarPools()
    {
        PROJECTILE_DATA[] _dados =
            Resources.LoadAll<PROJECTILE_DATA>("Projectiles");

        foreach (PROJECTILE_DATA _data in _dados)
        {
            if (_data.prefab == null) continue;

            ProjectilePool _pool = new ProjectilePool();

            pools.Add(_data, _pool);

            for (int i = 0; i < _data.tamanhoInicial; i++)
            {
                PROJETIL_TORRETA _projetil =
                    CriarProjetil(_data, _pool);

                if (_projetil != null)
                    _pool.disponiveis.Enqueue(_projetil);
            }
        }
    }

    private PROJETIL_TORRETA CriarProjetil(
        PROJECTILE_DATA _data,
        ProjectilePool _pool)
    {
        GameObject _obj = Instantiate(_data.prefab, transform);

        PROJETIL_TORRETA _projetil = _obj.GetComponent<PROJETIL_TORRETA>();

        if (_projetil == null)
        {
            Debug.LogError("Prefab sem PROJETIL_TORRETA: " + _data.name);
            Destroy(_obj);
            return null;
        }

        _projetil.DefinirDados(_data);

        _obj.SetActive(false);

        _pool.criados++;

        return _projetil;
    }

    public PROJETIL_TORRETA ObterProjetil(
        PROJECTILE_DATA _data,
        Vector3 _posicao,
        Quaternion _rotacao,
        Transform _alvo,
        float _dano)
    {
        if (_data == null || _data.prefab == null) return null;

        if (!pools.TryGetValue(_data, out ProjectilePool _pool))
        {
            _pool = new ProjectilePool();
            pools.Add(_data, _pool);
        }

        PROJETIL_TORRETA _projetil = null;

        if (_pool.disponiveis.Count > 0)
        {
            _projetil = _pool.disponiveis.Dequeue();
        }
        else if (_pool.criados < _data.tamanhoMaximo)
        {
            _projetil = CriarProjetil(_data, _pool);
        }

        if (_projetil == null) return null;

        _projetil.transform.SetPositionAndRotation(_posicao, _rotacao);

        _projetil.Inicializar(_alvo, _dano);

        _projetil.gameObject.SetActive(true);

        return _projetil;
    }

    public void DevolverProjetil(PROJETIL_TORRETA _projetil)
    {
        PROJECTILE_DATA _data = _projetil.Dados;

        if (_data == null || !pools.TryGetValue(_data, out ProjectilePool _pool))
        {
            Destroy(_projetil.gameObject);
            return;
        }

        _projetil.gameObject.SetActive(false);

        _pool.disponiveis.Enqueue(_projetil);
    }
}
