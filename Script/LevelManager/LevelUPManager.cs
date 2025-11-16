using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelUPManager : MonoBehaviour
{
    [Header("升级与属性管理")]
    private HeroSO hero;
    //private int consumeAllGold = 30;        //消耗的金币

    private void OnEnable()
    {
        LevelEventSO.OnLevelUP += LevelUP;
    }
    private void OnDisable()
    {
        LevelEventSO.OnLevelUP -= LevelUP;
    }

    public void LevelUP(HeroSO hero)           //等级增加
    {
        hero.level++;
        //hero.attack++;
        //hero.health++;
        //hero.coombatPower += 10;
        //hero.gold += 3;
        //consumeAllGold += 3;

        LevelEventSO.LevelUpDate(); 
    }

    //public void AttackUP()          //攻击力增加
    //{
    //}
    //public void HealthUP()          //血量增加
    //{
    //}
    //public void CoombatPowerUP()    //战力增加
    //{
    //}
    //public void GoldUP()            //升级所需金币增加
    //{
    //}


}
