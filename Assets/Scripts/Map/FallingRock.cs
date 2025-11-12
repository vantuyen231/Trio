using System.Collections;
using UnityEngine;

public class FallingRock : MonoBehaviour
{
    public float fallSpeed;
    public int damage = 1;
    public float lifeTime; 

    private void Start()
    {
        lifeTime = Random.Range(0.5f, 2f);
        StartCoroutine(SelfDestructAfterTime());
    }

    private void Update()
    {
        fallSpeed = Random.Range(2f, 9f);
        transform.Translate(Vector2.down * fallSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player player = collision.GetComponent<Player>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }

            Destroy(gameObject);
        }

    }

    private IEnumerator SelfDestructAfterTime()
    {
        yield return new WaitForSeconds(lifeTime);
        Destroy(gameObject);
    }
}

