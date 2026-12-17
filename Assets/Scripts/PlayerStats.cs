public class PlayerStats
{
    private string playerName;
    private float speed;
    private int maxHealth;

    public string PlayerName { get { return playerName; } }
    public float Speed { get { return speed; } }
    public int MaxHealth { get { return maxHealth; } }

    public PlayerStats(string playerName, float speed, int maxHealth)
    {
        this.playerName = playerName;
        this.speed = speed;
        this.maxHealth = maxHealth;
    }
}
