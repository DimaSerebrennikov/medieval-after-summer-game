using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShiftGameCanvasScript : MonoBehaviour
{
    [SerializeField] GameObject footerEnemy;
    static Transform footerEnemyTransform;
    [SerializeField] GameObject footerHero;
    static Transform footerHeroTransform;
    [SerializeField] GameObject maxHero;
    static Transform maxHeroTransform;
    [SerializeField] GameObject maxEnemy;
    static Transform maxEnemyTransform;
    [SerializeField] GameObject jump;
    static Transform jumpTransform;
    [SerializeField] GameObject TraHeroHp;
    [SerializeField] GameObject TraHeroDmg;
    [SerializeField] GameObject TraHeroAg;
    [SerializeField] GameObject TraEnemyHp;
    [SerializeField] GameObject TraEnemyDmg;
    [SerializeField] GameObject TraEnemyAg;
    static Transform TraHeroHpT;
    static Transform TraHeroDmgT;
    static Transform TraHeroAgT;
    static Transform TraEnemyHpT;
    static Transform TraEnemyDmgT;
    static Transform TraEnemyAgT;

    static bool shiftCanvasOpen;//начало прыжка
    static bool jumpDown;//конце прыжка
    static bool backEnemy;
    static bool shiftCanvasAlready;
    static bool shiftCanvasBack;
    static GameObject jumpS;
    int tempTime;
    int tempTime2;

    public GameObject fastBattle;
    static GameObject fastBattleS;
    public GameObject hero;
    public GameObject enemy;
    public static Action jumpOrFastBatttle;

    public JumpScript jumpScript;
    private void Start()
    {
        jumpOrFastBatttle = null;
        fastBattleS = fastBattle;
        tempTime = 0;
        tempTime2 = 0;
        shiftCanvasOpen = false;
        jumpDown = false;
        backEnemy = false;
        jumpS = jump;

        footerEnemyTransform = footerEnemy.GetComponent<Transform>();
        footerHeroTransform = footerHero.transform;
        maxEnemyTransform = maxEnemy.transform;
        maxHeroTransform = maxHero.transform;
        jumpTransform = jump.transform;

        TraHeroHpT = TraHeroHp.transform;
        TraHeroDmgT = TraHeroDmg.transform;
        TraHeroAgT = TraHeroAg.transform;
        TraEnemyHpT = TraEnemyHp.transform;
        TraEnemyDmgT = TraEnemyDmg.transform;
        TraEnemyAgT = TraEnemyAg.transform;

        BackEnemy();
    }
    private void FixedUpdate()
    {
        if (shiftCanvasOpen)
        {
            tempTime++;

            footerEnemyTransform.localPosition = new Vector2(footerEnemyTransform.localPosition.x, footerEnemyTransform.localPosition.y - 15f);
            TraEnemyHpT.localPosition = new Vector2(TraEnemyHpT.localPosition.x, TraEnemyHpT.localPosition.y - 15f);
            TraEnemyDmgT.localPosition = new Vector2(TraEnemyDmgT.localPosition.x, TraEnemyDmgT.localPosition.y - 15f);
            TraEnemyAgT.localPosition = new Vector2(TraEnemyAgT.localPosition.x, TraEnemyAgT.localPosition.y - 15f);

            footerHeroTransform.localPosition = new Vector2(footerHeroTransform.localPosition.x, footerHeroTransform.localPosition.y - 15f);
            TraHeroHpT.localPosition = new Vector2(TraHeroHpT.localPosition.x, TraHeroHpT.localPosition.y - 15f);
            TraHeroDmgT.localPosition = new Vector2(TraHeroDmgT.localPosition.x, TraHeroDmgT.localPosition.y - 15f);
            TraHeroAgT.localPosition = new Vector2(TraHeroAgT.localPosition.x, TraHeroAgT.localPosition.y - 15f);

            maxHeroTransform.localPosition = new Vector2(maxHeroTransform.localPosition.x, maxHeroTransform.localPosition.y - 15f);
            maxEnemyTransform.localPosition = new Vector2(maxEnemyTransform.localPosition.x, maxEnemyTransform.localPosition.y - 15f);
            jumpTransform.localPosition = new Vector2(jumpTransform.localPosition.x, jumpTransform.localPosition.y + 15f);
            if (tempTime > 50)
            {
                shiftCanvasOpen = false;
                tempTime = 0;
            }
        }
        if (jumpDown)
        {
            tempTime++;
            footerHeroTransform.localPosition = new Vector2(footerHeroTransform.localPosition.x, footerHeroTransform.localPosition.y + 15f);
            TraHeroHpT.localPosition = new Vector2(TraHeroHpT.localPosition.x, TraHeroHpT.localPosition.y + 15f);
            TraHeroDmgT.localPosition = new Vector2(TraHeroDmgT.localPosition.x, TraHeroDmgT.localPosition.y + 15f);
            TraHeroAgT.localPosition = new Vector2(TraHeroAgT.localPosition.x, TraHeroAgT.localPosition.y + 15f);
            maxHeroTransform.localPosition = new Vector2(maxHeroTransform.localPosition.x, maxHeroTransform.localPosition.y + 15f);
            if (tempTime > 50)
            {
                jumpDown = false;
                tempTime = 0;
            }
        }
        if (backEnemy)
        {
            tempTime2++;
            if (tempTime2 > 150)
            {
                footerEnemyTransform.localPosition = new Vector2(footerEnemyTransform.localPosition.x - 13f, 0f);
                TraEnemyHpT.localPosition = new Vector2(TraEnemyHpT.localPosition.x - 13f, -277.7213f);
                TraEnemyDmgT.localPosition = new Vector2(TraEnemyDmgT.localPosition.x - 13f, -277.7213f);
                TraEnemyAgT.localPosition = new Vector2(TraEnemyAgT.localPosition.x - 13f, -277.7213f);

                maxEnemyTransform.localPosition = new Vector2(maxEnemyTransform.localPosition.x - 13f, -127.5f);
                jumpTransform.localPosition = new Vector2(jumpTransform.localPosition.x - 13f, 380.7963f);
                if (footerEnemyTransform.localPosition.x <= 0f)
                {
                    footerEnemyTransform.localPosition = new Vector2(0f, 0f);
                    TraEnemyHpT.localPosition = new Vector2(325.9951f, -277.7213f);
                    TraEnemyDmgT.localPosition = new Vector2(879.6939f, -277.7213f);
                    TraEnemyAgT.localPosition = new Vector2(619.7983f, -277.7213f);
                    maxEnemyTransform.localPosition = new Vector2(326f, -127.5f);
                    jumpTransform.localPosition = new Vector2(872.579f, 380.7963f);
                    backEnemy = false;
                    tempTime2 = 0;
                }
            }
        }
    }
    static public void JumpStart()
    {
        shiftCanvasOpen = true;
        DeactivateFastBattle();
    }
    static public void JumpDown()
    {
        jumpOrFastBatttle = null;
        jumpDown = true;
        ActivateFastBattle();
    }
    static public void BackEnemy()
    {
        footerEnemyTransform.localPosition = new Vector2(1000f, 0f);
        TraEnemyHpT.localPosition = new Vector2(1325.9951f, -277.7213f);
        TraEnemyDmgT.localPosition = new Vector2(1879.6939f, -277.7213f);
        TraEnemyAgT.localPosition = new Vector2(1619.7983f, -277.7213f);
        maxEnemyTransform.localPosition = new Vector2(1326f, -127.5f);
        jumpTransform.localPosition = new Vector2(1872.579f, 380.7963f);
        backEnemy = true;
    }
    public void OneOfJumpOrFastBattle(string buttonName)
    {
        void OnlyFirstInvoker()
        {
            Action a = (Action)jumpOrFastBatttle.GetInvocationList()[0];
            a.Invoke();
        }
        if (buttonName == "Jump")
        {
            jumpOrFastBatttle += jumpScript.JumpButton;
            OnlyFirstInvoker();
        }
        else if (fastBattleS.GetComponent<Image>().color.a > 0.25f)
        {
            jumpOrFastBatttle += FastBattle;
            OnlyFirstInvoker();
        }
    }
    static public void mySetActive(bool a)
    {
        jumpS.SetActive(a);
    }
    public void FastBattle()
    {
        hero.transform.position = new Vector2(enemy.transform.position.x - 25.7f, hero.transform.position.y);
    }
    public static void DeactivateFastBattle()
    {
        fastBattleS.SetActive(false);
    }
    public static void ActivateFastBattle()
    {
        jumpOrFastBatttle = null;
        fastBattleS.SetActive(true);
    }
}
