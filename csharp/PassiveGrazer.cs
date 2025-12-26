using UnityEngine;

// Passive grazer: wanders in herds, grazes grass blocks, and flees players.
public class PassiveGrazer : MobBase
{
    public float detectionRange = 10f;
    public float fleeRange = 3f;
    public float grazeRange = 1.5f;
    public float wanderRadius = 6f;
    public float grazeCooldown = 5f;

    private Vector3 wanderTarget;
    private float grazeTimer = 0f;

    void Start()
    {
        health = maxHealth;
        ChooseWander();
    }

    void Update()
    {
        if (target == null) target = GameObject.FindWithTag("Player")?.transform;
        grazeTimer -= Time.deltaTime;

        // flee if player gets too close
        if (target != null && Vector3.Distance(transform.position, target.position) <= fleeRange)
        {
            Vector3 away = transform.position - target.position;
            Move(away);
            return;
        }

        // herd behavior: stay near other grazers (simple cohesion)
        Vector3 cohesion = Vector3.zero;
        int count = 0;
        foreach (var other in FindObjectsOfType<PassiveGrazer>())
        {
            if (other == this) continue;
            float d = Vector3.Distance(transform.position, other.transform.position);
            if (d < 8f)
            {
                cohesion += other.transform.position;
                count++;
            }
        }
        if (count > 0)
        {
            cohesion /= count;
            Vector3 toCenter = cohesion - transform.position;
            Move(toCenter * 0.3f);
        }

        // graze if grass nearby
        if (grazeTimer <= 0f)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, grazeRange);
            foreach (var h in hits)
            {
                // approximate block position under collider
                Vector3 p = h.transform.position;
                Vector3 check = new Vector3(Mathf.Floor(p.x), Mathf.Floor(p.y), Mathf.Floor(p.z));
                if (VoxelWorld.GetBlockAtWorld(check) == Block.Grass)
                {
                    VoxelWorld.SetBlockAtWorld(check, Block.Dirt);
                    grazeTimer = grazeCooldown;
                    return;
                }
            }
        }

        // wander
        if (Vector3.Distance(transform.position, wanderTarget) < 1f)
        {
            ChooseWander();
        }
        Move(wanderTarget - transform.position);
    }

    void ChooseWander()
    {
        Vector2 r = Random.insideUnitCircle * wanderRadius;
        wanderTarget = transform.position + new Vector3(r.x, 0, r.y);
    }

    public override void Die()
    {
        Debug.Log(name + " died (grazer)");
        SpawnDrops();
        base.Die();
    }

    protected override void SpawnDrops()
    {
        // drop leather and meat sometimes
        if (Random.value < 0.6f)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.transform.position = transform.position + Vector3.up * 0.5f;
            var di = go.AddComponent<DropItem>();
            di.itemType = Item.Leather;
        }
        if (Random.value < 0.8f)
        {
            var go2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go2.transform.position = transform.position + Vector3.up * 0.2f;
            var di2 = go2.AddComponent<DropItem>();
            di2.itemType = Item.Meat;
        }
    }
}
