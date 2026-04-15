using System;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float chaseRange = 25f, attackRange = 1f, damage = 5f, attacksPerSecond = 1, jumpDelta = .05f;
    
    private GameObject _player = null;
    private NavMeshAgent _agent;
    private PlayerController _playerController;
    private float _nextHit = 0.0f;
    private Animator _anim;
    private float _last = 0f;

    void Start()
    {
        _player = GameObject.FindWithTag("Player");
        _agent = GetComponent<NavMeshAgent>();
        _playerController = _player.GetComponent<PlayerController>();
        _anim = GetComponent<Animator>();
        _last = transform.position.y;
    }

    void Update()
    {
        float vertDelta = transform.position.y - _last;
        if (Vector3.Distance(_player.transform.position, transform.position) < chaseRange)
        {
            _agent.SetDestination(_player.transform.position);
            _anim.SetBool("Chase", true);
        }
        else
        {
            _anim.SetBool("Chase", false);
            _agent.SetDestination(transform.position);
        }
        if (Vector3.Distance(_player.transform.position, transform.position) < attackRange && Time.time > _nextHit)
        {
            _playerController.TakeDamage(damage);
            _nextHit = Time.time + (1/attacksPerSecond);
            _anim.SetTrigger("Attack");
        }
        if (vertDelta > jumpDelta)
        {
            _anim.SetTrigger("JumpNow");
        }
    }
}
