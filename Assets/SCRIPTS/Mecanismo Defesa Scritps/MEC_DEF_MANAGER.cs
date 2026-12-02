using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MEC_DEF_MANAGER : MonoBehaviour
{
    public static MEC_DEF_MANAGER Instance;
    [SerializeField] private Transform MecDef_Conteiner;
    [SerializeField] private CanvasGroup mecDefs_canvasGroup;
    [SerializeField] private MEC_DEF_UI[] mecDefUI;

   // [SerializeField] private List<MEC_DEF_OBJ> mecDefs_Posicionados = new List<MEC_DEF_OBJ>();



    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        FadeMecDef_CG(1);
    }

    public void AtivaBotoesDasDefesas()
    {
        foreach(MEC_DEF_UI _mecDefUI in mecDefUI)
        {
            if (_mecDefUI.cost > GAME_MANAGER.Instance.Coins) { 
                _mecDefUI.Desativar();
            }
            else
            {
                _mecDefUI.Ativar();
            }
        }
    }

    public void AtivarPainelDosMecanismos(bool _value)
    {
        PodeUsarMecDef_Painel(_value);

        if (_value)
        {
            FadeMecDef_CG(1);
        }
        else
        {            
            FadeMecDef_CG(0.5f);
        }
    }

    public void PodeUsarMecDef_Painel(bool _value)
    {
        mecDefs_canvasGroup.blocksRaycasts = _value;
    }

    public void FadeMecDef_CG(float _fadeValue)
    {
        mecDefs_canvasGroup.alpha = _fadeValue;
    }

    public Transform MecDef_Pai()
    {
        return MecDef_Conteiner;
    }

}
