using UnityEngine;

public class NPC : MonoBehaviour
{
    int health;

    void Start()
    {
        health = 100;
    }

    public int getHealth()
    {
        return (health);
    }

    public void decreaseHealth(int amount)
    {
        setHealth(health - amount);
    }

    public void setHealth(int amount)
    {
        health = amount;
        Debug.Log(gameObject.name + " health: " + health);
        if (health <= 0)
            destroyNPC();
    }

    void destroyNPC()
    {
        Destroy(gameObject);
    }

    public void hitByOpponent(GameObject g, int amount)
    {
        setHealth(health - amount);
        // the targets (cylinders) also use this script but have no TeamMember, so check first
        TeamMember tm = gameObject.GetComponent<TeamMember>();
        if (tm != null) tm.attack(g);
    }
}
