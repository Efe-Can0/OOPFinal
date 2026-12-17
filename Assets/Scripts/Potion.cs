using UnityEngine;

public class Potion : Interactable
{
    protected override void Apply(Player player)
    {
        player.Health = player.Health + amount;
        Debug.Log("Potion! Health is now " + player.Health);
    }
}
