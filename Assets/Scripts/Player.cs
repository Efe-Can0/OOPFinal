using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private string playerName = "Cube";
    [SerializeField] private float speed = 5f;
    [SerializeField] private int maxHealth = 100;

    private PlayerStats stats;
    private int health;

    public int Health
    {
        get { return health; }
        set
        {
            if (value < 0)
            {
                value = 0;
            }
            if (value > stats.MaxHealth)
            {
                value = stats.MaxHealth;
            }
            health = value;
        }
    }

    public bool IsAlive
    {
        get { return health > 0; }
    }

    private void Start()
    {
        stats = new PlayerStats(playerName, speed, maxHealth);
        Health = stats.MaxHealth;
        Debug.Log(stats.PlayerName + " starts with " + Health + " health");
    }

    private void Update()
    {
        if (!IsAlive)
        {
            return;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(x, 0f, z);
        transform.Translate(move * stats.Speed * Time.deltaTime);
    }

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
