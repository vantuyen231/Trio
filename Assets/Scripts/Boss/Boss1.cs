using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Boss1 : BossAbst
{
    protected override void Update()
    {
        base.Update();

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
        sceneTransitions.LoadScene("Game1");
    }
}


