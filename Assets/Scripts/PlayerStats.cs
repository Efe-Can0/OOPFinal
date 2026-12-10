// DATA CLASS: a normal C# class (NOT a MonoBehaviour).
// It only holds data about the player.
public class PlayerStats
{
    // private fields: nobody outside can change them
    private string playerName;
    private float speed;
    private int maxHealth;

    // read-only properties: others can read the values, but not change them
    public string PlayerName { get { return playerName; } }
    public float Speed { get { return speed; } }
    public int MaxHealth { get { return maxHealth; } }

    // constructor with parameters: runs when we write "new PlayerStats(...)"
    public PlayerStats(string playerName, float speed, int maxHealth)
    {
        this.playerName = playerName;
        this.speed = speed;
        this.maxHealth = maxHealth;
    }
}
