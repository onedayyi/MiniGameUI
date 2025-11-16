using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class FormationEventSO : ScriptableObject
{
    public static Action<FormationSO> OnFormation;          //设置编队与角色UI 传递给需要展示角色信息的地方

    public static void SetFormation(FormationSO formationSO)
    {
        OnFormation?.Invoke(formationSO);
    }
}
