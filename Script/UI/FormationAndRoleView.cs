using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FormationAndRoleView : MonoBehaviour
{
    [Header("角色视图与id")]
    public RoleView roleView;               //角色视图
    public int id;                          //当前角色ID

    private void Awake()
    {
        roleView = GetComponent<RoleView>();
    }
    private void OnEnable()
    {
        FormationEventSO.OnFormation += SetRoleView;
        LevelEventSO.OnLevelUpDate += LevelUpDate;
    }
    private void OnDisable()
    {
        FormationEventSO.OnFormation -= SetRoleView;
        LevelEventSO.OnLevelUpDate -= LevelUpDate;
    }

    public void SetRoleView(FormationSO formationSO)
    {
        roleView.heroSO = formationSO.heroFormation[id];
    }
    public void LevelUpDate()           //关于等级与属性的UI更新
    {
        roleView.SetHeroUI();
        Debug.Log("升级");
    }
    
}
