using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniGameScript : MonoBehaviour
{
    Touch touch;
    static bool imFalling;
    public static bool imAvailable;
    [SerializeField] AudioSource splashSound;
    public FightScript fightScript;
    [SerializeField] GameObject poopBurst;
    private void Start()
    {
        //fightScript = FindObjectOfType<FightScript>();
        imFalling = false;
        imAvailable = false;
    }
    public void myClickInArea()
    {
        if (imAvailable && FightCenterScript.startFightNear && Input.GetMouseButtonDown(0))
        {
            Vector2 tempVector = Camera.main.ScreenPointToRay(Input.mousePosition).GetPoint(-0.7f);

            gameObject.transform.position = new Vector2(tempVector.x, 5);
            imFalling = true;
            imAvailable = false;


        }
    }
    private void FixedUpdate()
    {     
        if (imFalling && Time.timeScale != 0)
        {
            gameObject.transform.position = new Vector2(gameObject.transform.position.x, gameObject.transform.position.y - 0.25f * Time.fixedDeltaTime / 0.017f / Time.timeScale);
            if (gameObject.transform.position.y < -2.5)
            {
                imFalling = false;
            }
        } 
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("HeroPoop"))
        {
            poopBurst.transform.position = gameObject.transform.position;
            poopBurst.GetComponent<Animator>().Play("PoopAnimation");
            splashSound.volume = UnityEngine.Random.Range(0.25f, 0.5f);
            splashSound.Play();
            imFalling = false;
            fightScript.HeroBitten = FightScript.heroCurrentHp - FightScript.maxHpHeroForItem * 0.042f;
            gameObject.transform.position = new Vector2(0f, 50f);


        }
        if (collision.gameObject.CompareTag("EnemyPoop"))
        {
            poopBurst.transform.position = gameObject.transform.position;
            poopBurst.GetComponent<Animator>().Play("PoopAnimation");
            splashSound.volume = UnityEngine.Random.Range(0.25f, 0.5f);
            splashSound.Play();
            imFalling = false;
            fightScript.EnemyBitten = FightScript.enemyCurrentHp - FightScript.maxHpEnemyForItem * 0.042f;
            gameObject.transform.position = new Vector2(0f, 50f);
        }
    }
    
}
