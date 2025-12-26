using UnityEngine;

// A configurable hostile mob inspired by common voxel-sandbox behaviors.
// Behaviors: Idle -> Wander -> Chase -> Attack. This is an original implementation,
// not a copy of any proprietary mob.
public class HostileWalker : MobBase
{
    public float detectionRange = 12f;
    public float attackRange = 1.5f;
    public float wanderRadius = 5f;
    public float attackCooldown = 1.2f;
    public float damage = 4f;

    private enum State { Idle, Wander, Chase, Attack }
    private State state = State.Idle;

    private Vector3 wanderTarget;
    private float stateTimer = 0f;
    private float lastAttack = -999f;

    void Start()
    {
        health = maxHealth;
    }

    void Update()
    {
        if (target == null) target = GameObject.FindWithTag("Player")?.transform;

        float dt = Time.deltaTime;
        stateTimer -= dt;

        float distToPlayer = target == null ? float.MaxValue : Vector3.Distance(transform.position, target.position);

        switch (state)
        {
            case State.Idle:
                if (distToPlayer <= detectionRange) state = State.Chase;
                else if (stateTimer <= 0f) { state = State.Wander; ChooseWander(); }
                break;
            case State.Wander:
                Move(wanderTarget - transform.position);
                if (Vector3.Distance(transform.position, wanderTarget) < 0.5f) { state = State.Idle; stateTimer = Random.Range(1f, 3f); }
                if (distToPlayer <= detectionRange) state = State.Chase;
                break;
            case State.Chase:
                if (distToPlayer <= attackRange) { state = State.Attack; }
                else if (distToPlayer > detectionRange * 1.2f) { state = State.Idle; stateTimer = 2f; }
                else Move((target.position - transform.position));
                break;
            case State.Attack:
                if (distToPlayer > attackRange + 0.5f) { state = State.Chase; }
                else
                {
                    if (Time.time - lastAttack >= attackCooldown)
                    {
                        lastAttack = Time.time;
                        DoAttack();
                    }
                }
                break;
        }
    }

    void ChooseWander()
    {
        Vector2 r = Random.insideUnitCircle * wanderRadius;
        wanderTarget = transform.position + new Vector3(r.x, 0, r.y);
    }

    void DoAttack()
    {
        // simple ray check to apply damage to player if in range
        if (target == null) return;
        if (Vector3.Distance(transform.position, target.position) <= attackRange + 0.5f)
        {
            var player = target.GetComponent<PlayerController>();
            // we don't have a Player health system; log instead
            Debug.Log($"{name} attacked player for {damage} damage (stub)");
        }
    }

    public override void Die()
    {
        // spawn simple drops
        Debug.Log(name + " died and dropped loot");
        SpawnDrops();
        base.Die();
    }

    protected override void SpawnDrops()
    {
        // drop meat occasionally
        if (Random.value < 0.75f)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.transform.position = transform.position + Vector3.up * 0.5f;
            var di = go.AddComponent<DropItem>();
            di.itemType = Item.Meat;
        }
    }
}
