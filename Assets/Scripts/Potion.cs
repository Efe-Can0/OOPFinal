using UnityEngine;

// INCREASES the value: a green potion that heals the player once.
public class Potion : MonoBehaviour
{
    [SerializeField] private int healAmount = 25;

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null && player.IsAlive)
        {
            player.Health = player.Health + healAmount;   // the guard stops it at max
            Debug.Log("Potion! Health is now " + player.Health);

            Destroy(gameObject);   // the potion is used up
        }
    }
}
