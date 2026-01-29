using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChooseItemsScript : MonoBehaviour
{
    [SerializeField] private GameObject canvas;
    [SerializeField] private GameObject textfield1;
    [SerializeField] private GameObject textfield2;
    [SerializeField] private GameObject textfield3;
    TextMeshProUGUI textfieldText1;
    TextMeshProUGUI textfieldText2;
    TextMeshProUGUI textfieldText3;

    [SerializeField] Button heroDamageButton;//кнопки героя
    [SerializeField] Button heroHpButton;
    [SerializeField] Button heroAgilityButton;
    [SerializeField] Button buttonHp;//Кнопки повышения уровня
    [SerializeField] Button buttonDamage;
    [SerializeField] Button buttonAgility;

    [SerializeField] Button plusLevel;

    [SerializeField] TextMeshProUGUI desHp;
    [SerializeField] TextMeshProUGUI desAg;
    [SerializeField] TextMeshProUGUI desDmg;

    public static bool heroHaveThree;
    public static bool iChooseMyItem;

    public Inventory inventory;
    private void Start()
    {
        //inventory = FindObjectOfType<Inventory>();
        iChooseMyItem = false;
        textfieldText1 = textfield1.GetComponent<TextMeshProUGUI>();
        textfieldText2 = textfield2.GetComponent<TextMeshProUGUI>();
        textfieldText3 = textfield3.GetComponent<TextMeshProUGUI>();
        canvas.SetActive(false);
    }
    private void Update()
    {
        MySetText();
        SetDescription();
    }
    static public void decipher(Sprite mySprite, Button button)
    {
        button.image.sprite = mySprite;
    }
    private void HandOverToHero(Button buttonHero, Button buttonLvl)//передаёт к кнопке героя кнопку уровня
    {
        buttonHero.image.sprite = buttonLvl.image.sprite;
    }
    public void MySetText()
    {
        int enemyHp = (int)FightScript.saveEnemyHp;
        int enemyDamage = (int)FightScript.saveEnemyDamage;
        int enemyAgility = (int)FightScript.saveEnemyAgility;
        string enemyHpS = enemyHp.ToString();
        string enemyDamageS = enemyDamage.ToString();
        string enemyAgilityS = enemyAgility.ToString();
        textfieldText1.SetText(enemyHpS);
        textfieldText2.SetText(enemyDamageS);
        textfieldText3.SetText(enemyAgilityS);

    }
    public void SetDescription()
    {
        switch (buttonHp.image.sprite.name.ToString())
        {
            case "hp shield hp":
                desHp.SetText(DescriptionItems.hpShieldHp);
                break;
            case "ag shield hp":
                desHp.SetText(DescriptionItems.agShieldHp);
                break;
            case "dmg shield hp":
                desHp.SetText(DescriptionItems.dmgShieldHp);
                break;
            case "hp shield ag":
                desHp.SetText(DescriptionItems.hpShieldAg);
                break;
            case "ag shield ag":
                desHp.SetText(DescriptionItems.agShieldAg);
                break;
            case "dmg shield ag":
                desHp.SetText(DescriptionItems.dmgShieldAg);
                break;
            case "hp shield dmg":
                desHp.SetText(DescriptionItems.hpShieldDmg);
                break;
            case "ag shield dmg":
                desHp.SetText(DescriptionItems.agShieldDmg);
                break;
            case "dmg shield dmg":
                desHp.SetText(DescriptionItems.dmgShieldDmg);
                break;
        }
        switch (buttonAgility.image.sprite.name.ToString())
        {
            case "hp horse hp":
                desAg.SetText(DescriptionItems.hpHorseHp);
                break;
            case "ag horse hp":
                desAg.SetText(DescriptionItems.agHorseHp);
                break;
            case "dmg horse hp":
                desAg.SetText(DescriptionItems.dmgHorseHp);
                break;
            case "hp horse ag":
                desAg.SetText(DescriptionItems.hpHorseAg);
                break;
            case "ag horse ag":
                desAg.SetText(DescriptionItems.agHorseAg);
                break;
            case "dmg horse ag":
                desAg.SetText(DescriptionItems.dmgHorseAg);
                break;
            case "hp horse dmg":
                desAg.SetText(DescriptionItems.hpHorseDmg);
                break;
            case "ag horse dmg":
                desAg.SetText(DescriptionItems.agHorseDmg);
                break;
            case "dmg horse dmg":
                desAg.SetText(DescriptionItems.dmgHorseDmg);
                break;
        }
        switch (buttonDamage.image.sprite.name.ToString())
        {
            case "hp spear hp":
                desDmg.SetText(DescriptionItems.hpSpearHp);
                break;
            case "ag spear hp":
                desDmg.SetText(DescriptionItems.agSpearHp);
                break;
            case "dmg spear hp":
                desDmg.SetText(DescriptionItems.dmgSpearHp);
                break;
            case "hp spear ag":
                desDmg.SetText(DescriptionItems.hpSpearAg);
                break;
            case "ag spear ag":
                desDmg.SetText(DescriptionItems.agSpearAg);
                break;
            case "dmg spear ag":
                desDmg.SetText(DescriptionItems.dmgSpearAg);
                break;
            case "hp spear dmg":
                desDmg.SetText(DescriptionItems.hpSpearDmg);
                break;
            case "ag spear dmg":
                desDmg.SetText(DescriptionItems.agSpearDmg);
                break;
            case "dmg spear dmg":
                desDmg.SetText(DescriptionItems.dmgSpearDmg);
                break;
        }
    }
    public void ButtonSaveChangeHp()
    {
        TypeSoundScript.PlayTypeSound();
        FightScript.heroCurrentHp = FightScript.startHeroHp = FightScript.maxHpHeroForItem = FightScript.saveEnemyHp;
        canvas.SetActive(false);
        HandOverToHero(heroHpButton, buttonHp);
        Time.timeScale = 1f;
        iChooseMyItem = true;
        CheckHeroForSet(ref heroHaveThree);
    }
    public void ButtonSaveChangeDamage()
    {
        TypeSoundScript.PlayTypeSound();
        FightScript.heroDamage = FightScript.startHeroDamage = FightScript.saveEnemyDamage;
        canvas.SetActive(false);
        HandOverToHero(heroDamageButton, buttonDamage);
        Time.timeScale = 1f;
        iChooseMyItem = true;
        CheckHeroForSet(ref heroHaveThree);
    }
    public void ButtonSaveChangeAgility()
    {
        TypeSoundScript.PlayTypeSound();
        FightScript.heroAgility = FightScript.startHeroAgility = FightScript.saveEnemyAgility;
        canvas.SetActive(false);
        HandOverToHero(heroAgilityButton, buttonAgility);
        Time.timeScale = 1f;
        iChooseMyItem = true;
        CheckHeroForSet(ref heroHaveThree);
    }
    public void ButtonSaveChangePlusLevel()
    {
        TypeSoundScript.PlayTypeSound();
        FightScript.heroCurrentHp = FightScript.startHeroHp = FightScript.maxHpHeroForItem = FightScript.startHeroHp + (2f * 4f);
        FightScript.heroAgility = FightScript.startHeroAgility = FightScript.startHeroAgility + 2f;
        FightScript.heroDamage = FightScript.startHeroDamage = FightScript.startHeroDamage + 2f;
        canvas.SetActive(false);
        Time.timeScale = 1f;
        iChooseMyItem = true;
    }
    void CheckHeroForSet(ref bool a)
    {
        if (heroHpButton.image.sprite.name == "hp shield hp"
                && heroAgilityButton.image.sprite.name == "hp horse hp"
                && heroDamageButton.image.sprite.name == "hp spear hp"

                || heroHpButton.image.sprite.name == "ag shield hp"
                && heroAgilityButton.image.sprite.name == "ag horse hp"
                && heroDamageButton.image.sprite.name == "ag spear hp"

                || heroHpButton.image.sprite.name == "dmg shield hp"
                && heroAgilityButton.image.sprite.name == "dmg horse hp"
                && heroDamageButton.image.sprite.name == "dmg spear hp"

                || heroHpButton.image.sprite.name == "hp shield ag"
                && heroAgilityButton.image.sprite.name == "hp horse ag"
                && heroDamageButton.image.sprite.name == "hp spear ag"

                || heroHpButton.image.sprite.name == "ag shield ag"
                && heroAgilityButton.image.sprite.name == "ag horse ag"
                && heroDamageButton.image.sprite.name == "ag spear ag"

                || heroHpButton.image.sprite.name == "dmg shield ag"
                && heroAgilityButton.image.sprite.name == "dmg horse ag"
                && heroDamageButton.image.sprite.name == "dmg spear ag"

                || heroHpButton.image.sprite.name == "hp shield dmg"
                && heroAgilityButton.image.sprite.name == "hp horse dmg"
                && heroDamageButton.image.sprite.name == "hp spear dmg"

                || heroHpButton.image.sprite.name == "ag shield dmg"
                && heroAgilityButton.image.sprite.name == "ag horse dmg"
                && heroDamageButton.image.sprite.name == "ag spear dmg"

                || heroHpButton.image.sprite.name == "dmg shield dmg"
                && heroAgilityButton.image.sprite.name == "dmg horse dmg"
                && heroDamageButton.image.sprite.name == "dmg spear dmg")
        {
            if (heroHpButton.image.sprite.name == "hp shield hp")
            {
                SkillsScript.hpList = new List<int>() { 0, 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1000 };
                SkillsScript.agList = new List<int>() { 0, 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1000 };
                SkillsScript.dmgList = new List<int>() { 0, 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1000 };
            }
            else if (heroHpButton.image.sprite.name == "ag shield hp")
            {
                SkillsScript.hpList = new List<int>() { 1000, 0, 1000, 1000, 1000, 1000, 1000, 1000, 1000 };
                SkillsScript.agList = new List<int>() { 1000, 0, 1000, 1000, 1000, 1000, 1000, 1000, 1000 };
                SkillsScript.dmgList = new List<int>() { 1000, 0, 1000, 1000, 1000, 1000, 1000, 1000, 1000 };
            }
            else if (heroHpButton.image.sprite.name == "dmg shield hp")
            {
                SkillsScript.hpList = new List<int>() { 1000, 1000, 0, 1000, 1000, 1000, 1000, 1000, 1000 };
                SkillsScript.agList = new List<int>() { 1000, 1000, 0, 1000, 1000, 1000, 1000, 1000, 1000 };
                SkillsScript.dmgList = new List<int>() { 1000, 1000, 0, 1000, 1000, 1000, 1000, 1000, 1000 };
            }
            else if (heroHpButton.image.sprite.name == "hp shield ag")
            {
                SkillsScript.hpList = new List<int>() { 1000, 1000, 1000, 0, 1000, 1000, 1000, 1000, 1000 };
                SkillsScript.agList = new List<int>() { 1000, 1000, 1000, 0, 1000, 1000, 1000, 1000, 1000 };
                SkillsScript.dmgList = new List<int>() { 1000, 1000, 1000, 0, 1000, 1000, 1000, 1000, 1000 };
            }
            else if (heroHpButton.image.sprite.name == "ag shield ag")
            {
                SkillsScript.hpList = new List<int>() { 1000, 1000, 1000, 1000, 0, 1000, 1000, 1000, 1000 };
                SkillsScript.agList = new List<int>() { 1000, 1000, 1000, 1000, 0, 1000, 1000, 1000, 1000 };
                SkillsScript.dmgList = new List<int>() { 1000, 1000, 1000, 1000, 0, 1000, 1000, 1000, 1000 };
            }
            else if (heroHpButton.image.sprite.name == "dmg shield ag")
            {
                SkillsScript.hpList = new List<int>() { 1000, 1000, 1000, 1000, 1000, 0, 1000, 1000, 1000 };
                SkillsScript.agList = new List<int>() { 1000, 1000, 1000, 1000, 1000, 0, 1000, 1000, 1000 };
                SkillsScript.dmgList = new List<int>() { 1000, 1000, 1000, 1000, 1000, 0, 1000, 1000, 1000 };
            }
            else if (heroHpButton.image.sprite.name == "hp shield dmg")
            {
                SkillsScript.hpList = new List<int>() { 1000, 1000, 1000, 1000, 1000, 1000, 0, 1000, 1000 };
                SkillsScript.agList = new List<int>() { 1000, 1000, 1000, 1000, 1000, 1000, 0, 1000, 1000 };
                SkillsScript.dmgList = new List<int>() { 1000, 1000, 1000, 1000, 1000, 1000, 0, 1000, 1000 };
            }
            else if (heroHpButton.image.sprite.name == "ag shield dmg")
            {
                SkillsScript.hpList = new List<int>() { 1000, 1000, 1000, 1000, 1000, 1000, 1000, 0, 1000 };
                SkillsScript.agList = new List<int>() { 1000, 1000, 1000, 1000, 1000, 1000, 1000, 0, 1000 };
                SkillsScript.dmgList = new List<int>() { 1000, 1000, 1000, 1000, 1000, 1000, 1000, 0, 1000 };
            }
            else if (heroHpButton.image.sprite.name == "dmg shield dmg")
            {
                SkillsScript.hpList = new List<int>() { 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1000, 0 };
                SkillsScript.agList = new List<int>() { 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1000, 0 };
                SkillsScript.dmgList = new List<int>() { 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1000, 0 };
            }

            a = true;
        }
        else
        {
            a = false;
        }
    }
}
