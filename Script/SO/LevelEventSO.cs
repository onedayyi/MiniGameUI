using System;
using UnityEngine;

[CreateAssetMenu]
public class LevelEventSO : ScriptableObject
{
    public static event Action<HeroSO> OnLevelUP;         //传递升级事件
    public static event Action OnLevelUpDate;             //等级更新
    //public static event Action<HeroSO> OnHeroSO_1;        //传递编队1号的英雄SO

    public static LevelEventSO Instance;

    public static void LevelUP(HeroSO heroSO)                        //升级事件
    {
        OnLevelUP?.Invoke(heroSO);
    }

    public static void LevelUpDate()
    {
        OnLevelUpDate?.Invoke();
    }
    
}
