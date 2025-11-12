using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BomEnemy : Enemy
{
    [SerializeField] private GameObject explosionPrefabs;
    [SerializeField] public Transform explosionPoint;

    public float stopDistance;

    private float attackTime;

    public float attackSpeed;

    private Animator anim;


    void Update()
    {
        FlipEnemy();
        if (player != null)
            if (Vector2.Distance(transform.position, player.position) > stopDistance)
            {
                transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
            }
            else
            {
                if (Time.time >= attackTime)
                {
                    attackTime = Time.time + timeBetweenAttacks;
                }
            }
    }

    private void CreateExplosion()
    {
        if(explosionPrefabs != null && explosionPoint != null)
        {
            Instantiate(explosionPrefabs, explosionPoint.position,Quaternion.identity);
        }

    }

    protected override void Die()
    {
        CreateExplosion();
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            CreateExplosion();
            Destroy(gameObject);
        }

    }
}
