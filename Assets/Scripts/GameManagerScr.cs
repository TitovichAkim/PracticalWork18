using UnityEngine;

public class GameManagerScr : MonoBehaviour
{
    public GameObject deathPanel;
    [SerializeField] private HealthAndLight healthAndLight;
    [SerializeField] private Player player;

    void Start ()
    {
        healthAndLight.playerHealth = player.health;
    }
}
