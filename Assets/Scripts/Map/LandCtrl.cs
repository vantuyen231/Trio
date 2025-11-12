using UnityEngine;

public class LandCtrl : MonoBehaviour
{
    public Player playerScript;
    public float speedMultiplier = 2f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            player.EnterLand(speedMultiplier);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            player.ExitLand(); 
        }
    }
}
