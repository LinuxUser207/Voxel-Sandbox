using UnityEngine;

public abstract class MobBase : MonoBehaviour
{
    public float maxHealth = 20f;
    public float health = 20f;
    public float moveSpeed = 2f;
    public float turnSpeed = 10f;

    protected Transform target;
    protected CharacterController cc;

    protected virtual void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (cc == null) cc = gameObject.AddComponent<CharacterController>();
    }

    public virtual void Init(Transform targetTransform)
    {
        target = targetTransform;
    }

    public virtual void TakeDamage(float amt)
    {
        health -= amt;
        if (health <= 0) Die();
    }

    public virtual void Die()
    {
        // notify server
        _ = NotifyDeath();
        // spawn drops
        SpawnDrops();
        // simple destroy; subclasses can override to drop items
        Destroy(gameObject);
    }

    private async Task NotifyDeath()
    {
        // assume mob has an id; for now, just log
        Debug.Log("Mob died, notify server (stub)");
        // in a full impl, mobs would have server-assigned ids
    }

    protected virtual void SpawnDrops()
    {
        // default: nothing; subclasses override
    }

    protected void Move(Vector3 dir)
    {
        if (dir.sqrMagnitude > 0.001f)
        {
            Vector3 move = dir.normalized * moveSpeed * Time.deltaTime;
            if (cc != null) cc.Move(move);
            else transform.position += move;
            var look = dir; look.y = 0;
            if (look.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), Time.deltaTime * turnSpeed);
        }
    }
}
