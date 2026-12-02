using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using static UnityEngine.Rendering.DebugUI;

public class MEC_DEF_OBJ : MonoBehaviour, ITouchable, IDragHandler, IEndDragHandler
{
    [SerializeField] private MEC_DEF_SO mecDef_SO;
    [SerializeField] private MEC_DEF_SERIALIZED mecDef_Serial;

    public MEC_DEF_SERIALIZED MecDef_Serial
    {
        get { return mecDef_Serial; }
    }

    [SerializeField] private SpriteRenderer mainSprite;
    [SerializeField] private SpriteRenderer outlineSprite;
    [SerializeField] private SpriteRenderer mainShadowSprite;
    [SerializeField] public int lv;

    Vector3 worldPos;
    Camera cam;

    [SerializeField] private bool comprado;

    [SerializeField] bool podeArrastar;

    [SerializeField] Vector3 posAntiga;

    [Header("OUTLINE")]
    [SerializeField] private tipoOutline tpOutline;
    [SerializeField] private SpriteRenderer[] outlineMaterials;
    [SerializeField] private Material spriteDefault_MAT, outline_MAT;

    [Header("Offset")]
    private float offsetZ = 1f;


    [Header("CANVAS")]
    [SerializeField] private MEC_DEF_CANVA mecDef_Canva;
    
    private RECEIVE_DMG receiveDMG;
    private DMG_CONTINUO dmgContinuo;
    private MEC_DEF_TORRETA torreta;
    [SerializeField] private SpriteRenderer areaDeEfeitoSprite;

    [SerializeField] private float placeRadius;
    private bool posicionado = false;

    [Header("COLISAO")]
    [SerializeField] private Collider col;
    [SerializeField] private NavMeshObstacle obstacle;

    private void Awake()
    {
        cam = Camera.main;
        mecDef_Canva = GetComponentInChildren<MEC_DEF_CANVA>();        
    }

    private void Start(){
        AtivarColisoes(true);
        AtivarNavMeshObstacle(false);
        AtivarAreaDeEfeito(true);
        AtivaCanva(false);
        AtivarOutline(true);
        posicionado = false;
        comprado = false;
    }

#if UNITY_EDITOR
    private void OnDrawGizmos(){
        Gizmos.color = Color.yellowGreen;
        if(mecDef_Serial != null ) Gizmos.DrawWireSphere(transform.position, placeRadius);
    }
#endif

    private void AtivarColisoes(bool value)
    {
        if(col!=null) col.enabled = value;
        //if (obstacle != null) obstacle.enabled = value;
    }

    private void AtivarNavMeshObstacle(bool value)
    {
        if (obstacle != null) obstacle.enabled = value;
    }

    private void AtivarAreaDeEfeito(bool value)
    {
        if(areaDeEfeitoSprite!=null) areaDeEfeitoSprite.gameObject.SetActive(value);
    }

    public void ReceberConfiguracoes(MEC_DEF_SO _mecDefSO, int _lv)
    {
        mecDef_SO = _mecDefSO;
        mecDef_Serial = _mecDefSO.mecDefs[_lv];
        mainSprite.sprite = mecDef_Serial.sprite;
        if(outlineSprite != null) outlineSprite.sprite = mecDef_Serial.sprite;
        mainShadowSprite.sprite = mecDef_Serial.sprite;
        //lv = _lv;
    }

    public void Inicializar(){

        AtivarColisoes(true);
        AtivarNavMeshObstacle(true);
        AtivarAreaDeEfeito(false);     

        placeRadius = mecDef_Serial.placeRadius;       

        float _hp = mecDef_Serial.hp;
        float _dmg = mecDef_Serial.dmg;
        float _dmgRadius = mecDef_Serial.dmgRadius;
        float _dmgRate = mecDef_Serial.dmgRate;
        float _shootRate = mecDef_Serial.shootRate;
        float _shootRadius = mecDef_Serial.shootRadius;
        float _rotSpeed = mecDef_Serial.rotationSpeed;
        LayerMask enemyLayer = mecDef_Serial.enemyLayer;
        TipoDefesa tpDef = mecDef_Serial.tpDefesa;

        if (tpDef == TipoDefesa.trapDeDano || tpDef == TipoDefesa.trapDeVelocidade || tpDef == TipoDefesa.disparoLinear || tpDef == TipoDefesa.obstaculo)
        {
            receiveDMG = gameObject.AddComponent<RECEIVE_DMG>();
            receiveDMG.Inicializar(_hp, receiveDMG.lifeImg);
        }

        if(tpDef == TipoDefesa.trapDeDano){
            dmgContinuo = gameObject.AddComponent<DMG_CONTINUO>();
            dmgContinuo.Inicializar(_dmgRadius,_dmg,_dmgRate);
        }

       if(tpDef == TipoDefesa.disparoLinear)
       {
            //torreta = gameObject.AddComponent<MEC_DEF_TORRETA>();
            torreta = gameObject.GetComponent<MEC_DEF_TORRETA>();
            torreta.Inicializar(_dmg, _shootRadius, _shootRate, _rotSpeed, enemyLayer);
       }
    }
    public void AtivarOutline(bool value)
    {
        if(tpOutline == tipoOutline.tipo1)
        {
            if(outlineSprite!=null)
                outlineSprite.gameObject.SetActive(value);
        }
        else
        {
            Material _m;

            if (value)
                _m = outline_MAT; 
            else 
                _m = spriteDefault_MAT;

            foreach(SpriteRenderer _spriteRenderer in outlineMaterials)
            {
                if(_spriteRenderer != null)
                    _spriteRenderer.material = _m; 
            }
        }
    }

