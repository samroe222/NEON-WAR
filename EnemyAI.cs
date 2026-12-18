using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public EnergyWallet wallet;
    public float health = 65f;
    float nextHit;

    void Update()
    {
        if (!player) return;
        Vector3 d = player.position - transform.position;
        d.y = 0;
        if (d.magnitude > 1.7f)
        {
            transform.position += d.normalized * 2.1f * Time.deltaTime;
            if (d.sqrMagnitude > .05f) transform.rotation = Quaternion.LookRotation(d);
        }
        else if (Time.time > nextHit)
        {
            nextHit = Time.time + 1.4f;
            var hp = player.GetComponent<PlayerHealth>();
            if (hp) hp.TakeDamage(8);
        }
    }

    public void TakeDamage(float amount)
    {
        health -= amount;
        if (health <= 0)
        {
            if (wallet) wallet.Add(10);
            Destroy(gameObject);
        }
    }
}
