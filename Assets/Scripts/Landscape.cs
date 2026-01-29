using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Landscape : MonoBehaviour
{
    //-------------------------------------------------------------------------------------------------------------------------------------------------------ПОЛЯ ЮНИТИ
    [SerializeField] GameObject simpleTree;
    [SerializeField] GameObject middleTree;
    [SerializeField] GameObject wreath;
    [SerializeField] GameObject bigTree;
    [SerializeField] GameObject sakura;
    [SerializeField] GameObject doubleTree;
    [SerializeField] GameObject smallWillow;
    [SerializeField] GameObject bigWillow;
    [SerializeField] GameObject sawmill;
    [SerializeField] GameObject barn;
    [SerializeField] GameObject fence;
    [SerializeField] GameObject barrack;
    [SerializeField] GameObject sharpTower;
    [SerializeField] GameObject shiftedSakura;
    [SerializeField] GameObject flatTower;
    [SerializeField] GameObject evilCastle;
    [SerializeField] GameObject kindCastle;
    [SerializeField] GameObject tinyHouse;
    [SerializeField] GameObject house3;
    [SerializeField] GameObject smallHouse;
    [SerializeField] GameObject cactus;
    [SerializeField] GameObject bigHouse;
    [SerializeField] GameObject slope1;
    [SerializeField] GameObject slope2;
    [SerializeField] GameObject slope3;
    [SerializeField] GameObject barrel;
    [SerializeField] GameObject bridge;
    [SerializeField] GameObject factory;
    [SerializeField] GameObject houseBarn;
    [SerializeField] GameObject richHouse;
    [SerializeField] GameObject richCastle;
    [SerializeField] GameObject tent;
    [SerializeField] GameObject grass1;
    [SerializeField] GameObject grass2;
    [SerializeField] GameObject well;
    [SerializeField] GameObject heroGameObj;
    [SerializeField] GameObject enemyGameObj;
    [SerializeField] GameObject rainSprite;//спрайт дождинки
    [SerializeField] GameObject cameraHero;
    [SerializeField] GameObject cameraEnemy;
    [SerializeField] GameObject lightRain;
    [SerializeField] GameObject heavyRain;


    //-------------------------------------------------------------------------------------------------------------------------------------------------------ПОЛЯ ЮНИТИ

    static GameObject landscapeUi;
    static GameObject landscapeUi2;
    static public List<GameObject> allObjects;
    static public List<GameObject> rain;
    static public List<float> rainEuler;
    static List<int> randomTempListType;//запоминает рандомные числа, которые были приняты для объектов
    static List<int> randomList;//соотношения шанса
    static int result;//результат работы randomList
    static float startPosition;
    static float tempDistance;
    static System.Random myRandom;
    static float heroTransformPosition;
    static int targetTime;
    static Quaternion rotationTransform;
    static List<int> tempRandomList;//рандомные значения внутри типа
    public static int rainCount;
    AudioSource lightRainAudioSource;
    AudioSource heavyRainAudioSource;


    void Start()
    {
        myRandom = new System.Random();
        tempRandomList = new List<int>();
        rotationTransform = simpleTree.GetComponent<Transform>().rotation;
        allObjects = new List<GameObject>();
        rain = new List<GameObject>();
        rainEuler = new List<float>();
        randomTempListType = new List<int>();
        lightRainAudioSource = lightRain.GetComponent<AudioSource>();
        heavyRainAudioSource = heavyRain.GetComponent<AudioSource>();
        startPosition = -420;
        tempDistance = 0;
        rainCount = 0;
        randomList = new List<int>()//проставляем соотношение случайностей
        {
              1//Дома
            , 1//Производство
            , 1//Сарай
            , 1//Военные
            , 1//Замки
            , 1//Деревья
            , 1//Пустыри
            , 1//Забор
            , 1//Вбросы
        };
        StartCoroutine(NewLocationExpand());

        StartCoroutine(AddRainCoroutine5Times());
    }
    public IEnumerator NewLocationExpand()
    {
        newLocation(80);
        yield return new WaitForSeconds(0.6f);
        newLocation(180);
        yield return new WaitForSeconds(0.6f);
        newLocation(315);
        yield return new WaitForSeconds(0.6f);
        newLocation(420);
    }
    public IEnumerator AddRainCoroutine()
    {
        rainCount = rainCount + 1;
        yield return new WaitForSeconds(1);
        AddRain();
        yield return new WaitForSeconds(1);
        AddRain();
        yield return new WaitForSeconds(1);
        AddRain();
        yield return new WaitForSeconds(1);
        AddRain();
    }
    public IEnumerator AddRainCoroutine5Times()
    {
        for (int i = 0; i < 5; i++)//дождик вызывается в начале сцены 5 раз
        {
            rainCount = rainCount + 1;
            yield return new WaitForSeconds(0.7f);
            AddRain();
            yield return new WaitForSeconds(0.7f);
            AddRain();
            yield return new WaitForSeconds(0.7f);
            AddRain();
            yield return new WaitForSeconds(0.7f);
            AddRain();
        }
    }
    int aFixedUpdate = 0;
    private void FixedUpdate()
    {
        aFixedUpdate++;
        if (aFixedUpdate == 3)
        {
            aFixedUpdate = 0;
            MoveRain();
        }
    }
    public void newLocation(int _maxDistanceForProcedural)
    {
        //-------------------------------------------------------------------------------------------------------------------------------------------------------ЛОГИКА МЕСТНОСТИ
        for (int i = randomTempListType.Count; startPosition < _maxDistanceForProcedural; i++)
        {

            if (randomTempListType.Count > 1)
            {
                if (randomTempListType[i - 1] == 0)//Дома
                {
                    randomList.Clear();
                    randomList.AddRange(new[]
                    {
              80//Дома
            , 20//Производство
            , 10//Сарай
            , 5//Военные
            , 0//Замки
            , 5//Деревья
            , 11//Пустыри
            , 5//Забор
            , 5//Вбросы
                    });
                }
                else if (randomTempListType[i - 1] == 1)//Производство
                {
                    randomList.Clear();
                    randomList.AddRange(new[]
                    {
              25//Дома
            , 60//Производство
            , 15//Сарай
            , 10//Военные
            , 0//Замки
            , 1//Деревья
            , 16//Пустыри
            , 1//Забор
            , 5//Вбросы
                    });
                }
                else if (randomTempListType[i - 1] == 2)//Сарай
                {
                    randomList.Clear();
                    randomList.AddRange(new[]
                    {
              1//Дома
            , 1//Производство
            , 0//Сарай
            , 1//Военные
            , 0//Замки
            , 1//Деревья
            , 3//Пустыри
            , 50//Забор
            , 1//Вбросы
                    });
                }
                else if (randomTempListType[i - 1] == 3)//Военные
                {
                    randomList.Clear();
                    randomList.AddRange(new[]
                    {
              1//Дома
            , 1//Производство
            , 1//Сарай
            , 7//Военные
            , 1//Замки
            , 1//Деревья
            , 17//Пустыри
            , 0//Забор
            , 1//Вбросы
                    });
                }
                else if (randomTempListType[i - 1] == 4)//Замки
                {
                    randomList.Clear();
                    randomList.AddRange(new[]
                    {
              0//Дома
            , 0//Производство
            , 0//Сарай
            , 1//Военные
            , 0//Замки
            , 0//Деревья
            , 11//Пустыри
            , 0//Забор
            , 0//Вбросы
                    });
                }
                else if (randomTempListType[i - 1] == 5)//Деревья
                {
                    randomList.Clear();
                    randomList.AddRange(new[]
                    {
              1//Дома
            , 1//Производство
            , 0//Сарай
            , 5//Военные
            , 0//Замки
            , 200//Деревья
            , 40//Пустыри
            , 0//Забор
            , 5//Вбросы
                    });
                }
                else if (randomTempListType[i - 1] == 6)//Пустыри
                {
                    randomList.Clear();
                    randomList.AddRange(new[]
                    {
              5//Дома
            , 3//Производство
            , 2//Сарай
            , 2//Военные
            , 1//Замки
            , 35//Деревья
            , 131//Пустыри
            , 0//Забор
            , 6//Вбросы
                    });
                }
                else if (randomTempListType[i - 1] == 7)//Забор
                {
                    randomList.Clear();
                    randomList.AddRange(new[]
                    {
              2//Дома
            , 0//Производство
            , 2//Сарай
            , 0//Военные
            , 0//Замки
            , 0//Деревья
            , 10//Пустыри
            , 95//Забор
            , 0//Вбросы
                    });
                }
                else if (randomTempListType[i - 1] == 8)//Вбросы
                {
                    randomList.Clear();
                    randomList.AddRange(new[]
                    {
              1//Дома
            , 1//Производство
            , 0//Сарай
            , 1//Военные
            , 0//Замки
            , 1//Деревья
            , 5//Пустыри
            , 0//Забор
            , 1//Вбросы
                    });
                }

            }



            //-------------------------------------------------------------------------------------------------------------------------------------------------------ЛОГИКА МЕСТНОСТИ
            //-------------------------------------------------------------------------------------------------------------------------------------------------------СОЗДАНИЕ ОБЪЕКТОВ
            myRandomScript.RandomFunc(ref randomList, ref result);//вписываем соотношение, получаем в result результат
            randomTempListType.Add(result);
            //----------------------------------------------------------------------------------------------------------ДОМА
            //-------------------------------------------------------------НАСТРОЙКИ
            if (result == 0)
            {
                if (randomTempListType.Count > 1 && randomTempListType[randomTempListType.Count - 2] != 0)
                {
                    tempRandomList.Clear();
                }
                if (tempRandomList.Count >= 2)
                {
                    tempRandomList.Add(RandomWithoutTwoNumbers(tempRandomList[tempRandomList.Count - 2], tempRandomList[tempRandomList.Count - 1], 5));
                }
                else if (tempRandomList.Count == 1)
                {
                    tempRandomList.Add(RandomWithoutTwoNumbers(tempRandomList[tempRandomList.Count - 1], 5));
                }
                else
                {
                    tempRandomList.Add(myRandom.Next(0, 5));
                }
                //-------------------------------------------------------------НАСТРОЙКИ
                //-------------------------------------------------------------СОЗДАНИЕ
                if (tempRandomList[tempRandomList.Count - 1] == 0)
                {
                    startPosition = startPosition + 0.8f + tempDistance;//расстояние после предыдущего объекта
                    tempDistance = 0.8f;
                    allObjects.Add(Instantiate(house3, new Vector2(startPosition, house3.transform.position.y), rotationTransform));
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 1)
                {
                    startPosition = startPosition + 1.3f + tempDistance;
                    tempDistance = 1.3f;
                    allObjects.Add(Instantiate(richHouse, new Vector2(startPosition, richHouse.transform.position.y), rotationTransform));
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 2)
                {
                    startPosition = startPosition + 0.85f + tempDistance;
                    tempDistance = 0.85f;
                    allObjects.Add(Instantiate(houseBarn, new Vector2(startPosition, houseBarn.transform.position.y), rotationTransform));
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 3)
                {
                    startPosition = startPosition + 0.75f + tempDistance;
                    tempDistance = 0.75f;
                    allObjects.Add(Instantiate(smallHouse, new Vector2(startPosition, smallHouse.transform.position.y), rotationTransform));
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 4)
                {
                    startPosition = startPosition + 0.45f + tempDistance;
                    tempDistance = 0.45f;
                    allObjects.Add(Instantiate(bigHouse, new Vector2(startPosition, bigHouse.transform.position.y), rotationTransform));
                }
            }
            //-------------------------------------------------------------СОЗДАНИЕ
            //----------------------------------------------------------------------------------------------------------ДОМА
            //----------------------------------------------------------------------------------------------------------ПРОИЗВОДСТВЕННЫЕ
            //-------------------------------------------------------------НАСТРОЙКИ
            else if (result == 1)
            {
                if (randomTempListType.Count > 1 && randomTempListType[randomTempListType.Count - 2] != 1)
                {
                    tempRandomList.Clear();
                }
                if (tempRandomList.Count >= 2)
                {
                    tempRandomList.Add(RandomWithoutTwoNumbers(tempRandomList[tempRandomList.Count - 2], tempRandomList[tempRandomList.Count - 1], 3));
                }
                else if (tempRandomList.Count == 1)
                {
                    tempRandomList.Add(RandomWithoutTwoNumbers(tempRandomList[tempRandomList.Count - 1], 3));
                }
                else
                {
                    tempRandomList.Add(myRandom.Next(0, 3));
                }
                //-------------------------------------------------------------НАСТРОЙКИ
                //-------------------------------------------------------------СОЗДАНИЕ
                if (tempRandomList[tempRandomList.Count - 1] == 0)
                {
                    startPosition = startPosition + 1.2f + tempDistance;
                    tempDistance = 1.2f;
                    allObjects.Add(Instantiate(sawmill, new Vector2(startPosition, sawmill.transform.position.y), rotationTransform));
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 1)
                {
                    startPosition = startPosition + 1.2f + tempDistance;
                    tempDistance = 1.2f;
                    allObjects.Add(Instantiate(factory, new Vector2(startPosition, factory.transform.position.y), rotationTransform));
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 2)
                {
                    startPosition = startPosition + 1.6f + tempDistance;
                    tempDistance = 1.6f;
                    allObjects.Add(Instantiate(barrel, new Vector2(startPosition, barrel.transform.position.y), rotationTransform));
                }
            }
            //-------------------------------------------------------------СОЗДАНИЕ
            //----------------------------------------------------------------------------------------------------------ПРОИЗВОДСТВЕННЫЕ
            //----------------------------------------------------------------------------------------------------------САРАЙ
            else if (result == 2)
            {
                startPosition = startPosition + 0.9f + tempDistance;
                tempDistance = 0.9f;
                allObjects.Add(Instantiate(barn, new Vector2(startPosition, barn.transform.position.y), rotationTransform));
            }
            //----------------------------------------------------------------------------------------------------------САРАЙ
            //----------------------------------------------------------------------------------------------------------ВОЕННЫЕ
            //-------------------------------------------------------------НАСТРОЙКИ
            if (result == 3)
            {
                if (randomTempListType.Count > 1 && randomTempListType[randomTempListType.Count - 2] != 3)
                {
                    tempRandomList.Clear();
                }
                if (tempRandomList.Count >= 2)
                {
                    tempRandomList.Add(RandomWithoutTwoNumbers(tempRandomList[tempRandomList.Count - 2], tempRandomList[tempRandomList.Count - 1], 4));
                }
                else if (tempRandomList.Count == 1)
                {
                    tempRandomList.Add(RandomWithoutTwoNumbers(tempRandomList[tempRandomList.Count - 1], 4));
                }
                else
                {
                    tempRandomList.Add(myRandom.Next(0, 4));
                }
                //-------------------------------------------------------------НАСТРОЙКИ
                //-------------------------------------------------------------СОЗДАНИЕ
                if (tempRandomList[tempRandomList.Count - 1] == 0)
                {
                    startPosition = startPosition + 1.75f + tempDistance;
                    tempDistance = 1.75f;
                    allObjects.Add(Instantiate(barrack, new Vector2(startPosition, barrack.transform.position.y), rotationTransform));
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 1)
                {
                    startPosition = startPosition + 1.35f + tempDistance;
                    tempDistance = 1.35f;
                    allObjects.Add(Instantiate(flatTower, new Vector2(startPosition, flatTower.transform.position.y), rotationTransform));
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 2)
                {
                    startPosition = startPosition + 0.85f + tempDistance;
                    tempDistance = 0.85f;
                    allObjects.Add(Instantiate(tent, new Vector2(startPosition, tent.transform.position.y), rotationTransform));
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 3)
                {
                    startPosition = startPosition + 0.9f + tempDistance;
                    tempDistance = 0.9f;
                    allObjects.Add(Instantiate(sharpTower, new Vector2(startPosition, sharpTower.transform.position.y), rotationTransform));
                }
            }
            //-------------------------------------------------------------СОЗДАНИЕ
            //----------------------------------------------------------------------------------------------------------ВОЕННЫЕ
            //----------------------------------------------------------------------------------------------------------ЗАМКИ
            //-------------------------------------------------------------НАСТРОЙКИ
            else if (result == 4)
            {
                if (randomTempListType.Count > 1 && randomTempListType[randomTempListType.Count - 2] != 4)
                {
                    tempRandomList.Clear();
                }
                if (tempRandomList.Count >= 2)
                {
                    tempRandomList.Add(RandomWithoutTwoNumbers(tempRandomList[tempRandomList.Count - 2], tempRandomList[tempRandomList.Count - 1], 3));
                }
                else if (tempRandomList.Count == 1)
                {
                    tempRandomList.Add(RandomWithoutTwoNumbers(tempRandomList[tempRandomList.Count - 1], 3));
                }
                else
                {
                    tempRandomList.Add(myRandom.Next(0, 3));
                }
                //-------------------------------------------------------------НАСТРОЙКИ
                //-------------------------------------------------------------СОЗДАНИЕ
                if (tempRandomList[tempRandomList.Count - 1] == 0)
                {
                    startPosition = startPosition + 2f + tempDistance;
                    tempDistance = 2f;
                    allObjects.Add(Instantiate(evilCastle, new Vector2(startPosition, evilCastle.transform.position.y), rotationTransform));
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 1)
                {
                    startPosition = startPosition + 1.7f + tempDistance;
                    tempDistance = 1.7f;
                    allObjects.Add(Instantiate(kindCastle, new Vector2(startPosition, kindCastle.transform.position.y), rotationTransform));
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 2)
                {
                    startPosition = startPosition + 3f + tempDistance;
                    tempDistance = 3f;
                    allObjects.Add(Instantiate(richCastle, new Vector2(startPosition, richCastle.transform.position.y), rotationTransform));
                }
            }
            //-------------------------------------------------------------СОЗДАНИЕ
            //----------------------------------------------------------------------------------------------------------ЗАМКИ
            //----------------------------------------------------------------------------------------------------------ДЕРЕВЬЯ
            //-------------------------------------------------------------НАСТРОЙКИ
            else if (result == 5)
            {
                if (randomTempListType.Count > 1 && randomTempListType[randomTempListType.Count - 2] != 5)
                {
                    tempRandomList.Clear();
                }
                if (tempRandomList.Count >= 2)
                {
                    tempRandomList.Add(RandomWithoutTwoNumbers(tempRandomList[tempRandomList.Count - 2], tempRandomList[tempRandomList.Count - 1], 12));
                }
                else if (tempRandomList.Count == 1)
                {
                    tempRandomList.Add(RandomWithoutTwoNumbers(tempRandomList[tempRandomList.Count - 1], 12));
                }
                else
                {
                    tempRandomList.Add(myRandom.Next(0, 12));
                }
                //-------------------------------------------------------------НАСТРОЙКИ
                //-------------------------------------------------------------СОЗДАНИЕ
                if (tempRandomList[tempRandomList.Count - 1] == 0)
                {
                    startPosition = startPosition + 0.5f + tempDistance;
                    tempDistance = 0.5f;
                    allObjects.Add(Instantiate(bigWillow, new Vector2(startPosition, bigWillow.transform.position.y), rotationTransform));
                    allObjects[allObjects.Count - 1].GetComponent<Animator>().speed = UnityEngine.Random.Range(0.5f, 1f);
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 1)
                {
                    startPosition = startPosition + 0.45f + tempDistance;
                    tempDistance = 0.45f;
                    allObjects.Add(Instantiate(sakura, new Vector2(startPosition, sakura.transform.position.y), rotationTransform));
                    allObjects[allObjects.Count - 1].GetComponent<Animator>().speed = UnityEngine.Random.Range(0.5f, 1f);
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 2)
                {
                    startPosition = startPosition + 0.2f + tempDistance;
                    tempDistance = 0.2f;
                    allObjects.Add(Instantiate(simpleTree, new Vector2(startPosition, simpleTree.transform.position.y), rotationTransform));
                    allObjects[allObjects.Count - 1].GetComponent<Animator>().speed = UnityEngine.Random.Range(0.5f, 1f);
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 3)
                {
                    startPosition = startPosition + 0.5f + tempDistance;
                    tempDistance = 0.5f;
                    allObjects.Add(Instantiate(middleTree, new Vector2(startPosition, middleTree.transform.position.y), rotationTransform));
                    allObjects[allObjects.Count - 1].GetComponent<Animator>().speed = UnityEngine.Random.Range(0.5f, 1f);
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 4)
                {
                    startPosition = startPosition + 0.3f + tempDistance;
                    tempDistance = 0.3f;
                    allObjects.Add(Instantiate(wreath, new Vector2(startPosition, wreath.transform.position.y), rotationTransform));
                    allObjects[allObjects.Count - 1].GetComponent<Animator>().speed = UnityEngine.Random.Range(0.5f, 1f);
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 5)
                {
                    startPosition = startPosition + 0.5f + tempDistance;
                    tempDistance = 0.5f;
                    allObjects.Add(Instantiate(bigTree, new Vector2(startPosition, bigTree.transform.position.y), rotationTransform));
                    allObjects[allObjects.Count - 1].GetComponent<Animator>().speed = UnityEngine.Random.Range(0.5f, 1f);
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 6)
                {
                    startPosition = startPosition + 0.4f + tempDistance;
                    tempDistance = 0.4f;
                    allObjects.Add(Instantiate(shiftedSakura, new Vector2(startPosition, shiftedSakura.transform.position.y), rotationTransform));
                    allObjects[allObjects.Count - 1].GetComponent<Animator>().speed = UnityEngine.Random.Range(0.5f, 1f);
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 7)
                {
                    startPosition = startPosition + 0.2f + tempDistance;
                    tempDistance = 0.2f;
                    allObjects.Add(Instantiate(cactus, new Vector2(startPosition, cactus.transform.position.y), rotationTransform));
                    allObjects[allObjects.Count - 1].GetComponent<Animator>().speed = UnityEngine.Random.Range(0.5f, 1f);
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 8)
                {
                    startPosition = startPosition + 0.5f + tempDistance;
                    tempDistance = 0.5f;
                    allObjects.Add(Instantiate(doubleTree, new Vector2(startPosition, doubleTree.transform.position.y), rotationTransform));
                    allObjects[allObjects.Count - 1].GetComponent<Animator>().speed = UnityEngine.Random.Range(0.5f, 1f);
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 9)
                {
                    startPosition = startPosition + 0.5f + tempDistance;
                    tempDistance = 0.5f;
                    allObjects.Add(Instantiate(smallWillow, new Vector2(startPosition, smallWillow.transform.position.y), rotationTransform));
                    allObjects[allObjects.Count - 1].GetComponent<Animator>().speed = UnityEngine.Random.Range(0.5f, 1f);
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 10)
                {
                    startPosition = startPosition + 0.1f + tempDistance;
                    tempDistance = 0.1f;
                    allObjects.Add(Instantiate(grass2, new Vector2(startPosition, grass2.transform.position.y), rotationTransform));
                    allObjects[allObjects.Count - 1].GetComponent<Animator>().speed = UnityEngine.Random.Range(0.5f, 1f);
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 11)
                {
                    startPosition = startPosition + 0.1f + tempDistance;
                    tempDistance = 0.1f;
                    allObjects.Add(Instantiate(grass1, new Vector2(startPosition, grass1.transform.position.y), rotationTransform));
                    allObjects[allObjects.Count - 1].GetComponent<Animator>().speed = UnityEngine.Random.Range(0.5f, 1f);
                }
            }
            //-------------------------------------------------------------СОЗДАНИЕ
            //----------------------------------------------------------------------------------------------------------ДЕРЕВЬЯ
            //----------------------------------------------------------------------------------------------------------Пустыри
            //-------------------------------------------------------------НАСТРОЙКИ
            else if (result == 6)
            {
                if (randomTempListType.Count > 1 && randomTempListType[randomTempListType.Count - 2] != 6)
                {
                    tempRandomList.Clear();
                }
                if (tempRandomList.Count >= 2)
                {
                    tempRandomList.Add(RandomWithoutTwoNumbers(tempRandomList[tempRandomList.Count - 2], tempRandomList[tempRandomList.Count - 1], 7));
                }
                else if (tempRandomList.Count == 1)
                {
                    tempRandomList.Add(RandomWithoutTwoNumbers(tempRandomList[tempRandomList.Count - 1], 7));
                }
                else
                {
                    tempRandomList.Add(myRandom.Next(0, 7));
                }
                //-------------------------------------------------------------НАСТРОЙКИ
                //-------------------------------------------------------------СОЗДАНИЕ
                if (tempRandomList[tempRandomList.Count - 1] == 0)
                {
                    startPosition = startPosition + 1.5f + tempDistance;
                    tempDistance = 1.5f;
                    allObjects.Add(Instantiate(slope1, new Vector2(startPosition, slope1.transform.position.y), rotationTransform));
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 1)
                {
                    startPosition = startPosition + 1f + tempDistance;
                    tempDistance = 1f;
                    allObjects.Add(Instantiate(slope2, new Vector2(startPosition, slope2.transform.position.y), rotationTransform));
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 2)
                {
                    startPosition = startPosition + 1.35f + tempDistance;
                    tempDistance = 1.35f;
                    allObjects.Add(Instantiate(slope3, new Vector2(startPosition, slope3.transform.position.y), rotationTransform));
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 3)
                {
                    startPosition = startPosition + 1f + tempDistance;
                    tempDistance = 1f;
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 4)
                {
                    startPosition = startPosition + 2f + tempDistance;
                    tempDistance = 2f;
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 5)
                {
                    startPosition = startPosition + 3f + tempDistance;
                    tempDistance = 3f;
                }
                else
                {
                    startPosition = startPosition + 4f + tempDistance;
                    tempDistance = 3f;
                }
            }
            //-------------------------------------------------------------СОЗДАНИЕ
            //----------------------------------------------------------------------------------------------------------Пустыри
            //----------------------------------------------------------------------------------------------------------ЗАБОР
            else if (result == 7)
            {
                startPosition = startPosition + 0.1f + tempDistance;
                tempDistance = 0.1f;
                allObjects.Add(Instantiate(fence, new Vector2(startPosition, fence.transform.position.y), rotationTransform));
            }
            //----------------------------------------------------------------------------------------------------------ЗАБОР
            //----------------------------------------------------------------------------------------------------------ВБРОСЫ
            //-------------------------------------------------------------НАСТРОЙКИ
            else if (result == 8)
            {
                if (randomTempListType.Count > 1 && randomTempListType[randomTempListType.Count - 2] != 8)
                {
                    tempRandomList.Clear();
                }
                if (tempRandomList.Count >= 2)
                {
                    tempRandomList.Add(RandomWithoutTwoNumbers(tempRandomList[tempRandomList.Count - 2], tempRandomList[tempRandomList.Count - 1], 3));
                }
                else if (tempRandomList.Count == 1)
                {
                    tempRandomList.Add(RandomWithoutTwoNumbers(tempRandomList[tempRandomList.Count - 1], 3));
                }
                else
                {
                    tempRandomList.Add(myRandom.Next(0, 3));
                }
                //-------------------------------------------------------------НАСТРОЙКИ
                //-------------------------------------------------------------СОЗДАНИЕ
                if (tempRandomList[tempRandomList.Count - 1] == 0)
                {
                    startPosition = startPosition + 0.6f + tempDistance;
                    tempDistance = 0.6f;
                    allObjects.Add(Instantiate(well, new Vector2(startPosition, well.transform.position.y), rotationTransform));
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 1)
                {
                    startPosition = startPosition + 1.3f + tempDistance;
                    tempDistance = 1.3f;
                    allObjects.Add(Instantiate(bridge, new Vector2(startPosition, bridge.transform.position.y), rotationTransform));
                }
                else if (tempRandomList[tempRandomList.Count - 1] == 2)
                {
                    startPosition = startPosition + 0.55f + tempDistance;
                    tempDistance = 0.55f;
                    allObjects.Add(Instantiate(tinyHouse, new Vector2(startPosition, tinyHouse.transform.position.y), rotationTransform));
                }
            }
            //-------------------------------------------------------------СОЗДАНИЕ
            //----------------------------------------------------------------------------------------------------------ВБРОСЫ
            //-------------------------------------------------------------------------------------------------------------------------------------------------------СОЗДАНИЕ ОБЪЕКТОВ
        }
    }
    public void ShiftLocation()
    {
        for (int i = 0; i < allObjects.Count; i++)
        {
            heroTransformPosition = heroGameObj.transform.position.x;
            if (allObjects[i] != null)
            {//400 - потому что герой перемещается на 400
                allObjects[i].GetComponent<Transform>().position = new Vector2(allObjects[i].transform.position.x - 400f - heroTransformPosition, allObjects[i].transform.position.y);

                if (allObjects[i].transform.position.x < -420f)//
                {
                    Destroy(allObjects[i]);
                }
            }
        }
        startPosition = allObjects[allObjects.Count - 1].transform.position.x;
    }
    public void AddRain()//и должно увеличиваеться постоянно, а не быть с каждого раза единицей
    {
        //------------------------------------------------------------------------------------------------------------------------------------------------------ЗВУК
        int rainPastCount = rain.Count;//нужен, чтобы записывать предыдущее количество дождя, перед его увеличением
        if (rainCount > 5 && rainCount < 25)
        {
            lightRainAudioSource.pitch = lightRainAudioSource.pitch + 0.025f;
        }
        if (rainCount == 15)
        {
            heavyRain.SetActive(true);
        }
        if (rainCount > 15 && rainCount < 25)
        {
            heavyRain.SetActive(true);
            heavyRainAudioSource.volume = heavyRainAudioSource.volume + 0.02f;
        }
        //------------------------------------------------------------------------------------------------------------------------------------------------------ЗВУК
        for (int i = rain.Count; i < rainPastCount + 7; i++)
        {
            int heroOrEnemy = myRandom.Next(0, 5);
            rain.Add(Instantiate(rainSprite, new Vector2(0f, 0f), rotationTransform));
            var rotationVector = rain[i].transform.rotation.eulerAngles;
            rotationVector.z = UnityEngine.Random.Range(-9, 9);
            rain[i].transform.rotation = Quaternion.Euler(rotationVector);
            rainEuler.Add(0.5f * (float)Math.Tan(rain[i].transform.rotation.eulerAngles.z * (Math.PI / 180)));

            if (heroOrEnemy < 3)
            {
                rain[i].transform.position = new Vector2(
                    UnityEngine.Random.Range(cameraHero.transform.position.x - 13f,
                    cameraHero.transform.position.x + 30f),
                    UnityEngine.Random.Range(cameraHero.transform.position.y - 6f,
                    cameraHero.transform.position.y + 8f));
                rain[i].layer = 15;
            }
            else
            {
                rain[i].layer = 16;
                rain[i].transform.position = new Vector2(UnityEngine.Random.Range(cameraEnemy.transform.position.x - 30f,
                    cameraEnemy.transform.position.x + 13f), UnityEngine.Random.Range(-6f, 8f));
            }
        }
    }
    void MoveRain()
    {
        for (int i = 0; i < rain.Count; i++)
        {
            //----------------------------------------------------------- Наклон записан в лист
            float x = rain[i].transform.position.x + rainEuler[i];
            //----------------------------------------------------------- Наклон записан в лист
            rain[i].transform.position = new Vector2(x, rain[i].transform.position.y - 0.6f);
            //----------------------------------------------------------- Пул дождинок для целей спамится возле игрока
            if (rain[i].layer == 15)
            {
                if (rain[i].transform.localPosition.y < cameraHero.transform.position.y - 6f)
                {
                    //привязка "y" к камере, потому что герой может прыгать, камера на 1 ниже, но персонаж будет прыгать
                    rain[i].transform.position = new Vector2(UnityEngine.Random.Range(cameraHero.transform.position.x - 13f,
                    cameraHero.transform.position.x + 40f),
                    UnityEngine.Random.Range(cameraHero.transform.position.y + 6f,
                    cameraHero.transform.position.y + 8f));
                }
            }
            //----------------------------------------------------------- Пул дождинок для целей спамится возле игрока
            //----------------------------------------------------------- Пул дождинок для целей спамится возле противника
            else
            {
                if (rain[i].transform.localPosition.y < -3f)
                {
                    rain[i].transform.position = new Vector2(UnityEngine.Random.Range(cameraEnemy.transform.position.x - 30f,
                    cameraEnemy.transform.position.x + 13f), UnityEngine.Random.Range(6f, 8f));
                }
            };
            //----------------------------------------------------------- Пул дождинок для целей спамится возле противника

        }
    }
    static int RandomWithoutTwoNumbers(int a, int b, int allInChance)
    {
        var exclude = new HashSet<int>() { a, b };
        var range = Enumerable.Range(0, allInChance).Where(i => !exclude.Contains(i));

        var rand = new System.Random();
        int index = rand.Next(0, allInChance - exclude.Count);
        return range.ElementAt(index);
    }
    static int RandomWithoutTwoNumbers(int a, int allInChance)
    {
        var exclude = new HashSet<int>() { a };
        var range = Enumerable.Range(0, allInChance).Where(i => !exclude.Contains(i));

        var rand = new System.Random();
        int index = rand.Next(0, allInChance - exclude.Count);
        return range.ElementAt(index);
    }
}
