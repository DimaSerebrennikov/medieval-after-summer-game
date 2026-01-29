using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Hero : MonoBehaviour
{
    [SerializeField] LayerMask groundLayerMask;
    Rigidbody2D rigidbody2d;
    BoxCollider2D boxCollider2d;
    public static Animator animator;
    [SerializeField] Animator animatorHit;
    [SerializeField] GameObject stepSound;
    [SerializeField] AudioSource slidingSound;
    AudioSource stepSoundAS;

    static public float moveSpeed = 900f;
    static public float startMoveSpeed = 900f;
    float moveSpeedAc = 0.001f;
    static public float addToAcceleration = 2.5f;
    public const float multiplyToAccelaration = 0.3f; 
    static public float reversedAccelaration;

    float slidingTimer;//таймер дл€ слайдинга
    bool onceSlidingTimer;//один раз остановить таймер, тру когда можно останавливать
    float flagRotate = 2f;
    bool isFacingRight = true;
    static public bool heroDown = false;
    bool firstDown = false;
    bool flagForCollisionAnimation = false;
    static public bool enemyWasKilled;//узнаЄм что противник был убит
    static public bool enemyWasKilled2;
    public JumpScript jumpScript;
    FightCenterScript fightCenterScript;
    public static float riseTimeScale = 0.5f;
    public static List<string> animationList = new List<string>
        {
            "Run","Collision","JumpFirst","JumpUp","JumpDown","JumpLast","JumpFlip"
        };
    static public int chosenCharacter;

    private void Start() 
    {  
        //jumpScript = FindObjectOfType<JumpScript>();
        rigidbody2d = transform.GetComponent<Rigidbody2D>(); 
        boxCollider2d = transform.GetComponent<BoxCollider2D>(); 
        animator = GetComponent<Animator>();
        stepSoundAS = stepSound.GetComponent<AudioSource>();
        //ѕерезапуск
        slidingTimer = 0;
        onceSlidingTimer = false;
        reversedAccelaration = 4f;
        moveSpeed = 900f;
        startMoveSpeed = 900f;
        moveSpeedAc = 0.001f;
        addToAcceleration = 2.5f;
        flagRotate = 2f;
        isFacingRight = true;
        heroDown = false;
        firstDown = false;
        flagForCollisionAnimation = false;
        enemyWasKilled = false;
        enemyWasKilled2 = false;
        chosenCharacter = 2;
            int a = PlayerPrefs.GetInt("Character");
            if (a == 3)
            {
                chosenCharacter = 3;
                animator.runtimeAnimatorController = Resources.Load("Hero3") as AnimatorOverrideController;
            }
            else
            {
                animator = GetComponent<Animator>();
            }
    }
    private void Update()
    {
        if (!stepSound.activeSelf && animator.GetBool("Run") && Time.timeScale != 0)
        {
            stepSound.SetActive(true);
            stepSoundAS.pitch = Time.timeScale * 1.35f;
        }
        else if (!animator.GetBool("Run") || Time.timeScale == 0)
        {
            stepSound.SetActive(false);
        }
        if (enemyWasKilled2)
        {
                mySetAnimation("Run");
            enemyWasKilled2 = false;
        }
        
    }
    private void FixedUpdate()
    {
        //------------------------------------------------------------------------------------------------------------------------------------------------------— ќЋ№∆≈Ќ»≈
        if (slidingTimer > 0)
        {
            slidingTimer = slidingTimer - 1f * Time.deltaTime / 0.017f;
            slidingSound.volume = slidingSound.volume - 0.0023f * Time.fixedDeltaTime / 0.017f;
        }
        if (slidingTimer <= 0 && onceSlidingTimer)
        {
            StopSliding();
        }
        //------------------------------------------------------------------------------------------------------------------------------------------------------— ќЋ№∆≈Ќ»≈
        if (FightScript.counterOfFlagToContinueHero)//при убийстве, 1 раз
        {
            flagRotate = 4f;
            FightScript.counterOfFlagToContinueHero = false;
            moveSpeed = 500f;
        }
        if (flagRotate % 2 == 0)
        {
            MyMove(1, moveSpeed);
            if (flagRotate > 2 && moveSpeed <= startMoveSpeed)// -мув спид, движемс€ в лево
            {
                if (moveSpeed < 0)
                {
                    moveSpeed = moveSpeed + moveSpeedAc;
                    moveSpeedAc = multiplyToAccelaration * moveSpeedAc + addToAcceleration;
                }
                else
                {

                        moveSpeed = moveSpeed + moveSpeedAc * reversedAccelaration;
                        moveSpeedAc = multiplyToAccelaration * moveSpeedAc + addToAcceleration;                  
                }
            }
        }
        else
        {
            MyMove(1, moveSpeed);
            if (moveSpeed >= -startMoveSpeed)
            {
                if (moveSpeed > 0)
                {
                    moveSpeed = moveSpeed - moveSpeedAc;
                    moveSpeedAc = multiplyToAccelaration * moveSpeedAc + addToAcceleration;
                }
                else
                {
                    moveSpeed = moveSpeed - moveSpeedAc * reversedAccelaration;
                    moveSpeedAc = multiplyToAccelaration * moveSpeedAc + addToAcceleration;
                }
            }
        }
        if (moveSpeed > 0 && !isFacingRight) 
        {
            Flip();
            mySetAnimation("Run");
            animatorHit.Play("Idle");
            MiniGameScript.imAvailable = true;

            if (Time.timeScale < 5f && FightCenterScript.startFightNear)
            {
                Time.timeScale = Time.timeScale + riseTimeScale;
            }
        }
        else if (moveSpeed < 0 && isFacingRight)
        {
            Flip();
            mySetAnimation("Run");
            animatorHit.Play("Idle");
            MiniGameScript.imAvailable = true;
            if (Time.timeScale < 5f && FightCenterScript.startFightNear)
            {
                Time.timeScale = Time.timeScale + riseTimeScale;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            slidingSound.volume = 0.35f;
            slidingSound.Play();
            slidingTimer = 150f;
            onceSlidingTimer = true;
            int a = 1;
            if (moveSpeed < 0)
            {
                a = -1;
            }
            if (FightScript.weHaveHorse)
            {         
                    addToAcceleration = 0.35f;
                    moveSpeed = 225f * a;
                    reversedAccelaration = 20f;
            }
            else
            {
                moveSpeed = 600f * a;
            }
            moveSpeedAc = 0.001f;
            flagRotate = flagRotate + 1f;
            flagForCollisionAnimation = true;//дл€ анимации узнаЄм о ударе
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpScript.weJumpedSpeed = false;
            jumpScript.onceForFirstJump = true;
            jumpScript.phisicCounter = 0;
            //Debug.Log("”пал");
            Time.timeScale = 1f;
            mySetAnimation("Run");
            if (firstDown)//тру если уже произошЄл первый прыжок
            {
                ShiftGameCanvasScript.JumpDown();
                JumpScript.weFly = false;
                heroDown = true;
            }
            firstDown = true;
        }
    }
    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 playerScale = transform.localScale;
        playerScale.x *= -1;
        transform.localScale = playerScale;

        
    }
    private void MyMove(int symbol, float moveSpeed)
    {
        rigidbody2d.velocity = new Vector2(symbol * moveSpeed * Time.fixedDeltaTime, rigidbody2d.velocity.y);

    }
    public void AnimationCollisionV2()//анимаци€
    {
        if (flagForCollisionAnimation)
        {
            if (enemyWasKilled)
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
    public void ContinueAnimation()//продолжает анимацию падени€ после переворота
    {
        mySetAnimation("JumpDown");
        jumpScript.onceForLastJump = true;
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
    void PlayUpAfterStart()
    {
        mySetAnimation("JumpUp");
    }

    public void StopSliding()
    {
        onceSlidingTimer = false;
        slidingSound.Stop();
    }
}
