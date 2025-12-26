using UnityEngine;

public class SimpleMobAI : MonoBehaviour
{
    public Transform target;
    public float speed = 2f;
    public float followRange = 10f;

    void Update()
    {
        if (target == null) return;
        float d = Vector3.Distance(transform.position, target.position);
        if (d <= followRange)
        {
            Vector3 dir = (target.position - transform.position).normalized;
            dir.y = 0;
            transform.position += dir * speed * Time.deltaTime;
            transform.LookAt(new Vector3(target.position.x, transform.position.y, target.position.z));
        }
    }
}
