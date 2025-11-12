using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [SerializeField] protected float speed;
    [SerializeField] protected float speedMultiplier = 1f;
    [SerializeField] protected int landZoneCount = 0;
    [SerializeField] protected Rigidbody2D rb;
    [SerializeField] protected Vector2 moveAmount;
    [SerializeField] protected Animator anim;
    [SerializeField] protected bool isFacingRight = true;
    [SerializeField] protected Transform weaponHolder;
    [SerializeField] protected float damageCooldown = 1f;
    [SerializeField] protected float lastDamageTime = -999f;

    [SerializeField] protected Weapon defaultWeapon;
    [SerializeField] protected Weapon currentWeapon;
    [SerializeField] protected int health;

    [SerializeField] protected Image[] hearts;
    [SerializeField] protected Sprite fullHeart;
    [SerializeField] protected Sprite emptyHeart;

    [SerializeField] protected Animator hurtAnim;

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private int score = 0;

    private SceneTransition sceneTransitions;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        //weaponHolder = transform.Find("Weapon Holder");
        sceneTransitions = FindObjectOfType<SceneTransition>();
        ChangeWeapon(defaultWeapon);
        UpdateScoreText();
    }

    private void Update()
    {
        //this.MovePlayer();
    }

    private void FixedUpdate()
    {
        this.MovePlayer();
        rb.MovePosition(rb.position + moveAmount * Time.deltaTime);
    }

    private void MovePlayer()
    {
        Vector2 moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        moveAmount = moveInput.normalized * speed * speedMultiplier;
        if (moveInput != Vector2.zero)
        {
            anim.SetBool("isRuning", true);
            if (moveInput.x > 0 && isFacingRight)
            {
                Flip();
            }
            else if (moveInput.x < 0 && !isFacingRight)
            {
                Flip();
            }
        }
        else
        {
            anim.SetBool("isRuning", false);
        }
    }
    void Flip()
    {
        isFacingRight = !isFacingRight;
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
        weaponHolder.localScale = new Vector3(weaponHolder.localScale.x * -1, weaponHolder.localScale.y, weaponHolder.localScale.z);
    }


    public void TakeDamage(int amount)
    {
        if (Time.time - lastDamageTime < damageCooldown)
        {
            return;
        }
        lastDamageTime = Time.time;
        health -= amount;
        UpdateHealthUI(health);
        hurtAnim.SetTrigger("hurt");
        if (health <= 0)
        {
            Destroy(gameObject);
            sceneTransitions.LoadScene("Lose");
        }

    }

    public void ChangeWeapon(Weapon weaponToEquip)
    {
        if (currentWeapon != null)
        {
            Destroy(currentWeapon.gameObject);
        }
        currentWeapon = Instantiate(weaponToEquip, weaponHolder.position, weaponHolder.rotation, weaponHolder);
        currentWeapon.playerScript = this;
    }

    public void SwitchToDefaultWeapon()
    {
        ChangeWeapon(defaultWeapon);
    }

    void UpdateHealthUI(int currentHealth)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHealth)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
        }
    } 

    public void Heal(int healAmount)
    {
        if(health + healAmount >5)
        {
            health = 5; 
        }
        else
        {
            health += healAmount;
        }
        UpdateHealthUI(health);
    }

    public void EnterLand(float multiplier)
    {
        landZoneCount++;
        speedMultiplier = multiplier;
    }

    public void ExitLand()
    {
        landZoneCount--;
        if (landZoneCount <= 0)
        {
            speedMultiplier = 1f;
            landZoneCount = 0;
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        if (ManagerGame.Instance != null)
        {
            ManagerGame.Instance.AddScore(amount);
        }
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        if (scoreText == null)
            scoreText = GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();

        string playerName = ManagerGame.Instance != null ? ManagerGame.Instance.playerName : "Player";
        int totalScore = ManagerGame.Instance != null ? ManagerGame.Instance.totalScore : score;

        scoreText.text = "Name: " + playerName + ";"+" Score: " + totalScore;
    }


}
