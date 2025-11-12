using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss3 : BossAbst
{
    private bool hasStartedTeleport = false;

    protected override void Update()
    {
        base.Update();

    }

    protected override void Stage2()
    {
        base.Stage2();
        if (!hasStartedTeleport)
        {
            hasStartedTeleport = true;
            InvokeRepeating(nameof(TeleportSkill), 2f, 15f);
        }
    }



    protected virtual void TeleportSkill()
    {
        if (health > 0 && isStage2)
        {
            Vector3 randomOffset = new Vector3(Random.Range(-4f, 4f), Random.Range(-4f, 4f), 0);
            transform.position = player.transform.position + randomOffset;

        }
    }


    protected override void PickRandomAttack()
    {
        int randomSkill = Random.Range(0, 2);
        switch (randomSkill)
        {
            case 0:
                this.ShootStraight();
                break;
            case 1:
                this.ShootInCircle();
                break;
        }
    }

    protected override void BossDie()
    {
        sceneTransitions.LoadScene("ScoreAndName");
    }
}
