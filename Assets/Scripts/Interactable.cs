using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] protected int amount;
    [SerializeField] private bool destroyAfterUse;

    protected void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();

        if (player == null || !player.IsAlive)
        {
            return;
        }

        Apply(player);

        if (destroyAfterUse)
        {
            Destroy(gameObject);
        }
    }

    protected virtual void Apply(Player player)
    {
    }
}
