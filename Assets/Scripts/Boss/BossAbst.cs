using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class BossAbst : MonoBehaviour
{
    [SerializeField] protected GameObject player;

    [SerializeField] protected int health;
    [SerializeField] protected Enemy[] enemies;
    [SerializeField] protected float spawnOffsetX;
    [SerializeField] protected float spawnOffsetY;
    [SerializeField] protected float spawnOffsetZ;

    [SerializeField] protected int halfHealth;
    [SerializeField] protected Animator anim;

    [SerializeField] protected GameObject bossBulletPrefabs;

    [SerializeField] protected Transform shotPoint;
    [SerializeField] protected float speedSimpleBullet;
    [SerializeField] protected float speedDoubleBullet;
    [SerializeField] protected bool isStage2 = false;
    [SerializeField] protected float coolDown = 5f;
    [SerializeField] protected float nextSkillTime = 0f;

    [SerializeField] protected int damage;



    [SerializeField] protected Animator cameraAnim;

    [SerializeField] protected Slider healthBar;

    [SerializeField] protected SceneTransition sceneTransitions;

    protected virtual void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        cameraAnim = Camera.main.GetComponent<Animator>();
        cameraAnim.SetTrigger("shake");
        halfHealth = health / 2;
        anim = GetComponent<Animator>();
        healthBar = FindAnyObjectByType<Slider>();
        healthBar.maxValue = health;
        healthBar.value = health;
        sceneTransitions = FindObjectOfType<SceneTransition>();
        Invoke(nameof(UseSkill), 3f);
    }
    protected virtual void Update()
    {
        if (Time.time >= nextSkillTime)
        {
            this.UseSkill();
        }
    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
            collision.GetComponent<Player>().TakeDamage(damage);
    }




    public virtual void TakeDamage(int amount)
    {
        health -= amount;
        healthBar.value = health;
        if (health <= 0)
        {
            this.BossDie();
            return;
        }

        if (health <= halfHealth)
        {
            this.Stage2();
        }

        Enemy randomEnemy = enemies[Random.Range(0, enemies.Length)];
        Instantiate(randomEnemy, transform.position + new Vector3(spawnOffsetX, spawnOffsetY, spawnOffsetZ), transform.rotation);

    }

    protected virtual void BossDie()
    {
        Destroy(gameObject);
        healthBar.gameObject.SetActive(false);
    }

    protected virtual void Stage2()
    {
        if (isStage2) return; 
        isStage2 = true;
        anim.SetTrigger("stage2");
        Invoke(nameof(FlipToFacePlayer), 0.1f);
    }

    protected void FlipToFacePlayer()
    {
        if (player == null) return;
        float direction = player.transform.position.x - transform.position.x;


        if (direction > 0)
            transform.localScale = new Vector3(-1, 1, 1);
        else
            transform.localScale = new Vector3(1, 1, 1);
    }

    protected virtual void ShootStraight()
    {
        if (player != null)
        {
            Vector3 direcetionTopPlayer = player.transform.position - shotPoint.position;
            direcetionTopPlayer.Normalize();
            GameObject bullet = Instantiate(bossBulletPrefabs, shotPoint.position, Quaternion.identity);
            BossBullet bossBullet = bullet.AddComponent<BossBullet>();
            bossBullet.SetMovementDirection(direcetionTopPlayer * speedSimpleBullet);
        }
    }
    protected virtual void ShootInCircle()
    {
        const int bulletCount = 12;
        float angleStep = 360 / bulletCount;
        for (int i = 0; i < bulletCount; i++)
        {
            float angle = i * angleStep;
            Vector3 bulletDirection = new Vector3(Mathf.Cos(Mathf.Deg2Rad * angle), Mathf.Sin(Mathf.Deg2Rad * angle), 0);
            GameObject bullet = Instantiate(bossBulletPrefabs, shotPoint.position, Quaternion.identity);
            BossBullet bossBullet = bullet.AddComponent<BossBullet>();
            bossBullet.SetMovementDirection(bulletDirection * speedDoubleBullet);
        }
    }

    protected virtual void PickRandomAttack()
    {

    }

    protected virtual void UseSkill()
    {
        nextSkillTime = Time.time + coolDown;
        this.PickRandomAttack();
    }
}


