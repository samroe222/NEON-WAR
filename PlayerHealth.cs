using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int Current { get; private set; }
    void Start() { Current = maxHealth; }
    public void TakeDamage(int amount)
    {
        Current = Mathf.Max(0, Current - amount);
        if (Current == 0) Debug.Log("Player defeated — restart the scene to play again.");
    }
}
