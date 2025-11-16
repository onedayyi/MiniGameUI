using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.UI;
using static HeroSO;
using TMPro;

public class RoleView : MonoBehaviour       //角色视图
{
    [Header("属性部分")]
    public HeroSO heroSO;                                   //当前位置的英雄
    public LevelEventSO levelEventSO;                       //事件文件
    public TMP_Text name_In_UI;                             //UI上的 名字
    public TMP_Text attack_In_UI;                           //UI上的 攻击力
    public TMP_Text level_In_UI;                            //UI上的 等级
    public TMP_Text levelUP_GoldCoin_In_UI;                 //UI上的 升级所需金币
    public Image attribute_In_UI;                           //UI上的 属性
    public Image backGround_In_UI;                          //UI上的 背景
    public Image frame_In_UI;                               //UI上的 框
    [Header("图片部分")]
    public Sprite greenFrame;            //绿框
    public Sprite blueFrame;             //蓝框
    public Sprite purpleFrame;           //紫框
    public Sprite goldFrame;             //金框
    public Sprite greenBackGround;       //绿框
    public Sprite blueBackGround;        //蓝背景
    public Sprite purpleBackGround;      //紫背景
    public Sprite goldBackGround;        //金背景
    public Sprite collision_AttributeIcon;       //碰撞_属性图标
    public Sprite doublehit_AttributeIcon;       //连击_属性图标
    public Sprite thunder_AttributeIcon;         //雷电_属性图标

    void Awake()
    {
        Transform name = transform.Find("Name");                //固定名称
        Transform level = transform.Find("Level_Text");
        Transform attack = transform.Find("Attack_Text");
        Transform gold = transform.Find("LevelUP_Gold_Text");
        Transform attribute = transform.Find("Attribute_Image");
        Transform backGround = transform.Find("BackGround_Image");
        Transform frame = transform.Find("Frame_Image");

        name_In_UI = name.GetComponent<TMP_Text>();
        level_In_UI = level.GetComponent<TMP_Text>();
        attack_In_UI = attack.GetComponent<TMP_Text>();
        levelUP_GoldCoin_In_UI = gold.GetComponent<TMP_Text>();
        attribute_In_UI = attribute.GetComponent<Image>();
        backGround_In_UI = backGround.GetComponent<Image>();
        frame_In_UI = frame.GetComponent<Image>();

    }
    private void Start()
    {
        if(heroSO != null)
        {
            SetHeroUI();
        }
        
    }
    public void IsLevelUP()
    {
        LevelEventSO.LevelUP(heroSO);
    }
    public void SetHeroUI()
    {
        if(level_In_UI != null)
            level_In_UI.text = $"{"Level " + heroSO.level}";
        if (attack_In_UI != null)
            attack_In_UI.text = $"{heroSO.attack}";
        if(levelUP_GoldCoin_In_UI != null)
            levelUP_GoldCoin_In_UI.text = $"{heroSO.gold}";
        if (name_In_UI != null)
            name_In_UI.text = heroSO.names;

        if((attribute_In_UI != null))
        {
            switch (heroSO.elementAttribute)                //根据属性改变属性标志
            {
                case ElementAttribute.collision:
                    attribute_In_UI.sprite = collision_AttributeIcon;
                    break;
                case ElementAttribute.doublehit:
                    attribute_In_UI.sprite = doublehit_AttributeIcon;
                    break;
                case ElementAttribute.thunder:
                    attribute_In_UI.sprite = thunder_AttributeIcon;
                    break;
            }
        }
        if(backGround_In_UI != null)
        {
            switch (heroSO.rarity)          //根据稀有度改变背景条幅 和 框的颜色
            {
                case Rarity.C:
                    backGround_In_UI.sprite = greenBackGround;
                    break;
                case Rarity.B:
                    backGround_In_UI.sprite = blueBackGround;
                    break;
                case Rarity.A:
                    backGround_In_UI.sprite = purpleBackGround;
                    break;
                case Rarity.S:
                    backGround_In_UI.sprite = goldBackGround;
                    break;
            }
        }
        if(frame_In_UI != null)
        {
            switch (heroSO.rarity)          //根据稀有度改变背景条幅 和 框的颜色
            {
                case Rarity.C:
                    frame_In_UI.sprite = greenFrame;
                    break;
                case Rarity.B:
                    frame_In_UI.sprite = blueFrame;
                    break;
                case Rarity.A:
                    frame_In_UI.sprite = purpleFrame;
                    break;
                case Rarity.S:
                    frame_In_UI.sprite = goldFrame;
                    break;
            }
        }
    }
}