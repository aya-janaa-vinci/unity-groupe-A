using UnityEngine;

// Fait détaler un Cockroach dans les coins sombres quand le joueur s'approche
public class CockroachScuttle : MonoBehaviour
{
    public float fleeDistance = 2.5f;
    public float fleeSpeed = 1.8f;
    public float wanderRadius = 1.2f;

    private Vector3 homePos;
    private Vector3 targetPos;
    private Transform player;

    void Start()
    {
        homePos = transform.position;
        PickNewPoint();
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        float speed = 0.45f;
        if (player != null && Vector3.Distance(transform.position, player.position) < fleeDistance)
        {
            Vector3 away = transform.position - player.position;
            away.y = 0f;
            if (away.sqrMagnitude > 0.001f)
            {
                targetPos = transform.position + away.normalized * 1.5f;
                speed = fleeSpeed;
            }
        }
        else if (Vector3.Distance(transform.position, targetPos) < 0.1f)
        {
            PickNewPoint();
        }

        Vector3 dir = targetPos - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 12f);
            transform.position += dir.normalized * (speed * Time.deltaTime);
        }
    }

    void PickNewPoint()
    {
        Vector2 r = Random.insideUnitCircle * wanderRadius;
        targetPos = homePos + new Vector3(r.x, 0f, r.y);
    }
}
