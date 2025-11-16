using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FormationManager : MonoBehaviour
{
    [Header("±‡∂”π‹¿Ì")]
    public FormationSO formation;
    public static FormationManager instance;

    private void Awake()
    {
        SetTheFormation();
    }

    public void SetTheFormation()
    {
        FormationEventSO.SetFormation(formation);
    }
}
