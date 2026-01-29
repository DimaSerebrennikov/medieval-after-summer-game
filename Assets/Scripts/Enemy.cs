using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
public class Enemy : MonoBehaviour
{
    private Rigidbody2D rigidbody2d;
    private BoxCollider2D boxCollider2d;
    static public float moveSpeed = 900f;
    static public float startMoveSpeed = 900f;
    private float moveSpeedAc = 0.001f;
    static public float addToAcceleration = 2.5f;
    const float multiplyToAccelaration = 0.3f;

    private float flagRotate = 2f;
    private bool isFacingRight = true;
    Animator animator;
    private bool flagForCollisionAnimation = false;
    static public bool enemyWasKilled;
    static public bool enemyWasKilled2;
    public static List<string> animationList = new List<string>
        {
            "Run","Collision"
        };


    private void Start()
    {
        rigidbody2d = transform.GetComponent<Rigidbody2D>();
        boxCollider2d = transform.GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
        moveSpeed = 900f;
        startMoveSpeed = 900f;
        moveSpeedAc = 0.001f;
        addToAcceleration = 2.5f;
        flagRotate = 2f;
        isFacingRight = true;
        enemyWasKilled = false;
        enemyWasKilled2 = false;
        flagForCollisionAnimation = false;
    }
    private void Update()
    {
        if (enemyWasKilled2)
        {
            mySetAnimation("Run");
            enemyWasKilled2 = false;
        }
    }
    private void FixedUpdate()
    {
        if (FightScript.counterOfFlagToContinueEnemy)
        {
            flagRotate = 4f;
            FightScript.counterOfFlagToContinueEnemy = false;
            moveSpeed = 900f;
        }   
        if (flagRotate % 2 == 0)
        {
            MyMove(-1, moveSpeed);
            if (flagRotate > 2 && moveSpeed <= startMoveSpeed)
            {
                if (moveSpeed < 0)
                {
                    moveSpeed = moveSpeed + moveSpeedAc;
                    moveSpeedAc = multiplyToAccelaration * moveSpeedAc + addToAcceleration;
                }
                else
                {
                    moveSpeed = moveSpeed + moveSpeedAc * Hero.reversedAccelaration;
                    moveSpeedAc = multiplyToAccelaration * moveSpeedAc + addToAcceleration;
                }
            }
        }
        else
        {
            MyMove(-1, moveSpeed);
            if (moveSpeed >= -startMoveSpeed)
            {
                if (moveSpeed > 0)
                {
                    moveSpeed = moveSpeed - moveSpeedAc;
                    moveSpeedAc = multiplyToAccelaration * moveSpeedAc + addToAcceleration;
                }
                else
                {
                    moveSpeed = moveSpeed - moveSpeedAc * Hero.reversedAccelaration;
                    moveSpeedAc = multiplyToAccelaration * moveSpeedAc + addToAcceleration;
                }
            }
        }
        if (moveSpeed > 0 && !isFacingRight)
        {
            Flip();
            mySetAnimation("Run");
        }
        else if (moveSpeed < 0 && isFacingRight)
        {
            Flip();
            mySetAnimation("Run");
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Hero"))
        {
            int a = 1;
            if (moveSpeed < 0)
            {
                a = -1;
            }
            if (FightScript.weHaveHorse)
            {
                addToAcceleration = 0.35f;
                moveSpeed = 225f * a;
            }
            else
            {
                moveSpeed = 600f * a;
            }
            moveSpeedAc = 0.001f;
            flagRotate = flagRotate + 1f;
            flagForCollisionAnimation = true;//для анимации узнаём о ударе
        }
    }
    private void MyMove(int symbol, float moveSpeed)
    {

        rigidbody2d.velocity = new Vector2(symbol * moveSpeed * Time.fixedDeltaTime, rigidbody2d.velocity.y);


    }
    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 playerScale = transform.localScale;
        playerScale.x *= -1;
        transform.localScale = playerScale;
    }   
    public void AnimationCollision()//анимация
    {

        if (flagForCollisionAnimation)
        {
            if(enemyWasKilled)
            {
                enemyWasKilled = false;
            }
            else
            {
                mySetAnimation("Collision");
            }
            flagForCollisionAnimation = false;
            
        }
    }
    public void mySetAnimation(string nameOfActiveAnimation)
    {
        for (int i = 0; i < animationList.Count; i++)
        {
            if (animationList[i] == nameOfActiveAnimation)
            {
                animator.SetBool(animationList[i], true);
            }
            else
            {
                animator.SetBool(animationList[i], false);
            }
        }
    }
}