    public void TrocarTransparencia(float _alpha)
    {
        Color _col;

        _col = mainSprite.color;
        _col.a = _alpha;
        mainSprite.color = _col;
    }

    /// <summary>
    /// Altera a cor do Mecanismo se não pode posicionar. Passar 'true' se pode posicionar, 'false' se não pode.
    /// </summary>
    /// <param name="_pode"></param>
    public void PodePosicionar(bool _pode)
    {
        if(!_pode)
        {
           TrocarCorSprite(Color.red);
            TrocarCorOutline(Color.red);
        }
        else
        {
            TrocarCorSprite(Color.forestGreen);
            TrocarCorOutline(Color.white);
        }
    }

    bool VerificaSePodePosicionar()
    {
        Collider[] cols = Physics.OverlapSphere(worldPos, mecDef_Serial.placeRadius, mecDef_Serial.obstacleLayer);

        for (int i = 0; i < cols.Length; i++)
        {
            if (cols[i].gameObject != gameObject)
            {
                return false;
            }
        }

        return true;
    }

    public void TrocarCorSprite(Color _color)
    {
        mainSprite.color =_color;
        if (areaDeEfeitoSprite != null)
        {
            _color.a = 0.33f;
            areaDeEfeitoSprite.color = _color;
        }

        
    }

    public void TrocarCorOutline(Color _color)
    {
        if(tpOutline == tipoOutline.tipo1)
        {
            outlineSprite.color = _color;
        }
        else
        {
            foreach (SpriteRenderer _spriteRenderer in outlineMaterials)
            {
                _spriteRenderer.material.color = _color;
            }
        }

    }

    public void TrocarLayerIDSprite(int _layer)
    {
        mainSprite.sortingOrder = _layer;
    }

    public void Cancelar()
    {
        MEC_DEF_MANAGER.Instance.AtivarPainelDosMecanismos(true);
        Destroy(gameObject);
    }

    public void Posicionar()
    {
        posAntiga = transform.position;
        
        AtivarNavMeshObstacle(true);

        TrocarCorSprite(Color.white);
        TrocarCorOutline(Color.white);

        AtivarOutline(false);

        TrocarLayerIDSprite(0);

        MEC_DEF_MANAGER.Instance.AtivarPainelDosMecanismos(true);

        AtivarOutline(false);

        posicionado = true;

        podeArrastar = false;
    }

    public void Comprar()
    {
        comprado = true;

        int _cost = mecDef_Serial.cost;
        GAME_MANAGER.Instance.RemoveCoins(_cost);
        MEC_DEF_MANAGER.Instance.AtivaBotoesDasDefesas();

        Inicializar();
    }

    public void Vender(int _preco)
    {
        GAME_MANAGER.Instance.AddCoins(_preco);
        MEC_DEF_MANAGER.Instance.AtivaBotoesDasDefesas();
        Destroy(gameObject);
    }

    public void Upgrade(int _cost)
    {
        GAME_MANAGER.Instance.RemoveCoins(_cost);
        lv++;
        ReceberConfiguracoes(mecDef_SO, lv);
        Inicializar();
    }

    public void AtivaCanva(bool value)
    {
        mecDef_Canva.AtivaCanva(value);
    }

    public void OnTouched(Vector3 worldPoint)
    {
        if (!posicionado) return;
        AtivarOutline(true);
        CANVAS_MANAGER.Instance.SelectedPainel_STATE(this);
    }

    public void AtivarMovimentacao(bool value)
    {
        posAntiga = transform.position;
        AtivarNavMeshObstacle(!value);
        posicionado = !value;
        podeArrastar = value;
        AtivarOutline(value);
        TrocarLayerIDSprite(10);
    }

    Vector3 GetWorldPoint(Vector3 _pos)
    {
        Ray _r = cam.ScreenPointToRay(_pos);

        Vector3 PO = Vector3.zero;
        Vector3 PN = -cam.transform.forward;
        float t = Vector3.Dot(PO - _r.origin, PN) / Vector3.Dot(_r.direction, PN);
        Vector3 P = _r.origin + _r.direction * t;

        Debug.DrawLine(cam.transform.position, P);

        return P + new Vector3(0, 0, offsetZ);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!podeArrastar) return;

        MOVIMENTAR_CAMERA.canMoveCamera = false;

        worldPos = GetWorldPoint(eventData.position);
        worldPos.y = 0;

        transform.position = worldPos;

        if (VerificaSePodePosicionar())
        {
            PodePosicionar(true);
        }
        else
        {
            PodePosicionar(false);
        }

        ;// TrocarTransparencia(0.9f);
        
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!podeArrastar) return;

        MOVIMENTAR_CAMERA.canMoveCamera = true;

        if (VerificaSePodePosicionar())
        {            
            CANVAS_MANAGER.Instance.AtivaPainelPosicionar();            
        }
        else
        {
            CancelarMovimento();
        }
    }

    public void FinalizarMovimentacao()
    {
        if (comprado)
        {
            GAME_MANAGER.Instance.RemoveCoins(25);
        }
        else
        {
            Comprar();
        }

        Posicionar();
        
    }

    public void CancelarMovimento()
    {
        transform.position = posAntiga;
        Posicionar();
    }

    public void DeSelect()
    {
        if (podeArrastar) 
        {
            CANVAS_MANAGER.Instance.SelectedPainel_STATE(this);
        }
        else
        {
            AtivarOutline(false);
            AtivaCanva(false);
        }
        
    }
}


public enum tipoOutline { tipo1, tipo2 };