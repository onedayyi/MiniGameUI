using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelUP : MonoBehaviour
{
    public HeroSO hero;
    public void Hero(HeroSO heroSO)      //接收heroSO，运算后返回
    {
        //heroSO.level += 1;
        hero = heroSO;
        //return heroSO;
    }

    
}
