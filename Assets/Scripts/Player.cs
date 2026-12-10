using UnityEngine;

// MAIN CHARACTER: the cube the player moves with WASD / arrow keys.
public class Player : MonoBehaviour
{
    // values we set in the Inspector (private, but visible in Unity)
    [SerializeField] private string playerName = "Cube";
    [SerializeField] private float speed = 5f;
    [SerializeField] private int maxHealth = 100;

    private PlayerStats stats;   // object of our data class
    private int health;          // the protected value

    // PROTECTED VALUE: the setter has a guard
    public int Health
    {
        get { return health; }
        set
        {
            if (value < 0)
            {
                value = 0;                 // never below the minimum
            }
            if (value > stats.MaxHealth)
            {
                value = stats.MaxHealth;   // never above the maximum
            }
            health = value;
        }
    }

    // CALCULATED PROPERTY: only get, no field behind it
    public bool IsAlive
    {
        get { return health > 0; }
    }

    // start values are set here (a MonoBehaviour has no constructor)
    private void Start()
    {
        stats = new PlayerStats(playerName, speed, maxHealth);
        Health = stats.MaxHealth;
        Debug.Log(stats.PlayerName + " starts with " + Health + " health");
    }

    // keyboard movement, every frame
    private void Update()
    {
        if (!IsAlive)
        {
            return;   // a dead player cannot move
        }

        float x = Input.GetAxis("Horizontal");   // A/D or left/right
        float z = Input.GetAxis("Vertical");     // W/S or up/down

        Vector3 move = new Vector3(x, 0f, z);
        transform.Translate(move * stats.Speed * Time.deltaTime);
    }

    // simple text on the screen
    private void OnGUI()
    {
        if (stats == null)
        {
            return;
        }

        GUI.Label(new Rect(10, 10, 300, 30), "Health: " + Health + " / " + stats.MaxHealth);
        if (!IsAlive)
        {
            GUI.Label(new Rect(10, 40, 300, 30), "GAME OVER");
        }
    }
}
