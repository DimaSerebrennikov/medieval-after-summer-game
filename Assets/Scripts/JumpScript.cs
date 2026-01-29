using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UIElements;

public class JumpScript : MonoBehaviour
{
    [SerializeField] LayerMask groundLayerMask;
    [SerializeField] GameObject cameraHero;
    [SerializeField] GameObject cameraEnemy;

    public GameObject heroGameObj;
    Rigidbody2D rigidbody2d;
    BoxCollider2D boxCollider2d;
    static public bool wasJump;
    static public bool weFly = false;
    public GameObject enemyGameObj;
    public DescriptionItems desriptionItems;
    Animator animator;
    public bool weJumpedSpeed;
    bool onceForJump2;
    public bool onceForFirstJump;
    public int phisicCounter;
    public bool onceForLastJump;
    bool timeScaleJump;
    public Hero heroScript;
    bool shortLongJump;//если прыжок короткий фолс, если длинный труs

    void Start()
    {
        weJumpedSpeed = false;
        onceForLastJump = false;
        onceForFirstJump = true;
        onceForJump2 = false;
        //heroGameObj = GameObject.Find("Hero");
        //enemyGameObj = GameObject.Find("Enemy");
        animator = heroGameObj.GetComponent<Animator>();
        rigidbody2d = heroGameObj.GetComponent<Rigidbody2D>();
        boxCollider2d = heroGameObj.GetComponent<BoxCollider2D>();
        weFly = false;
        wasJump = false;
        //desriptionItems = FindObjectOfType<DescriptionItems>();
        phisicCounter = 0;
        timeScaleJump = false;
        shortLongJump = false;
    }
    void Update()
    {
            if (onceForJump2 && rigidbody2d.velocity.y < 0.57f)//переворот
        {
            heroScript.mySetAnimation("JumpFlip");
            onceForJump2 = false;
        }
        if (onceForLastJump && heroGameObj.transform.position.y < -0.13f && shortLongJump)//Последняя анимация
        {
            heroScript.mySetAnimation("JumpLast");
            onceForLastJump = false;
        }
        else if(onceForLastJump && heroGameObj.transform.position.y < 1 && !shortLongJump)
        {
            heroScript.mySetAnimation("JumpLast");
            onceForLastJump = false;
        }
    }
    void FixedUpdate()
    {
        if (weJumpedSpeed)
        {
            if (shortLongJump)
            {
                phisicCounter++;
            }
            else
            {
                phisicCounter += 2;
            }
            if (Hero.moveSpeed > 900f && phisicCounter >= 3)
            {
                Hero.moveSpeed = Hero.moveSpeed - 300f * Time.fixedDeltaTime;
                rigidbody2d.gravityScale = rigidbody2d.gravityScale + 0.009f * Time.fixedDeltaTime;
                phisicCounter = 0;
                if (timeScaleJump && Time.timeScale < 3f)
                {
                    Time.timeScale = Time.timeScale + 10f * Time.fixedDeltaTime;
                }
                else if (Time.timeScale > 1)
                {
                    timeScaleJump = false;
                    Time.timeScale = Time.timeScale - 0.4f * Time.fixedDeltaTime;
                }
            }

            else if (Hero.moveSpeed < 900f)
            {
                Hero.moveSpeed = 900f;
                weJumpedSpeed = false;
                phisicCounter = 0;
            }
        }
    }
    public void JumpButton()
    {





            float jumpVelocity = 0;
        if (IsGrounded(0.1f) && cameraHero.activeSelf)
        {
            desriptionItems.DesHeroButtonFunc();
            ShiftGameCanvasScript.JumpStart();
            heroScript.mySetAnimation("JumpFirst");
            onceForJump2 = true;
            if (FightCenterScript.rangeBetweenHeroes < 400f)
            {
                jumpVelocity = 5f;
                rigidbody2d.gravityScale = 0.1f;
                shortLongJump = false;
            }
            else
            {
                jumpVelocity = 1f;
                rigidbody2d.gravityScale = 0.0007f;
                shortLongJump = true;
            }
            weJumpedSpeed = true;
            timeScaleJump = true ;//даёт возможность таймскейлить прыжок по графику
            Hero.moveSpeed = 3000f;
            rigidbody2d.velocity = new Vector2(0, jumpVelocity);
            wasJump = true;//для файта
            weFly = true;//для камеры
        }

    }
    bool IsGrounded(float distance)
    {
        RaycastHit2D raycastHit2d = Physics2D.BoxCast(boxCollider2d.bounds.center, boxCollider2d.bounds.size, 0f, Vector2.down, distance, groundLayerMask);
        return raycastHit2d.collider != null;
    }
}
