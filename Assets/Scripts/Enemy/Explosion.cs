using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Explosion : MonoBehaviour
{
    [SerializeField] private int damage = 2;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>(); 
        if (collision.CompareTag("Player"))
        {
            player.TakeDamage(damage);
            
        }
    }

    public void DestroyExplosion()
    {
        Destroy(gameObject);
    }
}
