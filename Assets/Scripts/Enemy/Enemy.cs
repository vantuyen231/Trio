using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health;

    [HideInInspector]
    public Transform player;

    public float speed;

    public float timeBetweenAttacks;

    public int damage;

    public bool facingRight = true;

    public int pickupChance;
    public GameObject[] pickups;

    public int healthPickupChance;
    public GameObject healthPickup;


    public GameObject soundObject;
    [SerializeField] protected int scoreEnemy;


    public virtual void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if(health <= 0 )
        {
            int randomNumber = Random.Range(0, 101);
            if (randomNumber < pickupChance)
            {
                GameObject randomPickup = pickups[Random.Range(0, pickups.Length)];
                Instantiate(randomPickup, transform.position, transform.rotation);
            }

            int randHealth = Random.Range(0, 200);
            if (randHealth < healthPickupChance)
            {
                Instantiate(healthPickup, transform.position, transform.rotation);
            }

            Instantiate(soundObject, transform.position, transform.rotation);

            player.GetComponent<Player>().AddScore(scoreEnemy);

            Die();
        }
            
    }

    public void FlipEnemy()
    {
        if (player == null) return;
        if ((player.position.x > transform.position.x && facingRight) || (player.position.x < transform.position.x && !facingRight))
        {
            facingRight = !facingRight;
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
    }



    protected virtual void Die()
    {
        Destroy(gameObject);
    }
}
