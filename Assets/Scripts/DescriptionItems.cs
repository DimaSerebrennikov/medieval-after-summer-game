using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DescriptionItems : MonoBehaviour
{
    [SerializeField] GameObject desHero;
    [SerializeField] GameObject hpHero;
    [SerializeField] GameObject hpHeroPanel;
    [SerializeField] GameObject agHero;
    [SerializeField] GameObject agHeroPanel;
    [SerializeField] GameObject dmgHero;
    [SerializeField] GameObject dmgHeroPanel;
    [SerializeField] GameObject textDesHero;
    [SerializeField] GameObject transparentHpHero;
    [SerializeField] GameObject transparentAgHero;
    [SerializeField] GameObject transparentDmgHero;
    [SerializeField] GameObject desEnemy;
    [SerializeField] GameObject hpEnemy;
    [SerializeField] GameObject hpEnemyPanel;
    [SerializeField] GameObject agEnemy;
    [SerializeField] GameObject agEnemyPanel;
    [SerializeField] GameObject dmgEnemy;
    [SerializeField] GameObject dmgEnemyPanel;
    [SerializeField] GameObject textDesEnemy;
    [SerializeField] GameObject transparentHpEnemy;
    [SerializeField] GameObject transparentAgEnemy;
    [SerializeField] GameObject transparentDmgEnemy;
    static System.Random myRandom;
    public LocalizationScript localizationScript;
    static public string hpShieldHp;
    static public string agShieldHp;
    static public string dmgShieldHp;
    static public string hpShieldAg;
    static public string agShieldAg;
    static public string dmgShieldAg;
    static public string hpShieldDmg;
    static public string agShieldDmg;
    static public string dmgShieldDmg;

    static public string hpHorseHp;
    static public string agHorseHp;
    static public string dmgHorseHp;
    static public string hpHorseAg;
    static public string agHorseAg;
    static public string dmgHorseAg;
    static public string hpHorseDmg;
    static public string agHorseDmg;
    static public string dmgHorseDmg;

    static public string hpSpearHp;
    static public string agSpearHp;
    static public string dmgSpearHp;
    static public string hpSpearAg;
    static public string agSpearAg;
    static public string dmgSpearAg;
    static public string hpSpearDmg;
    static public string agSpearDmg;
    static public string dmgSpearDmg;
    static public string undescriptionString;
    float savedTime;
    public static int tempRandomForUndescription;

    void Start()
    {
        //localizationScript = FindObjectOfType<LocalizationScript>();
        savedTime = 0f;
        undescriptionString = "?!?";
        myRandom = new System.Random();
        tempRandomForUndescription = myRandom.Next(0, 3);
        //------------------------------------------------------------------------------------------------------------------------------------------------------ЯЗЫК ОС
        if (PlayerPrefs.HasKey("Language"))
        {
            if (PlayerPrefs.GetInt("Language") == 0) {
                localizationScript.TranslateRussian(false);
            }
            else if (PlayerPrefs.GetInt("Language") == 2)
            {
                localizationScript.TranslateUkrainian(false);
            }
            else if (PlayerPrefs.GetInt("Language") == 3)
            {
                localizationScript.TranslateGerman(false);
            }
            else if (PlayerPrefs.GetInt("Language") == 4)
            {
                localizationScript.TranslateFrench(false);
            }
            else if (PlayerPrefs.GetInt("Language") == 5)
            {
                localizationScript.TranslateSpanish(false);
            }
            else if (PlayerPrefs.GetInt("Language") == 6)
            {
                localizationScript.TranslateItalian(false);
            }
            else if (PlayerPrefs.GetInt("Language") == 7)
            {
                localizationScript.TranslateChineseSimpli(false);
            }
            else if(PlayerPrefs.GetInt("Language") == 8)
            {
                localizationScript.TranslateJapanese(false);
            }
            else if (PlayerPrefs.GetInt("Language") == 9)
            {
                localizationScript.TranslateKorean(false);
            }
            else
            {
                localizationScript.TranslateEnglish(false);
            }
        }
        else
        {
            if (Application.systemLanguage == SystemLanguage.Russian)
            {
                localizationScript.TranslateRussian(false);
            }
            else if (Application.systemLanguage == SystemLanguage.Chinese)
            {
                localizationScript.TranslateChineseSimpli(false);
            }
            else if (Application.systemLanguage == SystemLanguage.Japanese)
            {
                localizationScript.TranslateJapanese(false);
            }
            else if (Application.systemLanguage == SystemLanguage.Korean)
            {
                localizationScript.TranslateKorean(false);
            }
            else if (Application.systemLanguage == SystemLanguage.Ukrainian)
            {
                localizationScript.TranslateUkrainian(false);
            }
            else if (Application.systemLanguage == SystemLanguage.French)
            {
                localizationScript.TranslateFrench(false);
            }
            else if (Application.systemLanguage == SystemLanguage.Spanish)
            {
                localizationScript.TranslateSpanish(false);
            }
            else if (Application.systemLanguage == SystemLanguage.German)
            {
                localizationScript.TranslateGerman(false);
            }
            else if (Application.systemLanguage == SystemLanguage.Italian)
            {
                localizationScript.TranslateItalian(false);
            }
            else
            {
                localizationScript.TranslateEnglish(false);
            }
        }
        //------------------------------------------------------------------------------------------------------------------------------------------------------ЯЗЫК ОС
    }
    public void DesHeroButtonFunc()
    {
        hpHeroPanel.GetComponent<Transform>().SetSiblingIndex(0);
        hpHero.GetComponent<Transform>().SetSiblingIndex(1);
        agHeroPanel.GetComponent<Transform>().SetSiblingIndex(2);
        agHero.GetComponent<Transform>().SetSiblingIndex(3);
        dmgHeroPanel.GetComponent<Transform>().SetSiblingIndex(4);
        dmgHero.GetComponent<Transform>().SetSiblingIndex(5);
        desHero.SetActive(false);
        SetTransparentButtons(false);
        SaveOrLoadTimeScale(false);
    }
    public void HeroHpButton()
    {
        SaveOrLoadTimeScale(true);
        TypeSoundScript.PlayTypeSound();
        switch (FightScript.spriteNameHp)
        {
            case "hp shield hp":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(hpShieldHp);
                break;
            case "ag shield hp":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(agShieldHp);
                break;
            case "dmg shield hp":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(dmgShieldHp);
                break;
            case "hp shield ag":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(hpShieldAg);
                break;
            case "ag shield ag":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(agShieldAg);
                break;
            case "dmg shield ag":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(dmgShieldAg);
                break;
            case "hp shield dmg":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(hpShieldDmg);
                break;
            case "ag shield dmg":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(agShieldDmg);
                break;
            case "dmg shield dmg":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(dmgShieldDmg);
                break;
        }
        SetTransparentButtons(true);
        desHero.SetActive(true);
        hpHeroPanel.GetComponent<Transform>().SetSiblingIndex(6);
        hpHero.GetComponent<Transform>().SetSiblingIndex(6);
    }
    public void HeroAgButton()
    {
        SaveOrLoadTimeScale(true);
        TypeSoundScript.PlayTypeSound();
        switch (FightScript.spriteNameAgility)
        {
            case "hp horse hp":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(hpHorseHp);
                break;
            case "ag horse hp":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(agHorseHp);
                break;
            case "dmg horse hp":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(dmgHorseHp);
                break;
            case "hp horse ag":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(hpHorseAg);
                break;
            case "ag horse ag":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(agHorseAg);
                break;
            case "dmg horse ag":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(dmgHorseAg);
                break;
            case "hp horse dmg":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(hpHorseDmg);
                break;
            case "ag horse dmg":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(agHorseDmg);
                break;
            case "dmg horse dmg":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(dmgHorseDmg);
                break;
        }
        SetTransparentButtons(true);
        desHero.SetActive(true);
        agHeroPanel.GetComponent<Transform>().SetSiblingIndex(6);
        agHero.GetComponent<Transform>().SetSiblingIndex(6);
    }
    public void HeroDmgButton()
    {
        SaveOrLoadTimeScale(true);
        TypeSoundScript.PlayTypeSound();
        switch (FightScript.spriteNameDamage)
        {
            case "hp spear hp":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(hpSpearHp);
                break;
            case "ag spear hp":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(agSpearHp);
                break;
            case "dmg spear hp":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(dmgSpearHp);
                break;
            case "hp spear ag":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(hpSpearAg);
                break;
            case "ag spear ag":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(agSpearAg);
                break;
            case "dmg spear ag":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(dmgSpearAg);
                break;
            case "hp spear dmg":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(hpSpearDmg);
                break;
            case "ag spear dmg":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(agSpearDmg);
                break;
            case "dmg spear dmg":
                textDesHero.GetComponent<TextMeshProUGUI>().SetText(dmgSpearDmg);
                break;
        }
        SetTransparentButtons(true);
        desHero.SetActive(true);
        dmgHeroPanel.GetComponent<Transform>().SetSiblingIndex(6);
        dmgHero.GetComponent<Transform>().SetSiblingIndex(6);
    }
    public void TransparentButtonHpHero()
    {
        if (hpHero.GetComponent<Transform>().GetSiblingIndex() == 6)
        {
            hpHeroPanel.GetComponent<Transform>().SetSiblingIndex(0);
            hpHero.GetComponent<Transform>().SetSiblingIndex(1);
            agHeroPanel.GetComponent<Transform>().SetSiblingIndex(2);
            agHero.GetComponent<Transform>().SetSiblingIndex(3);
            dmgHeroPanel.GetComponent<Transform>().SetSiblingIndex(4);
            dmgHero.GetComponent<Transform>().SetSiblingIndex(5);
            desHero.SetActive(false);
            SetTransparentButtons(false);
            SaveOrLoadTimeScale(false);


        }
        else
        {
            DesHeroButtonFunc();
            HeroHpButton();
        }
    }
    public void TransparentButtonAgHero()
    {
        if (agHero.GetComponent<Transform>().GetSiblingIndex() == 6)
        {
            
            hpHeroPanel.GetComponent<Transform>().SetSiblingIndex(0);
            hpHero.GetComponent<Transform>().SetSiblingIndex(1);
            agHeroPanel.GetComponent<Transform>().SetSiblingIndex(2);
            agHero.GetComponent<Transform>().SetSiblingIndex(3);
            dmgHeroPanel.GetComponent<Transform>().SetSiblingIndex(4);
            dmgHero.GetComponent<Transform>().SetSiblingIndex(5);
            desHero.SetActive(false);
            SetTransparentButtons(false);
            SaveOrLoadTimeScale(false);

        }
        else
        {
            DesHeroButtonFunc();
            HeroAgButton();
        }
    }
    public void TransparentButtonDmgHero()
    {
        if (dmgHero.GetComponent<Transform>().GetSiblingIndex() == 6)
        {
           
            hpHeroPanel.GetComponent<Transform>().SetSiblingIndex(0);
            hpHero.GetComponent<Transform>().SetSiblingIndex(1);
            agHeroPanel.GetComponent<Transform>().SetSiblingIndex(2);
            agHero.GetComponent<Transform>().SetSiblingIndex(3);
            dmgHeroPanel.GetComponent<Transform>().SetSiblingIndex(4);
            dmgHero.GetComponent<Transform>().SetSiblingIndex(5);
            desHero.SetActive(false);
            SetTransparentButtons(false);
            SaveOrLoadTimeScale(false);

        }
        else
        {
            DesHeroButtonFunc();
            HeroDmgButton();
        }
    }
    void SetTransparentButtons(bool status)
    {
        if (status == false)
        {
            transparentHpHero.SetActive(false);
            transparentAgHero.SetActive(false);
            transparentDmgHero.SetActive(false);
        }
        else
        {
            transparentHpHero.SetActive(true);
            transparentAgHero.SetActive(true);
            transparentDmgHero.SetActive(true);
        }

    }
    public void DesEnemyButtonFunc()
    {
        
        hpEnemyPanel.GetComponent<Transform>().SetSiblingIndex(0);
        hpEnemy.GetComponent<Transform>().SetSiblingIndex(1);
        agEnemyPanel.GetComponent<Transform>().SetSiblingIndex(2);
        agEnemy.GetComponent<Transform>().SetSiblingIndex(3);
        dmgEnemyPanel.GetComponent<Transform>().SetSiblingIndex(4);
        dmgEnemy.GetComponent<Transform>().SetSiblingIndex(5);
        desEnemy.SetActive(false);
        SetTransparentButtonsEnemy(false);
        SaveOrLoadTimeScale(false);
    }
    public void EnemyHpButton()

    {
        SaveOrLoadTimeScale(true);
        TypeSoundScript.PlayTypeSound();
        switch (FightScript.spriteEnemyNameHp)
        {
            case "hp shield hp":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(hpShieldHp);
                break;
            case "ag shield hp":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(agShieldHp);
                break;
            case "dmg shield hp":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(dmgShieldHp);
                break;
            case "hp shield ag":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(hpShieldAg);
                break;
            case "ag shield ag":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(agShieldAg);
                break;
            case "dmg shield ag":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(dmgShieldAg);
                break;
            case "hp shield dmg":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(hpShieldDmg);
                break;
            case "ag shield dmg":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(agShieldDmg);
                break;
            case "dmg shield dmg":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(dmgShieldDmg);
                break;
        }
        SetTransparentButtonsEnemy(true);
        desEnemy.SetActive(true);
        hpEnemyPanel.GetComponent<Transform>().SetSiblingIndex(6);
        hpEnemy.GetComponent<Transform>().SetSiblingIndex(6);
    }
    public void EnemyAgButton()
    {
        SaveOrLoadTimeScale(true);
        TypeSoundScript.PlayTypeSound();
        switch (FightScript.spriteEnemyNameAgility)
        {
            case "hp horse hp":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(hpHorseHp);
                break;
            case "ag horse hp":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(agHorseHp);
                break;
            case "dmg horse hp":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(dmgHorseHp);
                break;
            case "hp horse ag":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(hpHorseAg);
                break;
            case "ag horse ag":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(agHorseAg);
                break;
            case "dmg horse ag":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(dmgHorseAg);
                break;
            case "hp horse dmg":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(hpHorseDmg);
                break;
            case "ag horse dmg":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(agHorseDmg);
                break;
            case "dmg horse dmg":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(dmgHorseDmg);
                break;
        }
        SetTransparentButtonsEnemy(true);
        desEnemy.SetActive(true);
        agEnemyPanel.GetComponent<Transform>().SetSiblingIndex(6);
        agEnemy.GetComponent<Transform>().SetSiblingIndex(6);
    }
    public void EnemyDmgButton()
    {
        SaveOrLoadTimeScale(true);
        TypeSoundScript.PlayTypeSound();
        switch (FightScript.spriteEnemyNameDamage)
        {
            case "hp spear hp":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(hpSpearHp);
                break;
            case "ag spear hp":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(agSpearHp);
                break;
            case "dmg spear hp":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(dmgSpearHp);
                break;
            case "hp spear ag":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(hpSpearAg);
                break;
            case "ag spear ag":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(agSpearAg);
                break;
            case "dmg spear ag":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(dmgSpearAg);
                break;
            case "hp spear dmg":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(hpSpearDmg);
                break;
            case "ag spear dmg":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(agSpearDmg);
                break;
            case "dmg spear dmg":
                textDesEnemy.GetComponent<TextMeshProUGUI>().SetText(dmgSpearDmg);
                break;
        }
        SetTransparentButtonsEnemy(true);
        desEnemy.SetActive(true);
        dmgEnemyPanel.GetComponent<Transform>().SetSiblingIndex(6);
        dmgEnemy.GetComponent<Transform>().SetSiblingIndex(6);
    }
    public void TransparentButtonHpEnemy()
    {

        if (hpEnemy.GetComponent<Transform>().GetSiblingIndex() == 6)
        {
            
            hpEnemyPanel.GetComponent<Transform>().SetSiblingIndex(0);
            hpEnemy.GetComponent<Transform>().SetSiblingIndex(1);
            agEnemyPanel.GetComponent<Transform>().SetSiblingIndex(2);
            agEnemy.GetComponent<Transform>().SetSiblingIndex(3);
            dmgEnemyPanel.GetComponent<Transform>().SetSiblingIndex(4);
            dmgEnemy.GetComponent<Transform>().SetSiblingIndex(5);
            desEnemy.SetActive(false);
            SetTransparentButtonsEnemy(false);
            SaveOrLoadTimeScale(false);

        }
        else
        {
            DesEnemyButtonFunc();
            EnemyHpButton();
        }
    }
    public void TransparentButtonAgEnemy()
    {

        if (agEnemy.GetComponent<Transform>().GetSiblingIndex() == 6)
        {
            
            hpEnemyPanel.GetComponent<Transform>().SetSiblingIndex(0);
            hpEnemy.GetComponent<Transform>().SetSiblingIndex(1);
            agEnemyPanel.GetComponent<Transform>().SetSiblingIndex(2);
            agEnemy.GetComponent<Transform>().SetSiblingIndex(3);
            dmgEnemyPanel.GetComponent<Transform>().SetSiblingIndex(4);
            dmgEnemy.GetComponent<Transform>().SetSiblingIndex(5);
            desEnemy.SetActive(false);
            SetTransparentButtonsEnemy(false);
            SaveOrLoadTimeScale(false);

        }
        else
        {
            DesEnemyButtonFunc();
            EnemyAgButton();
        }
    }
    public void TransparentButtonDmgEnemy()
    {

        if (dmgEnemy.GetComponent<Transform>().GetSiblingIndex() == 6)
        {
            
            hpEnemyPanel.GetComponent<Transform>().SetSiblingIndex(0);
            hpEnemy.GetComponent<Transform>().SetSiblingIndex(1);
            agEnemyPanel.GetComponent<Transform>().SetSiblingIndex(2);
            agEnemy.GetComponent<Transform>().SetSiblingIndex(3);
            dmgEnemyPanel.GetComponent<Transform>().SetSiblingIndex(4);
            dmgEnemy.GetComponent<Transform>().SetSiblingIndex(5);
            desEnemy.SetActive(false);
            SetTransparentButtonsEnemy(false);
            SaveOrLoadTimeScale(false);

        }
        else
        {
            DesEnemyButtonFunc();
            EnemyDmgButton();
        }
    }
    void SetTransparentButtonsEnemy(bool status)
    {
        if (status == false)
        {
            transparentHpEnemy.SetActive(false);
            transparentAgEnemy.SetActive(false);
            transparentDmgEnemy.SetActive(false);
        }
        else
        {
            transparentHpEnemy.SetActive(true);
            transparentAgEnemy.SetActive(true);
            transparentDmgEnemy.SetActive(true);
        }

    }
    public void SaveOrLoadTimeScale(bool a)//тру если сохранить время
    {
        if (a == true)
        {
            if (Time.timeScale != 0)
            {
                savedTime = Time.timeScale;
                Time.timeScale = 0f;
            }
        }
        else
        {
            if (!(desHero.activeSelf || desEnemy.activeSelf))
            {
                if (savedTime != 0)
                {
                    Time.timeScale = savedTime;
                }
                else//если апдейт залез между условием и приравниванием
                {
                    savedTime = 1f;
                    Time.timeScale = 1f;
                }
            }

        }
    }
    public static void HideButtonDes()
    {
        //if (tempRandomForUndescription == 0)
        //{
        //    hpShieldHp = undescriptionString;
        //    agShieldHp = undescriptionString;
        //    dmgShieldHp = undescriptionString;
        //    hpShieldAg = undescriptionString;
        //    agShieldAg = undescriptionString;
        //    dmgShieldAg = undescriptionString;
        //    hpShieldDmg = undescriptionString;
        //    agShieldDmg = undescriptionString;
        //    dmgShieldDmg = undescriptionString;
        //}
        //else if (tempRandomForUndescription == 1)
        //{
        //    hpHorseHp = undescriptionString;
        //    agHorseHp = undescriptionString;
        //    dmgHorseHp = undescriptionString;
        //    hpHorseAg = undescriptionString;
        //    agHorseAg = undescriptionString;
        //    dmgHorseAg = undescriptionString;
        //    hpHorseDmg = undescriptionString;
        //    agHorseDmg = undescriptionString;
        //    dmgHorseDmg = undescriptionString;
        //}
        //else
        //{
        //    hpSpearHp = undescriptionString;
        //    agSpearHp = undescriptionString;
        //    dmgSpearHp = undescriptionString;
        //    hpSpearAg = undescriptionString;
        //    agSpearAg = undescriptionString;
        //    dmgSpearAg = undescriptionString;
        //    hpSpearDmg = undescriptionString;
        //    agSpearDmg = undescriptionString;
        //    dmgSpearDmg = undescriptionString;
        //}
    }







}
