using UnityEngine;

public class Trap : Interactable
{
    protected override void Apply(Player player)
    {
        player.Health = player.Health - amount;
        Debug.Log("Trap! Health is now " + player.Health);
    }
}
