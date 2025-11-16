using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class HeroSO : ScriptableObject
{
    [Header("基础属性")]
    public string names;        //名称
    public int id;              //id
    public int maxLevel;        //最大等级限制
    public int level;           //当前等级
    public int coombatPower;    //战力
    public int attack;          //攻击力
    public int health;          //生命
    public int gold;            //升级所需金币
    public ElementAttribute elementAttribute;    //属性
    public Rarity rarity;
    [Header("额外属性")]
    public int additionalAttack;    //额外攻击
    public int additionalHealth;    //额外生命

    public enum ElementAttribute    //元素属性
    {
        collision,                  //碰撞
        doublehit,                  //连击
        thunder                     //雷电
    }
    public enum Rarity              //稀有度
    {
        C,
        B,
        A,
        AA,
        S,
        SS
    }

}
