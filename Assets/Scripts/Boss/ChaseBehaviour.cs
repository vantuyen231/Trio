using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class ChaseBehaviour : StateMachineBehaviour
{
    private GameObject player;
    public float speed;
    private bool facingRight = true;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player = GameObject.FindGameObjectWithTag("Player");
        FlipBoss(animator);
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (player != null)
        { 
            animator.transform.position = Vector2.MoveTowards(animator.transform.position, player.transform.position, speed*Time.deltaTime);
            FlipBoss(animator);
        }


    }
 


    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
    }

    public void FlipBoss(Animator animator)
    {
        if (player == null) return;
        float direction = player.transform.position.x - animator.transform.position.x;
        if (direction > 0 && !facingRight)
        {
            facingRight = true;
            animator.transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (direction < 0 && facingRight)
        {
            facingRight = false;
            animator.transform.localScale = new Vector3(1, 1, 1);

        }
    }

}
