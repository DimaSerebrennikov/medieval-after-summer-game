using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Cinemachine;

public class FightCenterScript : MonoBehaviour
{
    //-------------------------------------------------------------------------------------------------------------------------------------------------------ЮНИТИ ПОЛЯ
    [SerializeField] GameObject cameraEnemy;
    [SerializeField] GameObject cameraHero;
    [SerializeField] GameObject cameraGlobal;
    [SerializeField] GameObject cameraJump;
    [SerializeField] CinemachineVirtualCamera vcam;
    [SerializeField] CinemachineVirtualCamera vcamEnemy;
    [SerializeField] GameObject targetHero;
    [SerializeField] GameObject targetCenter;

    //-------------------------------------------------------------------------------------------------------------------------------------------------------ЮНИТИ ПОЛЯ
    public GameObject enemyGameObj;
    public GameObject heroGameObj;
    private Rigidbody2D rb;
    static public bool startFightNear;//во время файта, фолс после убийства
    static public bool startFightFarBlock;//Нужнен для того, чтобы войти в функцию перед файтом лишь 1 раз
    public static bool oneTimeNear;
    static public float rangeBetweenHeroes;
    float countTimes;

    void Start()
    {
        vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX = 0.55f;
        //enemyGameObj = GameObject.Find("Enemy");
        //heroGameObj = GameObject.Find("Hero");
        rangeBetweenHeroes = Math.Abs(enemyGameObj.transform.position.x - heroGameObj.transform.position.x);
        rb = gameObject.GetComponent<Rigidbody2D>();
        startFightNear = false;
        startFightFarBlock = false;
        oneTimeNear = true;
        countTimes = 250f;
        vcamEnemy.m_Follow = enemyGameObj.transform;

    }
    private void Update()
    {
        rangeBetweenHeroes = Math.Abs(enemyGameObj.transform.position.x - heroGameObj.transform.position.x);
    }

    void FixedUpdate()
    {
        rb.MovePosition(new Vector2((enemyGameObj.transform.position.x + heroGameObj.transform.position.x) / 2, heroGameObj.transform.position.y));//прыжок
        if (JumpScript.weFly)
        {
            if (countTimes > 0f)
            {
                countTimes--;
                vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX = vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX + 0.0015f;
                vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenY = vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenY - 0.000008f * countTimes;
            }
            else if (countTimes <= 0f && countTimes > -250f)
            {
                countTimes--;
                vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX = vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX + 0.0015f;
                vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenY = vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenY + (0.000008f) * (-countTimes);
            }
            cameraEnemy.SetActive(false);
        }
        else if (rangeBetweenHeroes <= 25.7f && !JumpScript.weFly)//бой
        {//должно срабатывать каждый кадр
            if (oneTimeNear)
            {
                startFightNear = true;
                oneTimeNear = false;
            }
            vcam.m_Follow = targetCenter.transform;
            vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX = 0.5f;
            cameraEnemy.SetActive(false);

        }
        else if (!startFightNear)//бег
        {
            cameraEnemy.SetActive(true);

            vcam.m_Follow = targetHero.transform;
            countTimes = 250f;
            startFightFarBlock = true;
            oneTimeNear = true;
            if (vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX > 0.12f)
            {
                vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenY = 0.5085f;
                vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX =
                    vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX - 0.003f;
                vcamEnemy.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX = 0.76f;
            }
            else if (heroGameObj.transform.position.x > -325)
            {
                vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX =
                vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX - 0.000217f * Time.fixedDeltaTime / 0.017f;

                vcamEnemy.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX =
                vcamEnemy.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX + 0.00044f * Time.fixedDeltaTime / 0.017f;
            } 
        }
    }
    public void ShowHeroOnce()
    {
        vcam.m_Follow = targetHero.transform;
    }
    //void JumpCam()
    //{
    //    for (int i = 0; i < 20; i++)
    //    {
    //        vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX = vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX + 0.1f;
    //        vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenY = vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenY - 0.1f;
    //    }

    //    for (int i = 0; i < 20; i++)
    //    {
    //        vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX = vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenX + 0.1f;
    //        vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenY = vcam.GetCinemachineComponent<CinemachineFramingTransposer>().m_ScreenY + 0.1f;
    //    }
    //}
}
