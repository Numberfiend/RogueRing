using UnityEngine;
using Unity.AI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
public class MotionTrackerV2 : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float detectionRad = 25f;
    [SerializeField] private float movementThreshold = 0.1f;

    [Header("Radar")]
    [SerializeField] private float radarInterval = 5f;

    public List<Transform> trackedEnemies { get; private set; } = new();
    private readonly HashSet<Transform> detectedEnemies = new();
    private readonly HashSet<Transform> checkedEnemies = new();
    

    void Start()
    {
        StartCoroutine(RadarScan());
    }

    private IEnumerator RadarScan()
    {
        while (true)
        {
            ScanEnemies();
            yield return new WaitForSeconds(radarInterval);
        }
    }

    private void ScanEnemies()
    {
        detectedEnemies.Clear();
        checkedEnemies.Clear();

        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRad);

        foreach (Collider hit in hits)
        {
            EnemyHealth health = hit.GetComponentInParent<EnemyHealth>();
            if (health == null || health.IsDead) continue;

            Transform enemy = health.transform;
            if (!checkedEnemies.Add(enemy)) continue;

            if (GetSpeed(enemy) <= movementThreshold) continue;

            detectedEnemies.Add(enemy);

            if (!trackedEnemies.Contains(enemy))
            {
                trackedEnemies.Add(enemy);
                Debug.Log($"{enemy.name} on radar");
            }
        }

        trackedEnemies.RemoveAll(enemy =>
        {
            if (enemy == null) return true;
            bool remove = !detectedEnemies.Contains(enemy);
            if (remove) Debug.Log($"{enemy.name} removed from radar");
            return remove;
            
        });
    }

    private static float GetSpeed(Transform enemy)
    {
        NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
        if(agent != null && agent.enabled && agent.isOnNavMesh)
        {
            return agent.velocity.magnitude;
        }
        Rigidbody rb = enemy.GetComponent<Rigidbody>();
        return rb != null ? rb.linearVelocity.magnitude : 0f;
    }

    public List<Transform> GetTrackedEnemies()
    {
        return trackedEnemies;
    }

    public float DetectionRadius => detectionRad;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, detectionRad);
    }
    
}
