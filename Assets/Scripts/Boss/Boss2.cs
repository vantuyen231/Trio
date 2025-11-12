using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss2 : BossAbst
{
    protected override void Update()
    {
        base.Update();
        if (Time.time >= nextSkillTime)
        {
            this.UseSkill();
        }

    }


    protected virtual void ShootInTriangle()
    {
        if (player != null)
        {
            Vector3 direction = (player.transform.position - shotPoint.position).normalized;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            float[] spreadAngles = { -15f, 0f, 15f };

            foreach (float offset in spreadAngles)
            {
                float finalAngle = angle + offset;
                Vector3 dir = new Vector3(Mathf.Cos(finalAngle * Mathf.Deg2Rad), Mathf.Sin(finalAngle * Mathf.Deg2Rad), 0);
                GameObject bullet = Instantiate(bossBulletPrefabs, shotPoint.position, Quaternion.identity);
                bullet.AddComponent<BossBullet>().SetMovementDirection(dir * speedSimpleBullet);
            }
        }
    }

    protected override void PickRandomAttack()
    {
        int randomSkill = Random.Range(0, 3);
        switch (randomSkill)
        {
            case 0:
                this.ShootStraight();
                break;
            case 1:
                this.ShootInCircle();
                break;
            case 2:
                this.ShootInTriangle();
                break;
        }
    }

    protected override void BossDie()
    {
        sceneTransitions.LoadScene("Game2");
    }
}
