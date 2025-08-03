using UnityEngine;



public class EnemyActivator : MonoBehaviour
{
    public GameObject enemy; // Drag your enemy here in Inspector
    public Transform player; // Drag player here in Inspector
    public float activationZ = 10f; // Position to activate

    void Update()
    {
        if (!enemy.activeSelf && player.position.z > activationZ)
        {
            enemy.SetActive(true); // Wake up the enemy
        }
    }
}
