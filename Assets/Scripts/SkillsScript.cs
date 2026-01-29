using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillsScript : MonoBehaviour
{
    [SerializeField] Button heroDamageButton;
    [SerializeField] Button heroHpButton;
    [SerializeField] Button heroAgilityButton;
    [SerializeField] Button enemyDamageButton;
    [SerializeField] Button enemyHpButton;
    [SerializeField] Button enemyAgilityButton;
    [SerializeField] Sprite spearHpHp;
    [SerializeField] Sprite spearHpDmg;
    [SerializeField] Sprite spearHpAg;
    [SerializeField] Sprite spearDmgHp;
    [SerializeField] Sprite spearDmgDmg;
    [SerializeField] Sprite spearDmgAg;
    [SerializeField] Sprite spearAgHp;
    [SerializeField] Sprite spearAgDmg;
    [SerializeField] Sprite spearAgAg;
    [SerializeField] Sprite shieldHpHp;
    [SerializeField] Sprite shieldHpDmg;
    [SerializeField] Sprite shieldHpAg;
    [SerializeField] Sprite shieldDmgHp;
    [SerializeField] Sprite shieldDmgDmg;
    [SerializeField] Sprite shieldDmgAg;
    [SerializeField] Sprite shieldAgHp;
    [SerializeField] Sprite shieldAgDmg;
    [SerializeField] Sprite shieldAgAg;
    [SerializeField] Sprite horseHpHp;
    [SerializeField] Sprite horseHpDmg;
    [SerializeField] Sprite horseHpAg;
    [SerializeField] Sprite horseDmgHp;
    [SerializeField] Sprite horseDmgDmg;
    [SerializeField] Sprite horseDmgAg;
    [SerializeField] Sprite horseAgHp;
    [SerializeField] Sprite horseAgDmg;
    [SerializeField] Sprite horseAgAg;
    static public Sprite ChosenSpriteDamage;
    static public Sprite ChosenSpriteHp;
    static public Sprite ChosenSpriteAgility;
    public static List<int> hpList;
    public static List<int> dmgList;
    public static List<int> agList;
    public FightScript fightScript;
    private void Start() 
    {
        //fightScript = FindObjectOfType<FightScript>();
        hpList = new List<int>() { 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1000 };
        dmgList = new List<int>() { 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1000 };
        agList = new List<int>() { 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1000 };
        //HeroNewItems();
        NewItemsForEnemy();
        fightScript.SpriteNamer();
        //FightScript.maxHpEnemyForItem = 99999 * 4;
        //FightScript.enemyCurrentHp = 99999 * 4;
        ////FightScript.enemyAgility = 105;
        //FightScript.enemyDamage = 1;






        //FightScript.spriteNameHp = "hp shield dmg";//Óäàëèòü, íóæíî äëÿ ïîñòîÿííîãî âûáîğà íóæíîãî ñíàğÿæåíèÿ
        //FightScript.spriteNameAgility = "hp horse dmg";
        //FightScript.spriteNameDamage = "hp spear dmg";

        //FightScript.spriteEnemyNameHp = "dmg shield dmg";
        //FightScript.spriteEnemyNameAgility = "dmg horse dmg";
        //FightScript.spriteEnemyNameDamage = "dmg spear dmg";
    }
    //------------------------------------------------------------------------------------------------------------------------------------------------------ÂÛÁÎĞ ÏĞÅÄÌÅÒÎÂ ÃÅĞÎß
    private void HeroNewItems()
    {
        bool itemsEquals = false;
        do
        {
            int a = 0;
            int b = 0;
            int c = 0;
            itemsEquals = false;
            ChooseItemFromArrea(heroDamageButton, spearHpHp, spearAgHp, spearDmgHp,
                spearHpAg, spearAgAg, spearDmgAg, spearHpDmg, spearAgDmg, spearDmgDmg, ref a);
            ChooseItemFromArrea(heroHpButton, shieldHpHp, shieldAgHp, shieldDmgHp,
                shieldHpAg, shieldAgAg, shieldDmgAg, shieldHpDmg, shieldAgDmg, shieldDmgDmg, ref b);
            ChooseItemFromArrea(heroAgilityButton, horseHpHp, horseAgHp, horseDmgHp,
                horseHpAg, horseAgAg, horseDmgAg, horseHpDmg, horseAgDmg, horseDmgDmg, ref c);

            if ((a == b   ||
                 b == c   ||
                 c == a ) && !( a == b  &&  b == c))
            {
                itemsEquals = true; 
            }
        } while (!itemsEquals);
    }
    //------------------------------------------------------------------------------------------------------------------------------------------------------ÂÛÁÎĞ ÏĞÅÄÌÅÒÎÂ ÃÅĞÎß
    //------------------------------------------------------------------------------------------------------------------------------------------------------ÂÛÁÎĞ ÏĞÅÄÌÅÒÎÂ ÏĞÎÒÈÂÍÈÊÀ
    public void NewItemsForEnemy()//ñëó÷àéíàÿ âûáîğêà ïğåäìåòîâ ïğîòèâíèêà ñ ëîãèêîé: áåç ñåò èç 3, áåç ïîâòîğåíèé
    {
        //---------------------------------------------------------------------------------------------------------ÇÀÏÈÑÜ ÏĞÅÄÛÄÓÙÅÃÎ ÏĞÅÄÌÅÒÀ
        string saveLastHp = "";//çàïèñûâàåò ïğåäûäóùèå ïğåäìåòû
        string saveLastDamage = "";
        string saveLastAgility = "";
        bool itemsEquals = false;
        if (enemyHpButton != null ||//ïğîâåğêà íà ïåğâûé ğàç
                        enemyAgilityButton != null ||
                        enemyDamageButton != null)
        {
            saveLastHp = enemyHpButton.image.sprite.name;
            saveLastAgility = enemyAgilityButton.image.sprite.name;
            saveLastDamage = enemyDamageButton.image.sprite.name;
        }
        //---------------------------------------------------------------------------------------------------------ÇÀÏÈÑÜ ÏĞÅÄÛÄÓÙÅÃÎ ÏĞÅÄÌÅÒÀ
        //---------------------------------------------------------------------------------------------------------ÑÎÇÄÀÍÈÅ ÑÅÒÎÂ ÈÇ ÒĞ¨Õ
        if (ChooseItemsScript.heroHaveThree)//ñîçäàíèå 3-ñåòîâ
        {
            do//Ñ ïğîâğåêîé íà ïğåäûäóùèé îáúåêò
            {
                ChooseItemFromArrea(dmgList, out ChosenSpriteDamage, enemyDamageButton, spearHpHp, spearAgHp, spearDmgHp,
                spearHpAg, spearAgAg, spearDmgAg, spearHpDmg, spearAgDmg, spearDmgDmg);
            } while (enemyDamageButton.image.sprite.name == saveLastDamage
                  || enemyDamageButton.image.sprite.name == heroDamageButton.image.sprite.name);//ïğîâåğêà, ÷òîáû íå áûëî ïğåäìåòàìè êàê ó ãåğîÿ
            if (enemyDamageButton.image.sprite.name == "hp spear hp")
            {
                enemyHpButton.image.sprite = ChosenSpriteHp = shieldHpHp;
                enemyAgilityButton.image.sprite = ChosenSpriteAgility = horseHpHp;
            }
            else if (enemyDamageButton.image.sprite.name == "ag spear hp")
            {
                enemyHpButton.image.sprite = ChosenSpriteHp = shieldAgHp;
                enemyAgilityButton.image.sprite = ChosenSpriteAgility = horseAgHp;
            }
            else if (enemyDamageButton.image.sprite.name == "dmg spear hp")
            {
                enemyHpButton.image.sprite = ChosenSpriteHp = shieldDmgHp;
                enemyAgilityButton.image.sprite = ChosenSpriteAgility = horseDmgHp;
            }
            else if (enemyDamageButton.image.sprite.name == "hp spear ag")
            {
                enemyHpButton.image.sprite = ChosenSpriteHp = shieldHpAg;
                enemyAgilityButton.image.sprite = ChosenSpriteAgility = horseHpAg;
            }
            else if (enemyDamageButton.image.sprite.name == "ag spear ag")
            {
                enemyHpButton.image.sprite = ChosenSpriteHp = shieldAgAg;
                enemyAgilityButton.image.sprite = ChosenSpriteAgility = horseAgAg;
            }
            else if (enemyDamageButton.image.sprite.name == "dmg spear ag")
            {
                enemyHpButton.image.sprite = ChosenSpriteHp = shieldDmgAg;
                enemyAgilityButton.image.sprite = ChosenSpriteAgility = horseDmgAg;
            }
            else if (enemyDamageButton.image.sprite.name == "hp spear dmg")
            {
                enemyHpButton.image.sprite = ChosenSpriteHp = shieldHpDmg;
                enemyAgilityButton.image.sprite = ChosenSpriteAgility = horseHpDmg;
            }
            else if (enemyDamageButton.image.sprite.name == "ag spear dmg")
            {
                enemyHpButton.image.sprite = ChosenSpriteHp = shieldAgDmg;
                enemyAgilityButton.image.sprite = ChosenSpriteAgility = horseAgDmg;
            }
            else if (enemyDamageButton.image.sprite.name == "dmg spear dmg")
            {
                enemyHpButton.image.sprite = ChosenSpriteHp = shieldDmgDmg;
                enemyAgilityButton.image.sprite = ChosenSpriteAgility = horseDmgDmg;
            }
        }
        //---------------------------------------------------------------------------------------------------------ÑÎÇÄÀÍÈÅ ÑÅÒÎÂ ÈÇ ÒĞ¨Õ
        else
        {
            do
            {
                //---------------------------------------------------------------------------------------------------------ÏĞÎÂÅĞÊÀ ÏĞÅÄÛÄÓÙÈÉ ÏĞÅÄÌÅÒ
                do
                {
                    ChooseItemFromArrea(dmgList, out ChosenSpriteDamage, enemyDamageButton, spearHpHp, spearAgHp, spearDmgHp,
                spearHpAg, spearAgAg, spearDmgAg, spearHpDmg, spearAgDmg, spearDmgDmg);
                } while (enemyDamageButton.image.sprite.name == saveLastDamage);
                do
                {
                    ChooseItemFromArrea(hpList, out ChosenSpriteHp, enemyHpButton, shieldHpHp, shieldAgHp, shieldDmgHp,
                shieldHpAg, shieldAgAg, shieldDmgAg, shieldHpDmg, shieldAgDmg, shieldDmgDmg);
                } while (enemyHpButton.image.sprite.name == saveLastHp);
                do
                {
                    ChooseItemFromArrea(agList, out ChosenSpriteAgility, enemyAgilityButton, horseHpHp, horseAgHp, horseDmgHp,
                horseHpAg, horseAgAg, horseDmgAg, horseHpDmg, horseAgDmg, horseDmgDmg);
                } while (enemyAgilityButton.image.sprite.name == saveLastAgility);
                //---------------------------------------------------------------------------------------------------------ÏĞÎÂÅĞÊÀ ÏĞÅÄÛÄÓÙÈÉ ÏĞÅÄÌÅÒ
                //---------------------------------------------------------------------------------------------------------ÏĞÎÂÅĞÊÀ ÑÅÒ ÈÇ ÒĞ¨Õ
                itemsEquals = false;
                if (enemyHpButton.image.sprite.name == "hp shield hp"
                        && enemyAgilityButton.image.sprite.name == "hp horse hp"
                        && enemyDamageButton.image.sprite.name == "hp spear hp"

                        || enemyHpButton.image.sprite.name == "ag shield hp"
                        && enemyAgilityButton.image.sprite.name == "ag horse hp"
                        && enemyDamageButton.image.sprite.name == "ag spear hp"

                        || enemyHpButton.image.sprite.name == "dmg shield hp"
                        && enemyAgilityButton.image.sprite.name == "dmg horse hp"
                        && enemyDamageButton.image.sprite.name == "dmg spear hp"

                        || enemyHpButton.image.sprite.name == "hp shield ag"
                        && enemyAgilityButton.image.sprite.name == "hp horse ag"
                        && enemyDamageButton.image.sprite.name == "hp spear ag"

                        || enemyHpButton.image.sprite.name == "ag shield ag"
                        && enemyAgilityButton.image.sprite.name == "ag horse ag"
                        && enemyDamageButton.image.sprite.name == "ag spear ag"

                        || enemyHpButton.image.sprite.name == "dmg shield ag"
                        && enemyAgilityButton.image.sprite.name == "dmg horse ag"
                        && enemyDamageButton.image.sprite.name == "dmg spear ag"

                        || enemyHpButton.image.sprite.name == "hp shield dmg"
                        && enemyAgilityButton.image.sprite.name == "hp horse dmg"
                        && enemyDamageButton.image.sprite.name == "hp spear dmg"

                        || enemyHpButton.image.sprite.name == "ag shield dmg"
                        && enemyAgilityButton.image.sprite.name == "ag horse dmg"
                        && enemyDamageButton.image.sprite.name == "ag spear dmg"

                        || enemyHpButton.image.sprite.name == "dmg shield dmg"
                        && enemyAgilityButton.image.sprite.name == "dmg horse dmg"
                        && enemyDamageButton.image.sprite.name == "dmg spear dmg")
                {
                    itemsEquals = true;
                }
            } while (itemsEquals);
        }
            //---------------------------------------------------------------------------------------------------------ÏĞÎÂÅĞÊÀ ÑÅÒ ÈÇ ÒĞ¨Õ
            //---------------------------------------------------------------------------------------------------------ÌÅÍÜØÅ ÏÎÂÒÎĞÎÊ
            //------------------------------------------------------------ÇÄÎĞÎÂÜÅ
            int a = 0;
            if (enemyHpButton.image.sprite.name == "hp shield hp")
            {
                a = 0;
            }
            else if (enemyHpButton.image.sprite.name == "ag shield hp")
            {
                a = 1;
            }
            else if (enemyHpButton.image.sprite.name == "dmg shield hp")
            {
                a = 2;
            }
            else if (enemyHpButton.image.sprite.name == "hp shield ag")
            {
                a = 3;
            }
            else if (enemyHpButton.image.sprite.name == "ag shield ag")
            {
                a = 4;
            }
            else if (enemyHpButton.image.sprite.name == "dmg shield ag")
            {
                a = 5;
            }
            else if (enemyHpButton.image.sprite.name == "hp shield dmg")
            {
                a = 6;
            }
            else if (enemyHpButton.image.sprite.name == "ag shield dmg")
            {
                a = 7;
            }
            else if (enemyHpButton.image.sprite.name == "dmg shield dmg")
            {
                a = 8;
            }
            for (int i = 0; i < hpList.Count; i++)
            {
                if (i == a)
                {
                    hpList[i] = 1;
                }
                else if ((hpList[i] * 2) < 1500)
                {
                    hpList[i] = hpList[i] * 2;
                }
            }
            //------------------------------------------------------------ÇÄÎĞÎÂÜÅ
            //------------------------------------------------------------ÄÀÌÀÃ
            if (enemyDamageButton.image.sprite.name == "hp spear hp")
            {
                a = 0;
            }
            else if (enemyDamageButton.image.sprite.name == "ag spear hp")
            {
                a = 1;
            }
            else if (enemyDamageButton.image.sprite.name == "dmg spear hp")
            {
                a = 2;
            }
            else if (enemyDamageButton.image.sprite.name == "hp spear ag")
            {
                a = 3;
            }
            else if (enemyDamageButton.image.sprite.name == "ag spear ag")
            {
                a = 4;
            }
            else if (enemyDamageButton.image.sprite.name == "dmg spear ag")
            {
                a = 5;
            }
            else if (enemyDamageButton.image.sprite.name == "hp spear dmg")
            {
                a = 6;
            }
            else if (enemyDamageButton.image.sprite.name == "ag spear dmg")
            {
                a = 7;
            }
            else if (enemyDamageButton.image.sprite.name == "dmg spear dmg")
            {
                a = 8;
            }
            for (int i = 0; i < dmgList.Count; i++)
            {
                if (i == a)
                {
                    dmgList[i] = 1;
                }
                else if ((dmgList[i] * 2) < 1500)
                {
                    dmgList[i] = dmgList[i] * 2;
                }
            }
            //------------------------------------------------------------ÄÀÌÀÃ
            //------------------------------------------------------------ËÎÂÊÎÑÒÜ
            if (enemyAgilityButton.image.sprite.name == "hp horse hp")
            {
                a = 0;
            }
            else if (enemyAgilityButton.image.sprite.name == "ag horse hp")
            {
                a = 1;
            }
            else if (enemyAgilityButton.image.sprite.name == "dmg horse hp")
            {
                a = 2;
            }
            else if (enemyAgilityButton.image.sprite.name == "hp horse ag")
            {
                a = 3;
            }
            else if (enemyAgilityButton.image.sprite.name == "ag horse ag")
            {
                a = 4;
            }
            else if (enemyAgilityButton.image.sprite.name == "dmg horse ag")
            {
                a = 5;
            }
            else if (enemyAgilityButton.image.sprite.name == "hp horse dmg")
            {
                a = 6;
            }
            else if (enemyAgilityButton.image.sprite.name == "ag horse dmg")
            {
                a = 7;
            }
            else if (enemyAgilityButton.image.sprite.name == "dmg horse dmg")
            {
                a = 8;
            }
            for (int i = 0; i < agList.Count; i++)
            {
                if (i == a)
                {
                    agList[i] = 1;
                }
                else if ((agList[i] * 2) < 1500)
                {
                    agList[i] = agList[i] * 2;
                }
            }
            //------------------------------------------------------------ËÎÂÊÎÑÒÜ
            //---------------------------------------------------------------------------------------------------------ÌÅÍÜØÅ ÏÎÂÒÎĞÎÊ    
    }
    //------------------------------------------------------------------------------------------------------------------------------------------------------ÂÛÁÎĞ ÏĞÅÄÌÅÒÎÂ ÏĞÎÒÈÂÍÈÊÀ
    public static void ChooseItemFromArrea(List<int> tempList, out Sprite chosenSprite, Button button, Sprite a, Sprite b, Sprite c,//äëÿ ïğîòèâíèêà
        Sprite d, Sprite e, Sprite f, Sprite g, Sprite h, Sprite j)
    {
        System.Random myRandom = new System.Random();
        int item = 0;
        myRandomScript.RandomFunc(ref tempList, ref item);
        switch (item)
        {
            case 0:
                button.image.sprite = a;
                chosenSprite = a;
                break;
            case 1:
                button.image.sprite = b;
                chosenSprite = b;
                break;
            case 2:
                button.image.sprite = c;
                chosenSprite = c;
                break;
            case 3:
                button.image.sprite = d;
                chosenSprite = d;
                break;
            case 4:
                button.image.sprite = e;
                chosenSprite = e;
                break;
            case 5:
                button.image.sprite = f;
                chosenSprite = f;
                break;
            case 6:
                button.image.sprite = g;
                chosenSprite = g;
                break;
            case 7:
                button.image.sprite = h;
                chosenSprite = h;
                break;
            case 8:
                button.image.sprite = j;
                chosenSprite = j;
                break;
            default:
                //Debug.Log("ERROR");
                chosenSprite = j;
                break;
        }
    }

    public static void ChooseItemFromArrea(Button button, Sprite a, Sprite b, Sprite c,//äëÿ ãåğîÿ
        Sprite d, Sprite e, Sprite f, Sprite g, Sprite h, Sprite j , ref int result)
    {
        System.Random myRandom = new System.Random();
        int item = 0;
        item = myRandom.Next(0, 9);
        switch (item)
        {
            case 0:
                button.image.sprite = a;
                break;
            case 1:
                button.image.sprite = b;
                break;
            case 2:
                button.image.sprite = c;
                break;
            case 3:
                button.image.sprite = d;
                break;
            case 4:
                button.image.sprite = e;
                break;
            case 5:
                button.image.sprite = f;
                break;
            case 6:
                button.image.sprite = g;
                break;
            case 7:
                button.image.sprite = h;
                break;
            case 8:
                button.image.sprite = j;
                break;
        }
        result = item;

    }
}
