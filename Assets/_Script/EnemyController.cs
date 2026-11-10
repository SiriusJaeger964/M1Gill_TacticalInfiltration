using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private bool _isStatic;
    private Vector3 _InitPos;
    private Quaternion _InitRot;
    private NavMeshAgent _agent;

    [SerializeField] private Transform _wayPoint;

    private void Awake()
    {
        _InitRot = transform.rotation;
        _InitPos = transform.position;
        if (_agent == null)
        {
            _agent = GetComponent<NavMeshAgent>();
        }
        if (!_isStatic)
        {
            StartCoroutine(GoToRandom());
        }
    }



    public void SearchForPlayer(Vector3 LastPlayerPos)
    {
        _isStatic = false;
        StopAllCoroutines();
        _agent.updateRotation = true;
        StartCoroutine(Searching(LastPlayerPos));
    }

    IEnumerator Searching(Vector3 LastPlayerPos)
    {
        yield return GoTo(LastPlayerPos);
        yield return LookAround();
        if (_isStatic)
        {
            yield return ReturnInitPos();
        }
        else
        {
            yield return GoToRandom();
        }
        
    }

    IEnumerator GoTo(Vector3 Pos)
    {
        _agent.SetDestination(Pos);
        while (_agent.pathPending || _agent.remainingDistance > _agent.stoppingDistance)
        {
            yield return null;
        }
    }
    IEnumerator GoToRandom()
    {

        int i = Random.Range(0, _wayPoint.childCount);
        yield return null;

        _agent.SetDestination(_wayPoint.transform.GetChild(i).position);
        while (_agent.pathPending || _agent.remainingDistance > _agent.stoppingDistance)
        {
            
            yield return null;
        }
        StartCoroutine(SetRotation(_wayPoint.transform.GetChild(i).rotation));
        yield return new WaitForSeconds(2f);
        yield return LookAround();
        yield return new WaitForSeconds(1f);
        StartCoroutine(GoToRandom());
    }

    IEnumerator LookAround()
    {
        _agent.updateRotation = false;
        float t = 0f;
        while (t < 2f)
        {
            transform.Rotate(0f, 20f * Time.deltaTime, 0f);
            t += Time.deltaTime;
            yield return null;
        }
        while (t < 6f)
        {
            transform.Rotate(0f, -20f * Time.deltaTime, 0f);
            t += Time.deltaTime;
            yield return null;
        }
        _agent.updateRotation = true;
    }

    IEnumerator ReturnInitPos()
    {
        yield return GoTo(_InitPos);
        yield return SetRotation(_InitRot);
    }

    IEnumerator SetRotation(Quaternion Rot)
    {
        _agent.updateRotation = false;
        while (Quaternion.Angle(transform.rotation, Rot) > 0.1f)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Rot, 100f * Time.deltaTime);
            yield return null;
        }
        transform.rotation = Rot;
        _agent.updateRotation = true;
    }
}