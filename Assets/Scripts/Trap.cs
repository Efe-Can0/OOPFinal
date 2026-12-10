using UnityEngine;

// DECREASES the value: a red trap that hurts the player.
public class Trap : MonoBehaviour
{
    [SerializeField] private int damage = 20;

    // Unity calls this when something enters the trap's trigger collider
    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            player.Health = player.Health - damage;   // the guard stops it at 0
            Debug.Log("Trap! Health is now " + player.Health);

            if (!player.IsAlive)
            {
                Debug.Log("Game Over");
            }
        }
    }
}
