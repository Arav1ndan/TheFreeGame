using UnityEngine;
using UnityEngine.AI;

public enum EnemyState { IDLE, CHASE, ATTACK, RETREAT }
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private NavMeshAgent m_agent;
    [SerializeField] private Transform _target;
    [SerializeField] private float AttackDistance = 1f;
    [SerializeField] private float ReatreatDistance = 3f;
    [SerializeField] private float LowHealthThreshould = 50;

    
    public void Initialize(Transform target)
    {
        _target = target;
    }
    private void Awake()
    {
        m_agent = GetComponent<NavMeshAgent>();
    }
    private void Update()
    {
        if (_target == null) return;
        
        m_agent.SetDestination(_target.position);
    }

}
