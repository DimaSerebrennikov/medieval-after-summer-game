using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FightScript : MonoBehaviour
{
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------ПОЛЯ ЮНИТИ
    [SerializeField] Button heroDamageButton;//кнопки снаряжения
    [SerializeField] Button heroHpButton;
    [SerializeField] Button heroAgilityButton;
    [SerializeField] Button enemyDamageButton;
    [SerializeField] Button enemyHpButton;
    [SerializeField] Button enemyAgilityButton;
    [SerializeField] Sprite spearHpHp;//набор всех снаряжений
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
    [SerializeField] Button buttonHp;//Кнопки повышения уровня
    [SerializeField] Button buttonDamage;
    [SerializeField] Button buttonAgility;
    [SerializeField] Transform barrelHero;
    [SerializeField] Transform barrelEnemy;
    [SerializeField] GameObject knife;
    [SerializeField] GameObject landscapeTest;
    [SerializeField] GameObject canvas;
    [SerializeField] GameObject hitObj;
    [SerializeField] TextMeshProUGUI myRecord;
    [SerializeField] AudioSource soundHit;
    [SerializeField] AudioSource soundVictory;
    Animator animatorHitObj;
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------ПОЛЯ ЮНИТИ
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------КОМПОНЕНТЫ
    public DescriptionItems desriptionItems;
    public FightCenterScript fightCenberScript;
    public Landscape landscape;
    public GameObject enemyGameObj;
    public SkillsScript skillscript;
    public Hero heroScript;
    static System.Random myRandom;
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------КОМПОНЕНТЫ
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------ХАРАКТЕРИСТИКИ
    static public float heroCurrentHp;
    static public float heroDamage;
    static public float heroAgility;
    static public float enemyCurrentHp;
    static public float enemyDamage;
    static public float enemyAgility;
    static public float saveEnemyHp;//Сохранённые параметры предыдущего ПРОТИВНИКа
    static public float saveEnemyDamage;
    static public float saveEnemyAgility;
    static public float startHeroHp;//Записанное рандомом значение следующего протинвика и значения героя перед боем
    static public float startHeroDamage;
    static public float startHeroAgility;
    static public float startEnemyHp;
    static public float startEnemyDamage;
    static public float startEnemyAgility;
    static public float maxHpHeroForItem;
    static public float maxHpEnemyForItem;
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------ХАРАКТЕРИСТИКИ
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------НАЗВАНИЯ ПРЕДМЕТОВ
    public static string spriteNameHp;//Названия снаряжений вписанные в спрайты
    public static string spriteNameDamage;
    public static string spriteNameAgility;
    public static string spriteEnemyNameHp;
    public static string spriteEnemyNameDamage;
    public static string spriteEnemyNameAgility;
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------НАЗВАНИЯ ПРЕДМЕТОВ
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------ДРУГОЕ
    int enemyCount;
    static public bool counterOfFlagToContinueEnemy;//обозначает для скрипта противника, что противник был убит
    static public bool counterOfFlagToContinueHero;
    static public bool flagToContinue;
    public float stepLevel;
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------ДРУГОЕ
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------ДЛЯ ПРЕДМЕТОВ
    float forHpSpearHpHero;
    float forHpSpearHpEnemy;
    float missingHeroHp;
    float missingEnemyHp;
    static public bool fightEnd;
    bool antiHealHero;
    bool antiHealEnemy;
    bool forKnifeHitedByHero;
    bool forKnifeHitedByEnemy;
    float armorHero;
    float armorEnemy;
    float heroCut;
    float increaseStepLevel;
    float enemyCut;
    float heroCutReflect;
    float enemyCutReflect;
    bool forAgShieldDmgHeroBitten;//превратить промах в удар
    bool forAgShieldDmgEnemyBitten;
    bool dmgSpearDmg;//пропускает удар
    bool dmgShieldDmgHero;//показывает что функция уже произошла, обновляется после убийства
    bool dmgShieldDmgEnemy;
    bool dmgShieldDmgRepresentingHero;//отражение
    bool dmgShieldDmgRepresentingEnemy;
    bool waiterFinish;//Ждёт окончания фиксапдейта
    bool imDone;//фиксапдейт даёт понять что он всё
    bool forAgSpearHpHero;//тру если можно дать ловкости при низком хп
    bool forAgSpearHpEnemy;//тру если можно дать ловкости при низком хп
    float forAgSpearHpTempHero;//записывает для предмета ловкость которую нужно прибавлять и отнимать
    float forAgSpearHpTempEnemy;
    public float imageAgilityHero;//для мнимой ловкости
    public float imageAgilityEnemy;
    float imageAgilityHeroSaved;
    float imageAgilityEnemySaved;
    bool forDmgShieldAgHero;
    bool forDmgShieldAgEnemy;
    int haveToHit;//0 = ударил враг, 1 = ударили герой
    float forDmgHorseAgHero;
    float forDmgHorseAgEnemy;
    private GameObject spawnedKnifeHero;
    private GameObject spawnedKnifeEnemy;
    bool forHpSpearAgHero;
    bool forHpSpearAgEnemy;
    float timerForItem;
    int dmgSpearDmgCounter;
    public static bool weHaveHorse;
    float bonusDamage;
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------ДЛЯ ПРЕДМЕТОВ
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------КОНСТАНТЫ
    const int cStepForCounter = 30;
    const int cSweepDown = 23;
    const int cSweepUp = 8;
    const int cHpFactor = 4;
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------КОНСТАНТЫ
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------СВОЙСТВА
    public float HeroBitten//уменьшает указанный урон от брони
    {
        set
        {
            float a = heroCurrentHp - value;//сколько нанесли урона
            a = a - armorHero;

            if (a > 0)
            {
                if (spriteNameHp == "ag shield dmg")
                {
                    if (heroAgility > heroDamage)
                    {
                        float agShileldDmgResist = (heroAgility - heroDamage) / ((heroAgility + heroDamage) * 0.01f);
                        if (agShileldDmgResist > 34f)
                        {
                            agShileldDmgResist = 34f;
                        }
                        heroCurrentHp = heroCurrentHp - a + (agShileldDmgResist * a * 0.01f) * 0.85f;
                    }
                    else
                    {
                        float agShileldDmgResist = (heroDamage - heroAgility) / ((heroAgility + heroDamage) * 0.01f);
                        if (agShileldDmgResist > 34f)
                        {
                            agShileldDmgResist = 34f;
                        }
                        heroCurrentHp = heroCurrentHp - a + (agShileldDmgResist * a * 0.01f) * 0.85f;
                    }
                }
                else
                {
                    heroCurrentHp = heroCurrentHp - a;
                }
            }
        }
    }
    public float EnemyBitten//уменьшает указанный урон от брони
    {
        set
        {
            float a = enemyCurrentHp - value;//сколько нанесли урона
            if (Hero.chosenCharacter == 3)
            {
                a = a * bonusDamage;
            }
            a = a - armorEnemy;
            if (a > 0)
            {
                if (spriteEnemyNameHp == "ag shield dmg")
                {
                    if (enemyAgility > enemyDamage)
                    {
                        float agShileldDmgResist = (enemyAgility - enemyDamage) / ((enemyAgility + enemyDamage) * 0.01f);
                        if (agShileldDmgResist > 34f)
                        {
                            agShileldDmgResist = 34f;
                        }
                        enemyCurrentHp = enemyCurrentHp - a + (agShileldDmgResist * a * 0.01f) * 0.85f;
                    }
                    else
                    {
                        float agShileldDmgResist = (enemyDamage - enemyAgility) / ((enemyAgility + enemyDamage) * 0.01f);
                        if (agShileldDmgResist > 34f)
                        {
                            agShileldDmgResist = 34f;
                        }
                        enemyCurrentHp = enemyCurrentHp - a + (agShileldDmgResist * a * 0.01f) * 0.85f;
                    }
                }
                else
                {
                    enemyCurrentHp = enemyCurrentHp - a;
                }
            }
        }
    }
    private float HealHero
    {
        set
        {
            float a = value - heroCurrentHp;
            if (!antiHealEnemy)
            {
                heroCurrentHp = heroCurrentHp + a;
            }
            else
            {
                HeroBitten = heroCurrentHp - a / 2;
            }
            if (maxHpHeroForItem < heroCurrentHp)
            {
                heroCurrentHp = maxHpHeroForItem;
            }
        }
    }
    private float HealEnemy
    {
        set
        {
            float a = value - enemyCurrentHp;
            if (!antiHealHero)
            {
                enemyCurrentHp = enemyCurrentHp + a;
            }
            else
            {
                EnemyBitten = enemyCurrentHp - a / 2;
            }
            if (maxHpEnemyForItem < enemyCurrentHp)
            {
                enemyCurrentHp = maxHpEnemyForItem;
            }
        }
    }
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------СВОЙСТВА
    private void Start()
    {
        //desriptionItems = FindObjectOfType<DescriptionItems>();
        //fightCenberScript = FindObjectOfType<FightCenterScript>();
        //landscape = FindObjectOfType<Landscape>();
        //skillscript = FindObjectOfType<SkillsScript>();
        //heroScript = FindObjectOfType<Hero>();
        //adScript = FindObjectOfType<AdScript>();
        //enemyGameObj = GameObject.Find("Enemy");
        myRandom = new System.Random();
        animatorHitObj = hitObj.GetComponent<Animator>();
        stepLevel = 230f;
        ChooseItemsScript.heroHaveThree = false;
        //---------------------------------------------------------------------------------------------------------ПАРАМЕТРЫ ПЕРСОНАЖЕЙ
        heroCurrentHp = 300f * cHpFactor;
        heroDamage = 300f;
        heroAgility = 300f;
        maxHpHeroForItem = 300f * cHpFactor;//Для предметов
        newStatsForEnemy();
        //---------------------------------------------------------------------------------------------------------ПАРАМЕТРЫ ПЕРСОНАЖЕЙ
        saveEnemyHp = 0;//Сохранённые параметры предыдущего ПРОТИВНИКа
        saveEnemyDamage = 0;
        saveEnemyAgility = 0;
        startHeroHp = 300f * cHpFactor;//Записанное рандомом значение следующего протинвика и значения героя перед боем
        startHeroDamage = 300f;
        startHeroAgility = 300f;
        enemyCount = 0;
        counterOfFlagToContinueEnemy = false;
        counterOfFlagToContinueHero = false;
        flagToContinue = false;
        spriteNameHp = "";//Названия снаряжений вписанные в спрайты
        spriteNameDamage = "";
        spriteNameAgility = "";
        spriteEnemyNameHp = "";
        spriteEnemyNameDamage = "";
        spriteEnemyNameAgility = "";
        forHpSpearHpHero = 0;//Предметы
        forHpSpearHpEnemy = 0;
        missingHeroHp = 0;
        missingEnemyHp = 0;
        fightEnd = false;
        antiHealHero = false;
        antiHealEnemy = false;
        forKnifeHitedByHero = false;
        forKnifeHitedByEnemy = false;
        armorHero = 0f;
        armorEnemy = 0f;
        heroCut = 0;
        enemyCut = 0;
        heroCutReflect = 0;
        enemyCutReflect = 0;
        forAgShieldDmgHeroBitten = false;//превратить промах в удар
        forAgShieldDmgEnemyBitten = false;
        dmgSpearDmg = false;//пропускает удар
        dmgShieldDmgHero = true;//показывает что функция уже произошла, обновляется после убийства
        dmgShieldDmgEnemy = true;
        dmgShieldDmgRepresentingHero = false;//отражение
        dmgShieldDmgRepresentingEnemy = false;
        waiterFinish = false;
        imDone = true;
        forAgSpearHpHero = true;
        forAgSpearHpEnemy = true;
        forAgSpearHpTempHero = 0;
        forAgSpearHpTempEnemy = 0;
        imageAgilityHero = 0f;//для мнимой ловкости
        imageAgilityEnemy = 0f;
        imageAgilityHeroSaved = 0f;
        imageAgilityEnemySaved = 0f;
        forDmgHorseAgHero = 0f;
        forDmgHorseAgEnemy = 0f;
        haveToHit = 3;
        forDmgShieldAgHero = true;
        forDmgShieldAgEnemy = true;
        forHpSpearAgHero = true;
        forHpSpearAgEnemy = true;
        timerForItem = 0f;
        dmgSpearDmgCounter = 0;
        weHaveHorse = false;
        increaseStepLevel = 2.1f;
        bonusDamage = 1;

    }
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------ТИКАЮЩИЕ ПРЕДМЕТЫ
    private void FixedUpdate()
    {
        if (imDone == false)
        {
            if (timerForItem >= 0)//таймер для предмета
            {
                timerForItem = timerForItem + Time.fixedDeltaTime;
            }
            if (timerForItem >= 32f)// каждые 32 секунд приравнивает
            {
                //Debug.Log("Heii");
                timerForItem = -5f;
                if (spriteNameDamage == "ag spear dmg" && enemyCurrentHp > heroDamage + 1)
                {
                    enemyCurrentHp = heroDamage + 1f;
                }
                if (spriteEnemyNameDamage == "ag spear dmg" && heroCurrentHp > enemyDamage + 1)
                {
                    heroCurrentHp = enemyDamage + 1f;
                }
            }
            if (forKnifeHitedByHero && armorEnemy == 0f)//Урон от ножа герой 
            {
                EnemyBitten = enemyCurrentHp - (heroAgility * 0.00061f * Time.fixedDeltaTime / 0.017f);
            }
            if (forKnifeHitedByEnemy && armorHero == 0f)//Урон от ножа противник
            {
                HeroBitten = heroCurrentHp - (enemyAgility * 0.00061f * Time.fixedDeltaTime / 0.017f);
            }
            if (heroCut > 0)//урон от пореза герой
            {
                enemyCurrentHp = enemyCurrentHp - (heroAgility * heroCut * 0.0002f * Time.fixedDeltaTime / 0.017f);
            }
            if (heroCutReflect > 0)//урон от пореза отражённый героем в противника
            {
                enemyCurrentHp = enemyCurrentHp - (enemyAgility * heroCutReflect * 0.0002f * Time.fixedDeltaTime / 0.017f);
            }
            if (enemyCut > 0)//урон от пореза противник
            {
                heroCurrentHp = heroCurrentHp - (enemyAgility * enemyCut * 0.0002f * Time.fixedDeltaTime / 0.017f);
            }
            if (enemyCutReflect > 0)//урон от пореза отражённый противником в героя
            {
                heroCurrentHp = heroCurrentHp - (heroAgility * enemyCutReflect * 0.0002f * Time.fixedDeltaTime / 0.017f);
            }
            if (spriteNameDamage == "ag spear ag")//реген герой
            {
                float a = enemyDamage * 0.00055f * Time.fixedDeltaTime / 0.017f;
                if (heroCurrentHp >= maxHpHeroForItem)
                {
                    maxHpHeroForItem = maxHpHeroForItem + a * 1.5f;
                    HealHero = heroCurrentHp + a * 1.5f;
                }
                else
                {
                    HealHero = heroCurrentHp + a;
                }
            }
            if (spriteEnemyNameDamage == "ag spear ag")//реген противник
            {
                float b = heroDamage * 0.00055f * Time.fixedDeltaTime / 0.017f;
                if (enemyCurrentHp >= maxHpEnemyForItem)
                {
                    maxHpEnemyForItem = maxHpEnemyForItem + b * 1.5f;
                    HealEnemy = enemyCurrentHp + b * 1.5f;
                }
                else
                {
                    HealEnemy = enemyCurrentHp + b;
                }
            }
        }
        if (waiterFinish == true)
        {
            imDone = true;
            //Debug.Log("ГЕРОЙ победил");
            waiterFinish = false;
            EnemyPass();
        }
    }
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------ТИКАЮЩИЕ ПРЕДМЕТЫ
    private void Update()
    {
        CheckNegativity();//проверка на отрицательные
        CheckMaxHp();//проверка макс хп
        missingHeroHp = maxHpHeroForItem - heroCurrentHp;//недостающее хп 
        missingEnemyHp = maxHpEnemyForItem - enemyCurrentHp;
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------НАЧАЛО ФАЙТА
        if (FightCenterScript.startFightFarBlock && FightCenterScript.startFightNear)
        {
            Hero.enemyWasKilled = false;
            Enemy.enemyWasKilled = false;
            ShiftGameCanvasScript.mySetActive(false);//убираем кнопку прыжка
            ShiftGameCanvasScript.DeactivateFastBattle();
            FightCenterScript.startFightFarBlock = false;
            imDone = false;//обновляет окончание фиксапдейта
            MiniGameScript.imAvailable = true;//для какашки первая доступность
            //-------------------------------------------------------------------------------------------------------------------ЗАМЕДЛЕНИЕ
            if (spriteNameAgility == "ag horse ag" || spriteEnemyNameAgility == "ag horse ag")//замедление скорости
            {
                weHaveHorse = true;
            }
            //-------------------------------------------------------------------------------------------------------------------ЗАМЕДЛЕНИЕ
            //-------------------------------------------------------------------------------------------------------------------АНТИХИЛЫ
            if (spriteNameAgility == "hp horse ag")
            {
                antiHealHero = true;
            }
            if (spriteEnemyNameAgility == "hp horse ag")
            {
                antiHealEnemy = true;
            }
            //-------------------------------------------------------------------------------------------------------------------АНТИХИЛЫ
            if (spriteNameAgility == "hp horse hp")
            {
                heroDamage = heroDamage * 0.3f;
            }
            if (spriteEnemyNameAgility == "hp horse hp")
            {
                enemyDamage = enemyDamage * 0.3f;
            }
            //-------------------------------------------------------------------------------------------------------------------ЖЁЛТЫЕ
            //--------------------------------------------------------------------ГЕРОЙ
            switch (spriteNameHp)
            {
                case "hp shield ag"://заменяет ловкость на хп
                    float a = 0.3f;
                    float b = (1 / (1 - a)) - 1;//формула, узнать количество процентов при преобразовании так, чтобы повышение и понижение было равным,
                    //-1 в конце, чтобы от выбранной характеристики был взят лишь процент и затем он прибавиться к полному значению.
                    maxHpHeroForItem = maxHpHeroForItem + maxHpHeroForItem * b;
                    heroCurrentHp = maxHpHeroForItem + maxHpHeroForItem * b;
                    heroAgility = heroAgility - (a * heroAgility);
                    break;
                case "hp shield dmg"://замена урона на хп
                    float c = 0.3f;
                    float d = (1 / (1 - c)) - 1;
                    maxHpHeroForItem = maxHpHeroForItem + maxHpHeroForItem * d;
                    heroCurrentHp = maxHpHeroForItem + maxHpHeroForItem * d;
                    heroDamage = heroDamage - (c * heroDamage);
                    break;
            }
            switch (spriteNameAgility)
            {
                case "ag horse hp"://заменяет хп на ловкость
                    float a = 0.3f;
                    float b = (1 / (1 - a)) - 1;
                    heroAgility = heroAgility + heroAgility * b;
                    heroCurrentHp = maxHpHeroForItem - (a * maxHpHeroForItem);
                    maxHpHeroForItem = maxHpHeroForItem - (a * maxHpHeroForItem);
                    break;
                case "ag horse dmg"://замена урона на ловкость
                    float c = 0.3f;
                    float d = (1 / (1 - c)) - 1;
                    heroAgility = heroAgility + heroAgility * d;
                    heroDamage = heroDamage - (c * heroDamage);
                    break;
            }
            switch (spriteNameDamage)
            {
                case "dmg spear hp"://заменяет хп на урон
                    float a = 0.3f;
                    float b = (1 / (1 - a)) - 1;
                    heroDamage = heroDamage + heroDamage * b;
                    heroCurrentHp = maxHpHeroForItem - (a * maxHpHeroForItem);
                    maxHpHeroForItem = maxHpHeroForItem - (a * maxHpHeroForItem);
                    break;
                case "dmg spear ag"://заменяет ловкость на урон
                    float c = 0.3f;
                    float d = (1 / (1 - c)) - 1;
                    heroDamage = heroDamage + heroDamage * d;
                    heroAgility = heroAgility - (c * heroAgility);
                    break;
            }
            //--------------------------------------------------------------------ГЕРОЙ
            //--------------------------------------------------------------------ПРОТИВНИК
            switch (spriteEnemyNameHp)
            {
                case "hp shield ag"://заменяет ловкость на хп
                    float a = 0.3f;
                    float b = (1 / (1 - a)) - 1;
                    maxHpEnemyForItem = maxHpEnemyForItem + maxHpEnemyForItem * b;
                    enemyCurrentHp = maxHpEnemyForItem + maxHpEnemyForItem * b;
                    enemyAgility = enemyAgility - (a * enemyAgility);
                    break;
                case "hp shield dmg"://замена урона на хп
                    float c = 0.3f;
                    float d = (1 / (1 - c)) - 1;
                    maxHpEnemyForItem = maxHpEnemyForItem + maxHpEnemyForItem * d;
                    enemyCurrentHp = maxHpEnemyForItem + maxHpEnemyForItem * d;
                    enemyDamage = enemyDamage - (c * enemyDamage);
                    break;
            }
            switch (spriteEnemyNameAgility)
            {
                case "ag horse hp"://заменяет хп на ловкость
                    float a = 0.3f;
                    float b = (1 / (1 - a)) - 1;
                    enemyAgility = enemyAgility + enemyAgility * b;
                    enemyCurrentHp = maxHpEnemyForItem - (a * maxHpEnemyForItem);
                    maxHpEnemyForItem = maxHpEnemyForItem - (a * maxHpEnemyForItem);
                    break;
                case "ag horse dmg"://замена урона на ловкость
                    float c = 0.3f;
                    float d = (1 / (1 - c)) - 1;
                    enemyAgility = enemyAgility + enemyAgility * d;
                    enemyDamage = enemyDamage - (c * enemyDamage);
                    break;
            }
            switch (spriteEnemyNameDamage)
            {
                case "dmg spear hp"://заменяет хп на урон
                    float a = 0.3f;
                    float b = (1 / (1 - a)) - 1;
                    enemyDamage = enemyDamage + enemyDamage * b;
                    enemyCurrentHp = maxHpEnemyForItem - (a * maxHpEnemyForItem);
                    maxHpEnemyForItem = maxHpEnemyForItem - (a * maxHpEnemyForItem);
                    break;
                case "dmg spear ag"://заменяет ловкость на урон
                    float c = 0.3f;
                    float d = (1 / (1 - c)) - 1;
                    enemyDamage = enemyDamage + enemyDamage * d;
                    enemyAgility = enemyAgility - (c * enemyAgility);
                    break;
            }
            //--------------------------------------------------------------------ПРОТИВНИК
            //-------------------------------------------------------------------------------------------------------------------ЖЁЛТЫЕ
            //-------------------------------------------------------------------------------------------------------------------ГЕРОЙ
            switch (spriteNameHp)
            {
                case "dmg shield dmg":
                    heroDamage = heroDamage * 0.8f;
                    break;
                case "hp shield hp"://+ недостающее хп
                    maxHpHeroForItem = maxHpHeroForItem + (enemyAgility * 2f);
                    break;
                case "ag shield ag"://бросает нож
                    spawnedKnifeHero = Instantiate(knife, barrelHero.position, barrelHero.rotation);//записать и заспавнить ножик
                    spawnedKnifeHero.GetComponent<Rigidbody2D>().AddForce(Vector2.right * 2000f);//скорость для ножа
                    break;
            }
            //--------------------- ----------------------------------------------------------------------------------------------ГЕРОЙ
            //-------------------------------------------------------------------------------------------------------------------ПРОТИВНИК
            switch (spriteEnemyNameHp)
            {
                case "dmg shield dmg":
                    enemyDamage = enemyDamage * 0.8f;
                    break;
                case "hp shield hp"://+ недостающее хп
                    maxHpEnemyForItem = maxHpEnemyForItem + (heroAgility * 2f);
                    break;
                case "ag shield ag"://бросает нож
                    spawnedKnifeEnemy = Instantiate(knife, barrelEnemy.position, barrelEnemy.rotation);
                    spawnedKnifeEnemy.GetComponent<Rigidbody2D>().AddForce(Vector2.left * 2000f);
                    break;
            }

            //-------------------------------------------------------------------------------------------------------------------ПРОТИВНИК
            //-------------------------------------------------------------------------------------------------------------------ДОЛЖНО БЫТЬ В КОНЦЕ
            if (spriteNameHp == "dmg shield hp")//обмен хп
            {
                float c = (maxHpEnemyForItem + maxHpHeroForItem) / 2;
                maxHpHeroForItem = c;
                maxHpEnemyForItem = c;
                heroCurrentHp = c;
            }
            if (spriteEnemyNameHp == "dmg shield hp")//обмен хп
            {
                float c = (maxHpEnemyForItem + maxHpHeroForItem) / 2;
                maxHpHeroForItem = c;
                maxHpEnemyForItem = c;
                enemyCurrentHp = c;
            }
            //-------------------------------------------------------------------------------------------------------------------ДОЛЖНО БЫТЬ В КОНЦЕ
            fightEnd = true;//вход в метод "во время файта"
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------НАЧАЛО ФАЙТА
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------ВО ВРЕМЯ ФАЙТА
        if (FightCenterScript.startFightNear && fightEnd)
        {
            //--------------------------------------------------------------------------------------------------------------------ГЕРОЙ                 
            switch (spriteNameDamage)
            {
                case "ag spear hp":   //увеличивает ловкость при низком хп               
                    if (heroAgility > heroCurrentHp && forAgSpearHpHero)
                    {
                        forAgSpearHpTempHero = heroAgility * 0.35f;//записывает для предмета ловкость которую нужно прибавлять и отнимать
                        forAgSpearHpHero = false;
                        heroAgility = heroAgility + forAgSpearHpTempHero;
                    }
                    else if (heroAgility <= heroCurrentHp && !forAgSpearHpHero)
                    {
                        forAgSpearHpHero = true;
                        heroAgility = heroAgility - forAgSpearHpTempHero;

                    }
                    break;
                case "hp spear dmg"://броня
                    armorHero = heroCurrentHp * 0.07f;
                    break;
                case "hp spear hp"://увеличивает ловкость от недостающего хп
                    if (missingHeroHp != forHpSpearHpHero)//проверка для оптимизации
                    {
                        heroAgility = heroAgility + (missingHeroHp - forHpSpearHpHero) * 0.06f;
                        forHpSpearHpHero = missingHeroHp;//записываем число набранной ловкости
                    }
                    break;
            }
            if (spawnedKnifeHero != null)//нож прилетает
            {
                if (spawnedKnifeHero.transform.position.x > enemyGameObj.transform.position.x)
                {
                    Destroy(spawnedKnifeHero);
                    if (spriteEnemyNameHp == "dmg shield dmg")//при отражении ножа
                    {
                        spawnedKnifeEnemy = Instantiate(knife, barrelEnemy.position, barrelEnemy.rotation);
                        spawnedKnifeEnemy.GetComponent<Rigidbody2D>().AddForce(Vector2.left * 2000f);
                        dmgShieldDmgEnemy = false;
                    }
                    else
                    {
                        forKnifeHitedByHero = true;
                    }
                }
            }
            //-------------------------------------------------------------------------------------------------------------------ГЕРОЙ
            //-------------------------------------------------------------------------------------------------------------------ПРОТИВНИК
            switch (spriteEnemyNameDamage)
            {
                case "ag spear hp":   //увеличивает ловкость при низком хп               
                    if (enemyAgility > enemyCurrentHp && forAgSpearHpEnemy)
                    {
                        forAgSpearHpTempEnemy = enemyAgility * 0.35f;//записывает для предмета ловкость которую нужно прибавлять и отнимать
                        forAgSpearHpEnemy = false;
                        enemyAgility = enemyAgility + forAgSpearHpTempEnemy;
                    }
                    else if (enemyAgility <= enemyCurrentHp && !forAgSpearHpEnemy)
                    {
                        forAgSpearHpEnemy = true;
                        enemyAgility = enemyAgility - forAgSpearHpTempEnemy;

                    }
                    break;
                case "hp spear dmg"://броня
                    armorEnemy = enemyCurrentHp * 0.07f;
                    break;
                case "hp spear hp":
                    if (missingEnemyHp != forHpSpearHpEnemy)//увеличивает ловкость от недостающего хп
                    {
                        enemyAgility = enemyAgility + (missingEnemyHp - forHpSpearHpEnemy) * 0.06f;
                        forHpSpearHpEnemy = missingEnemyHp;
                    }
                    break;
            }
            if (spawnedKnifeEnemy != null)//нож прилетает
            {
                if (spawnedKnifeEnemy.transform.position.x < gameObject.transform.position.x)
                {
                    Destroy(spawnedKnifeEnemy);
                    if (spriteNameHp == "dmg shield dmg")//при отражении ножа
                    {
                        spawnedKnifeHero = Instantiate(knife, barrelHero.position, barrelHero.rotation);
                        spawnedKnifeHero.GetComponent<Rigidbody2D>().AddForce(Vector2.right * 2000f);
                        dmgShieldDmgHero = false;
                    }
                    else
                    {
                        forKnifeHitedByEnemy = true;
                    }
                }
            }
            //-------------------------------------------------------------------------------------------------------------------ПРОТИВНИК  
            //-------------------------------------------------------------------------------------------------------------------СМЕРТИ

            if (enemyCurrentHp <= 0)//убийство противника
            {

                waiterFinish = true;
            }
            else if (heroCurrentHp <= 0)//Смерть ГГ
            {
                SceneManager.LoadScene(0);
                //Debug.Log("ПРОТИВНИК победил");
            }
        }
        //-------------------------------------------------------------------------------------------------------------------СМЕРТИ
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------ВО ВРЕМЯ ФАЙТА 
        if (Hero.heroDown)//упал от прыжка
        {
            EnemyPassJump();
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------ВЫБРАН ПРЕДМЕТ
        if (ChooseItemsScript.iChooseMyItem)
        {
            ChooseItemsScript.iChooseMyItem = false;
            EnemyPassJump();
            if (enemyCount < 10)
            {
                myRecord.SetText("0" + enemyCount.ToString());
            }
            else
            {
                myRecord.SetText(enemyCount.ToString());
            }
            
        }
    }
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------ВЫБРАН ПРЕДМЕТ
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------СТОЛКНОВЕНИЕ
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (spriteNameDamage == "dmg spear dmg" || spriteEnemyNameDamage == "dmg spear dmg")//вероятность, что удара не произойдёт
            {
                if (dmgSpearDmgCounter == 1)
                {
                    dmgSpearDmg = true;
                    //Debug.Log("хочет сработать не удар");
                }
                else if (dmgSpearDmgCounter >= 2)
                {
                    dmgSpearDmgCounter = 0;
                }
                dmgSpearDmgCounter++;
            }
            //percentForAgility = myRandom.Next(1, 101);//Кто ударяет первым, зависит от ловкости
            //sumAgility = heroAgility + enemyAgility;
            if (!dmgSpearDmg)
            {
                if (haveToHit == 0)
                {
                    imageAgilityHero = imageAgilityHero + heroAgility;//обновляем ловкость для героя
                    imageAgilityEnemy = imageAgilityEnemy - (imageAgilityEnemySaved - enemyAgility);//накидываем набранную ловкость противнику, для актуальности
                    imageAgilityEnemySaved = enemyAgility;
                }
                else if (haveToHit == 1)
                {
                    imageAgilityEnemy = imageAgilityEnemy + enemyAgility;//обновляем ловкость для enemy
                    imageAgilityHero = imageAgilityHero - (imageAgilityHeroSaved - heroAgility);//накидываем набранную ловкость hero, для актуальности
                    imageAgilityHeroSaved = heroAgility;
                }
                else
                {
                    imageAgilityEnemy = imageAgilityEnemy - (imageAgilityEnemySaved - enemyAgility);
                    imageAgilityHero = imageAgilityHero - (imageAgilityHeroSaved - heroAgility);
                    imageAgilityEnemySaved = enemyAgility;
                    imageAgilityHeroSaved = heroAgility;
                }
                if (imageAgilityHero >= imageAgilityEnemy)
                {
                    haveToHit = 1;
                }
                else if (imageAgilityHero < imageAgilityEnemy)
                {
                    haveToHit = 0;
                }
            }

            //-------------------------------------------------------------------------------------------------------------------ДО БОЯ           
            switch (spriteNameAgility)
            {
                case "dmg horse dmg"://наносит урон при стычке
                    EnemyBitten = enemyCurrentHp - (enemyDamage * 0.12f);
                    break;
            }
            switch (spriteEnemyNameAgility)
            {
                case "dmg horse dmg"://наносит урон при стычке
                    HeroBitten = heroCurrentHp - (heroDamage * 0.12f);
                    break;
            }
            if (spriteNameHp == "dmg shield dmg" && dmgShieldDmgHero && !dmgSpearDmg)// отражает удар герой
            {
                if (haveToHit == 0 || forAgShieldDmgEnemyBitten)//или ударяет противник или срабатывает отражение противника
                {
                    dmgShieldDmgRepresentingHero = true;
                    dmgShieldDmgHero = false;
                    forAgShieldDmgEnemyBitten = false;
                    haveToHit = 3;
                    //Debug.Log("Хочет сработать отражатель героя");
                }
            }
            if (spriteEnemyNameHp == "dmg shield dmg" && dmgShieldDmgEnemy && !dmgSpearDmg)// противник отражает удар
            {
                if (haveToHit == 1 || forAgShieldDmgHeroBitten)
                {
                    dmgShieldDmgRepresentingEnemy = true;
                    dmgShieldDmgEnemy = false;
                    forAgShieldDmgHeroBitten = false;
                    haveToHit = 3;
                    //Debug.Log("Хочет сработать отражатель противникаы");
                }
            }
            //-------------------------------------------------------------------------------------------------------------------ДО БОЯ
            //-------------------------------------------------------------------------------------------------------------------ОТРАЖЕНИЕ
            //-------------------------------------------------------------ОТРАЖЕНИЕ ГЕРОЯ
            if (dmgShieldDmgRepresentingHero)
            {
                dmgShieldDmgRepresentingHero = false;

                if (spriteEnemyNameAgility == "hp horse dmg")//себя бьёт
                {
                    HeroBitten = heroCurrentHp - (heroDamage * 0.14f);
                    EnemyBitten = enemyCurrentHp - (maxHpHeroForItem * 0.07f);
                }
                if (spriteEnemyNameHp == "ag shield hp")//востанавливает здоровье до ловкости
                {
                    if (heroCurrentHp < heroAgility)
                    {
                        HealHero = heroAgility * 0.85f;
                    }
                }
                switch (spriteEnemyNameAgility)
                {
                    case "hp horse hp"://вытягивает макс хп
                        float a = missingHeroHp * 0.15f;
                        maxHpHeroForItem = maxHpHeroForItem + a;
                        HealHero = heroCurrentHp + a * 0.7f;
                        maxHpEnemyForItem = maxHpEnemyForItem - a;
                        CheckMaxHp();
                        break;
                    case "dmg horse hp"://каждый удар хилит
                        float b = heroDamage * 0.23f;
                        maxHpHeroForItem = maxHpHeroForItem + b;
                        heroCurrentHp = heroCurrentHp + b;
                        break;
                }
                EnemyBitten = enemyCurrentHp - enemyDamage;//Удар
                RandomHit(-1);
                //--------------------------------------------------------------------ПОСЛЕ УДАРА
                if (spriteEnemyNameHp == "dmg shield ag")//крит
                {
                    EnemyBitten = enemyCurrentHp - (enemyDamage * 1.5f);
                    heroDamage = heroDamage * 0.5f;
                }
                //--------------------------------------------------------------------ПОСЛЕ УДАРА
            }
            //-------------------------------------------------------------ОТРАЖЕНИЕ ГЕРОЯ
            //-------------------------------------------------------------ОТРАЖЕНИЕ ПРОТИВНИКА
            else if (dmgShieldDmgRepresentingEnemy)
            {
                dmgShieldDmgRepresentingEnemy = false;
                if (spriteNameAgility == "hp horse dmg")//себя бьёт
                {
                    EnemyBitten = enemyCurrentHp - (enemyDamage * 0.14f);
                    HeroBitten = heroCurrentHp - (maxHpEnemyForItem * 0.07f);
                }
                switch (spriteNameHp)
                {
                    case "ag shield hp":
                        if (enemyCurrentHp < enemyAgility)//востанавливает здоровье до ловкости
                        {
                            HealEnemy = enemyAgility * 0.85f;
                        }
                        break;
                }
                switch (spriteNameAgility)
                {
                    case "hp horse hp"://вытягивает макс хп
                        float a = missingEnemyHp * 0.15f;
                        maxHpEnemyForItem = maxHpEnemyForItem + a;
                        HealEnemy = enemyCurrentHp + a * 0.7f;
                        maxHpHeroForItem = maxHpHeroForItem - a;
                        CheckMaxHp();
                        break;
                    case "dmg horse hp"://каждый удар хилит
                        float b = enemyDamage * 0.23f;
                        maxHpEnemyForItem = maxHpEnemyForItem + b;
                        enemyCurrentHp = enemyCurrentHp + b;
                        break;
                }
                HeroBitten = heroCurrentHp - heroDamage;//Удары
                RandomHit(1);

                //--------------------------------------------------------------------ПОСЛЕ УДАРА
                if (spriteEnemyNameHp == "dmg shield ag")//крит
                {
                    HeroBitten = heroCurrentHp - (heroDamage * 1.5f);
                    enemyDamage = enemyDamage * 0.5f;
                }
                //--------------------------------------------------------------------ПОСЛЕ УДАРА
            }
            //-------------------------------------------------------------ОТРАЖЕНИЕ ПРОТИВНИКА
            //-------------------------------------------------------------------------------------------------------------------ОТРАЖЕНИЕ
            //-------------------------------------------------------------------------------------------------------------------НЕТ УДАРА
            else if (dmgSpearDmg)
            {
                //Debug.Log("Nobody deals");
                dmgSpearDmg = false;
            }
            //-------------------------------------------------------------------------------------------------------------------НЕТ УДАРА
            //-------------------------------------------------------------------------------------------------------------------ГГ БЬЁТ
            else if ((haveToHit == 1 || (forAgShieldDmgHeroBitten)) && (!forAgShieldDmgEnemyBitten))//мы бьём
            {
                //Debug.Log("Ударил герой");
                forAgShieldDmgHeroBitten = false;//совершили превращение промаха в удар

                if (spriteNameAgility == "hp horse dmg")//себя бьёт
                {
                    HeroBitten = heroCurrentHp - (heroDamage * 0.14f);
                    EnemyBitten = enemyCurrentHp - (maxHpHeroForItem * 0.07f);
                }
                if (spriteNameHp == "ag shield hp")//востанавливает здоровье до ловкости
                {
                    if (heroCurrentHp < heroAgility)
                    {
                        HealHero = heroAgility * 0.85f;
                    }
                }
                switch (spriteNameAgility)
                {
                    case "hp horse hp"://вытягивает макс хп
                        float a = missingHeroHp * 0.15f;
                        maxHpHeroForItem = maxHpHeroForItem + a;
                        HealHero = heroCurrentHp + a * 0.7f;
                        maxHpEnemyForItem = maxHpEnemyForItem - a;
                        CheckMaxHp();
                        break;
                    case "dmg horse hp"://каждый удар хилит
                        float b = heroDamage * 0.23f;
                        maxHpHeroForItem = maxHpHeroForItem + b;
                        heroCurrentHp = heroCurrentHp + b;
                        break;
                }
                EnemyBitten = enemyCurrentHp - heroDamage;//Удар
                RandomHit(-1);
                //--------------------------------------------------------------------ПОСЛЕ УДАРА
                if (spriteNameHp == "dmg shield ag" && forDmgShieldAgHero)//крит
                {
                    EnemyBitten = enemyCurrentHp - (heroDamage * 1.5f);
                    heroDamage = heroDamage * 0.5f;
                    forDmgShieldAgHero = false;
                }
                if (spriteEnemyNameAgility == "dmg horse ag")//увеличение урона от промахов
                {
                    forDmgHorseAgEnemy = forDmgHorseAgEnemy + (enemyDamage * 0.24f);
                    enemyDamage = enemyDamage + (enemyDamage * 0.24f);
                }
                if (spriteNameAgility == "dmg horse ag")
                {
                    heroDamage = heroDamage - forDmgHorseAgHero;
                    forDmgHorseAgHero = 0f;
                }
                if (spriteEnemyNameDamage == "hp spear ag" && forHpSpearAgEnemy) //отхил от первого промаха
                {
                    float a = (maxHpEnemyForItem - enemyAgility) * 0.3f;
                    HealHero = heroCurrentHp + a;
                    HealEnemy = enemyCurrentHp + a;
                    forHpSpearAgEnemy = false;
                }
                if (Hero.chosenCharacter == 3)
                {
                    bonusDamage = bonusDamage + 0.005f;//бонусный урон: 1 = +0%, каждый удар + 1%
                }
                //--------------------------------------------------------------------ПОСЛЕ УДАРА
                //-------------------------------------------------------------------------------------------------------------------ГГ БЬЁТ
            }
            //-------------------------------------------------------------------------------------------------------------------ПРОТИВНИК БЬЁТ
            else//нас бьют
            {
                //Debug.Log("Ударил противник");
                forAgShieldDmgEnemyBitten = false;//совершили превращение промаха в удар

                if (spriteEnemyNameAgility == "hp horse dmg")//себя бьёт
                {
                    EnemyBitten = enemyCurrentHp - (enemyDamage * 0.14f);
                    HeroBitten = heroCurrentHp - (maxHpEnemyForItem * 0.07f);
                }
                switch (spriteEnemyNameHp)
                {
                    case "ag shield hp":
                        if (enemyCurrentHp < enemyAgility)//востанавливает здоровье до ловкости
                        {
                            HealEnemy = enemyAgility * 0.85f;
                        }
                        break;
                }
                switch (spriteEnemyNameAgility)
                {
                    case "hp horse hp"://вытягивает макс хп
                        float a = missingEnemyHp * 0.15f;
                        maxHpEnemyForItem = maxHpEnemyForItem + a;
                        HealEnemy = enemyCurrentHp + a * 0.7f;
                        maxHpHeroForItem = maxHpHeroForItem - a;
                        CheckMaxHp();
                        break;
                    case "dmg horse hp"://каждый удар хилит
                        float b = enemyDamage * 0.23f;
                        maxHpEnemyForItem = maxHpEnemyForItem + b;
                        enemyCurrentHp = enemyCurrentHp + b;
                        break;
                }
                HeroBitten = heroCurrentHp - enemyDamage;//Удары
                RandomHit(1);
                //--------------------------------------------------------------------ПОСЛЕ УДАРА
                if (spriteEnemyNameHp == "dmg shield ag" && forDmgShieldAgEnemy)//крит
                {
                    HeroBitten = heroCurrentHp - (enemyDamage * 1.5f);
                    enemyDamage = enemyDamage * 0.5f;
                    forDmgShieldAgEnemy = false;
                }
                if (spriteNameAgility == "dmg horse ag")
                {
                    forDmgHorseAgHero = forDmgHorseAgHero + (heroDamage * 0.24f);//от промахов увеличиваеться урон
                    heroDamage = heroDamage + (heroDamage * 0.24f);
                }
                if (spriteEnemyNameAgility == "dmg horse ag")
                {
                    enemyDamage = enemyDamage - forDmgHorseAgEnemy;//обновляет урон от промахов
                    forDmgHorseAgEnemy = 0f;
                }
                if (spriteNameDamage == "hp spear ag" && forHpSpearAgHero)//отхил от мисса
                {
                    float a = (maxHpHeroForItem - heroAgility) * 0.3f;
                    HealHero = heroCurrentHp + a;
                    HealEnemy = enemyCurrentHp + a;
                    forHpSpearAgHero = false;
                }
                //--------------------------------------------------------------------ПОСЛЕ УДАРА
            }
            //-------------------------------------------------------------------------------------------------------------------ПРОТИВНИК БЬЁТ
        }
    }
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------СТОЛКНОВЕНИЕ
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------МОИ ФУНКЦИИ
    private void EnemyPass()
    {
        heroScript.StopSliding();
        soundVictory.Play();
        Hero.addToAcceleration = Enemy.addToAcceleration = 2.5f;
        Hero.startMoveSpeed = Enemy.startMoveSpeed = 900;
        MiniGameScript.imAvailable = false;//остановка какашки, должно быть до обновления характеристик персонажей
        heroCurrentHp = startHeroHp;//Востановление значений после боя
        heroDamage = startHeroDamage;
        heroAgility = startHeroAgility;
        maxHpHeroForItem = heroCurrentHp;
        forHpSpearHpHero = 0;
        forHpSpearHpEnemy = 0;
        saveEnemyHp = startEnemyHp;//сохранение характеристик для кнопок
        saveEnemyDamage = startEnemyDamage;
        saveEnemyAgility = startEnemyAgility;
        ChooseItemsScript.decipher(SkillsScript.ChosenSpriteDamage, buttonDamage);//Из выбранного спрайта записывает картинку в кнопки
        ChooseItemsScript.decipher(SkillsScript.ChosenSpriteHp, buttonHp);
        ChooseItemsScript.decipher(SkillsScript.ChosenSpriteAgility, buttonAgility);
        canvas.SetActive(true);//показывет меню выбора снаряжения      
        ShiftGameCanvasScript.mySetActive(true);//врубаем кнопку прыжка, должна быть до бек энеми
        ShiftGameCanvasScript.ActivateFastBattle();
        desriptionItems.DesEnemyButtonFunc();//убирает описание врага
        Time.timeScale = 0f;
        if (PlayerPrefs.GetInt("Record") < enemyCount + 1)
            {
                PlayerPrefs.SetInt("Record", enemyCount + 1);
            }
        fightEnd = false;
        antiHealEnemy = false;
        antiHealHero = false;
        forKnifeHitedByHero = false;
        forKnifeHitedByEnemy = false;
        heroCut = 0;//порез сбрасываеться после кила
        enemyCut = 0;
        dmgSpearDmg = false;
        dmgShieldDmgHero = true;
        dmgShieldDmgEnemy = true;
        forAgSpearHpHero = true;
        forAgSpearHpEnemy = true;
        forDmgShieldAgHero = true;
        forDmgShieldAgEnemy = true;
        forDmgHorseAgEnemy = 0f;
        forDmgHorseAgHero = 0f;
        armorEnemy = 0f;
        armorHero = 0f;
        forHpSpearAgEnemy = true;
        forHpSpearAgHero = true;
        dmgSpearDmgCounter = 0;
        weHaveHorse = false;
        timerForItem = 0f;
        imageAgilityHeroSaved = 0f;
        imageAgilityEnemySaved = 0f;
        imageAgilityHero = 0f;//для мнимой ловкости
        imageAgilityEnemy = 0f;
        haveToHit = 3;

        waiterFinish = false;
        Hero.reversedAccelaration = 4;//сброс значения до умолчания (ускорение в обратную стророну)
        Hero.enemyWasKilled = true;
        Hero.enemyWasKilled2 = true;
        Enemy.enemyWasKilled = true;
        Enemy.enemyWasKilled2 = true;
        FightCenterScript.startFightNear = false;//возвращаем камеру
        fightCenberScript.ShowHeroOnce();//показать героя раз 

    }
    private void EnemyPassJump()
    {
        skillscript.NewItemsForEnemy();
        SpriteNamer();//записывает в переменную название спрайта
        enemyCount = enemyCount + 1;
        increaseStepLevel = increaseStepLevel + 0.05f;
        stepLevel = stepLevel + (stepLevel * 0.01f * increaseStepLevel); 
        newStatsForEnemy();
        landscape.ShiftLocation();//до бек энеми 
        landscape.newLocation(420);// и смещения героя
        enemyGameObj.GetComponent<Transform>().position = new Vector2(400f, enemyGameObj.transform.position.y);
        gameObject.GetComponent<Transform>().position = new Vector2(-400f, enemyGameObj.transform.position.y);
        ShiftGameCanvasScript.BackEnemy();//интерфейс энеми ставиться на место
        flagToContinue = true;//Для поворота
        counterOfFlagToContinueEnemy = true;
        counterOfFlagToContinueHero = true;
        Hero.heroDown = false;//войти в метод енеми пас джамп 1 раз
        if (Landscape.rainCount < 25)
        {
            StartCoroutine(landscape.AddRainCoroutine());//добавить дождя
        }
    }
    //-----------------------------------------------------------------------------------------------------------------------------------------------------------------МОИ ФУНКЦИИ
    private void CheckNegativity()
    {
        if (heroCurrentHp < 0)//проверка, чтобы не было отрицательных
        {
            heroCurrentHp = 0;
        }
        if (enemyCurrentHp < 0)
        {
            enemyCurrentHp = 0;
        }
        if (heroDamage < 0)
        {
            heroDamage = 0;
        }
        if (enemyDamage < 0)
        {
            enemyDamage = 0;
        }
        if (heroAgility < 0)
        {
            heroAgility = 0;
        }
        if (enemyAgility < 0)
        {
            enemyAgility = 0;
        }
    }
    private void CheckMaxHp()
    {
        if (heroCurrentHp > maxHpHeroForItem)
        {
            heroCurrentHp = maxHpHeroForItem;
        }
        if (enemyCurrentHp > maxHpEnemyForItem)
        {
            enemyCurrentHp = maxHpEnemyForItem;
        }
    }
    public void SpriteNamer()
    {
        spriteNameHp = heroHpButton.image.sprite.name.ToString();//записывает в переменную название спрайта
        spriteNameDamage = heroDamageButton.image.sprite.name.ToString();
        spriteNameAgility = heroAgilityButton.image.sprite.name.ToString();
        spriteEnemyNameHp = enemyHpButton.image.sprite.name.ToString();
        spriteEnemyNameDamage = enemyDamageButton.image.sprite.name.ToString();
        spriteEnemyNameAgility = enemyAgilityButton.image.sprite.name.ToString();
    }
    void newStatsForEnemy()
    {
        float swingLevel = 0;
        if (ChooseItemsScript.heroHaveThree)
        {
            swingLevel = stepLevel * 0.5f;
        }
        else
        {
            swingLevel = stepLevel * 0.25f;
        }
        int tempChooseItemToRaise = myRandom.Next(0, 6);
        if (tempChooseItemToRaise == 0)
        {
            enemyCurrentHp = (stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f)) + swingLevel) * cHpFactor;
            enemyDamage = stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f));
            enemyAgility = stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f)) - swingLevel;
        }
        else if (tempChooseItemToRaise == 1)
        {
            enemyCurrentHp = (stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f))) * cHpFactor;
            enemyDamage = stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f)) + swingLevel;
            enemyAgility = stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f)) - swingLevel;
        }
        else if (tempChooseItemToRaise == 2)
        {
            enemyCurrentHp = (stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f))) * cHpFactor;
            enemyDamage = stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f)) - swingLevel;
            enemyAgility = stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f)) + swingLevel;
        }
        else if (tempChooseItemToRaise == 3)
        {
            enemyCurrentHp = (stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f)) - swingLevel) * cHpFactor;
            enemyDamage = stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f));
            enemyAgility = stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f)) + swingLevel;
        }
        else if (tempChooseItemToRaise == 4)
        {
            enemyCurrentHp = (stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f)) + swingLevel) * cHpFactor;
            enemyDamage = stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f)) - swingLevel;
            enemyAgility = stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f));
        }
        else if (tempChooseItemToRaise == 5)
        {
            enemyCurrentHp = (stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f)) - swingLevel) * cHpFactor;
            enemyDamage = stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f)) + swingLevel;
            enemyAgility = stepLevel + (swingLevel * UnityEngine.Random.Range(-0.5f, 0.5f));
        }
        startEnemyHp = enemyCurrentHp;
        startEnemyDamage = enemyDamage;
        startEnemyAgility = enemyAgility;
        maxHpEnemyForItem = enemyCurrentHp;
    }
    void RandomHit(int side)
    {
        soundHit.volume = UnityEngine.Random.Range(0.4f, 0.6f);
        soundHit.Play();
        Vector3 tempScale = hitObj.transform.localScale;
        tempScale.x = side;
        hitObj.transform.localScale = tempScale;
        int randomHit = myRandom.Next(0, 3);
        if (randomHit == 0)
        {
            animatorHitObj.Play("hit1");
        }
        else if (randomHit == 1)
        {
            animatorHitObj.Play("hit2");
        }
        else if (randomHit == 2)
        {
            animatorHitObj.Play("hit3");
        }
    }
}
