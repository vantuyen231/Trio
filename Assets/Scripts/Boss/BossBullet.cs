using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class BossBullet : MonoBehaviour
{
    private Vector3 movementDirection;
    private int damage = 1;
    void Start()
    {
        Invoke(nameof(DestroyBulletBoss), 6f);
    }

    // Update is called once per frame
    void Update()
    {
        if (movementDirection == Vector3.zero) return;
        transform.position += movementDirection * Time.deltaTime;
        float angle = Mathf.Atan2(movementDirection.y, movementDirection.x) * Mathf.Rad2Deg + 180f;
        transform.rotation = Quaternion.Euler(0, 0,angle);
    }

    public void SetMovementDirection(Vector3 direction)
    {
        movementDirection = direction;
    }
    void DestroyBulletBoss()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            collision.GetComponent<Player>().TakeDamage(damage);
            DestroyBulletBoss();
        }
    }
}
