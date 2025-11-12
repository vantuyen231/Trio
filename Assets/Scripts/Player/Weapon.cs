using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.UIElements;
using TMPro;

public class Weapon : MonoBehaviour
{
    public Player playerScript;

    public GameObject projectile;
    [SerializeField] protected Transform shotPoint;
    [SerializeField] protected float timeBetweenShots;
    [SerializeField] protected int maxAnmo;
    [SerializeField] protected int currentAnmo;
    [SerializeField] protected bool isDefaultWeapon;
    public GameObject EffectWeapon;
    [SerializeField] protected float timeEf;
    public Transform effectPoint;
    public TextMeshProUGUI anmoText;

    private float shotTime;
    private void Start()
    {

        currentAnmo = maxAnmo;
        UpdateAnmoText();
    }

    void Update()
    {
        RotateGun();
        Shoot();
    }

    public void RotateGun()
    {
        Vector2 direction = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.AngleAxis(angle - 180, Vector3.forward);
        transform.rotation = rotation;

        if (transform.eulerAngles.z > 90 && transform.eulerAngles.z < 270)
            transform.localScale = new Vector3(1, -1, 0);
        else
            transform.localScale = new Vector3(1, 1, 0);
    }

    public void Shoot()
    { 
        if (Input.GetMouseButton(0) && currentAnmo > 0 )
            if (Time.time >= shotTime)
            {
                Instantiate(projectile, shotPoint.position, transform.rotation);
                GameObject effectInstance = Instantiate(EffectWeapon, effectPoint.position, transform.rotation);
                Destroy(effectInstance, timeEf);
                shotTime = Time.time + timeBetweenShots;
                currentAnmo--;
            }
        UpdateAnmoText();
        if (currentAnmo == 0 && !isDefaultWeapon)
        {
            playerScript.SwitchToDefaultWeapon();
        }
    }
    private void UpdateAnmoText()
    {
        if (anmoText == null) 
            anmoText = GameObject.Find("CurrentAmmo").GetComponent<TextMeshProUGUI>();
        anmoText.text = "Bullet:"+ currentAnmo+ "/"+ maxAnmo;

    }
}
