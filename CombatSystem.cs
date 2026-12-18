using UnityEngine;

public class CombatSystem : MonoBehaviour
{
    public Transform owner;
    public Vector3 fireOrigin = new Vector3(0,1.4f,.8f);
    public float meleeDamage = 25f;
    public float projectileDamage = 20f;
    float nextAttack;

    public void Attack()
    {
        if (Time.time < nextAttack) return;
        nextAttack = Time.time + .45f;
        Collider[] hits = Physics.OverlapSphere(transform.position + transform.forward * 1.2f + Vector3.up, 1.5f);
        foreach (var hit in hits)
        {
            var enemy = hit.GetComponent<EnemyAI>();
            if (enemy) enemy.TakeDamage(meleeDamage);
        }
    }

    public void Shoot()
    {
        var orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        orb.name = "Energy Bolt";
        orb.transform.position = transform.position + transform.forward * fireOrigin.z + Vector3.up * fireOrigin.y;
        orb.transform.localScale = Vector3.one * .28f;
        orb.GetComponent<Renderer>().material = new Material(Shader.Find("Standard")) { color = Color.cyan };
        var rb = orb.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.velocity = transform.forward * 17f;
        orb.AddComponent<EnergyBolt>().damage = projectileDamage;
        Destroy(orb, 3f);
    }
}

public class EnergyBolt : MonoBehaviour
{
    public float damage;
    void OnCollisionEnter(Collision c)
    {
        var enemy = c.collider.GetComponent<EnemyAI>();
        if (enemy) enemy.TakeDamage(damage);
        Destroy(gameObject);
    }
}
