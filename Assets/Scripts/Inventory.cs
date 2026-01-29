using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private GameObject field1;
    [SerializeField] private GameObject field2;
    [SerializeField] private GameObject field3;
    [SerializeField] private GameObject field4;
    [SerializeField] private GameObject field5;
    [SerializeField] private GameObject field6;
    [SerializeField] private GameObject maxHpHero;
    [SerializeField] private GameObject maxHpEnemy;
    TextMeshProUGUI textFieldText1;
    TextMeshProUGUI textFieldText2;
    TextMeshProUGUI textFieldText3;
    TextMeshProUGUI textFieldText4;
    TextMeshProUGUI textFieldText5;
    TextMeshProUGUI textFieldText6;
    TextMeshProUGUI textMaxHpHero;
    TextMeshProUGUI textMaxHpEnemy;

    public GameObject enemyGameObj;
    public GameObject heroGameObj;
    private void Start()
    {
        Application.targetFrameRate = 65;//ограничение количества кадров, для андроида дефолт 30
        //enemyGameObj = GameObject.Find("Enemy");
        //heroGameObj = GameObject.Find("Hero");
        textFieldText1 = field1.GetComponent<TextMeshProUGUI>();
        textFieldText2 = field2.GetComponent<TextMeshProUGUI>();
        textFieldText3 = field3.GetComponent<TextMeshProUGUI>();
        textFieldText4 = field4.GetComponent<TextMeshProUGUI>();
        textFieldText5 = field5.GetComponent<TextMeshProUGUI>();
        textFieldText6 = field6.GetComponent<TextMeshProUGUI>();
        textMaxHpHero = maxHpHero.GetComponent<TextMeshProUGUI>();
        textMaxHpEnemy = maxHpEnemy.GetComponent<TextMeshProUGUI>();
    }
    private void Update()
    {
        MySetText();
    }
    public void MySetText()
    {
        int heroCurrentHp = (int)FightScript.heroCurrentHp;
        int heroDamage = (int)FightScript.heroDamage;
        int heroAgility = (int)FightScript.heroAgility;
        int enemyCurrentHp = (int)FightScript.enemyCurrentHp;
        int enemyDamage = (int)FightScript.enemyDamage;
        int enemyAgility = (int)FightScript.enemyAgility;
        int maxHpHero = (int)FightScript.maxHpHeroForItem;
        int maxHpEnemy = (int)FightScript.maxHpEnemyForItem;

        if (FightScript.heroCurrentHp < 1 &&
            FightScript.heroCurrentHp > 0)
        {
            heroCurrentHp = 1;
        }
        if (FightScript.enemyCurrentHp < 1 &&
            FightScript.enemyCurrentHp > 0)
        {
            enemyCurrentHp = 1;
        }


        string heroCurrentHpS = heroCurrentHp.ToString();
        string heroDamageS = heroDamage.ToString();
        string heroAgilityS = heroAgility.ToString();
        string enemyCurrentHpS = enemyCurrentHp.ToString();
        string enemyDamageS = enemyDamage.ToString();
        string enemyAgilityS = enemyAgility.ToString();
        string maxHpHeroS = maxHpHero.ToString();
        string maxHpEnemyS = maxHpEnemy.ToString();




        PhysicsPrefix(ref heroCurrentHpS);
        PhysicsPrefix(ref heroDamageS);
        PhysicsPrefix(ref heroAgilityS);
        PhysicsPrefix(ref enemyCurrentHpS);
        PhysicsPrefix(ref enemyDamageS);
        PhysicsPrefix(ref enemyAgilityS);
        PhysicsPrefix(ref maxHpEnemyS);
        PhysicsPrefix(ref maxHpHeroS);















        textFieldText1.SetText(heroCurrentHpS);
        textFieldText2.SetText(heroDamageS);
        textFieldText3.SetText(heroAgilityS);
        textFieldText4.SetText(enemyCurrentHpS);
        textFieldText5.SetText(enemyDamageS);
        textFieldText6.SetText(enemyAgilityS);
        textMaxHpHero.SetText(maxHpHeroS);
        textMaxHpEnemy.SetText(maxHpEnemyS);
    }



    public void PhysicsPrefix(ref string b)
    {;
        if (b.Length < 4)
        {
        }
        else if (b.Length == 4)
        {
            b = $"{b[0]},{b[1]}{b[2]}k";
        }
        else if (b.Length == 5)
        {
            b = $"{b[0]}{b[1]},{b[2]}k";
        }
        else if (b.Length == 6)
        {
            b = $"{b[0]}{b[1]}{b[2]}k";
        }
        else if (b.Length == 7)
        {
            b = $"{b[0]},{b[1]}{b[2]}M";
        }
        else if (b.Length == 8)
        {
            b = $"{b[0]}{b[1]},{b[2]}M";
        }
        else if (b.Length == 9)
        {
            b = $"{b[0]}{b[1]}{b[2]}M";
        }

    }






}
