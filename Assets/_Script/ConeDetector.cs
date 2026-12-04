using UnityEngine;
using System.Collections.Generic;

public class ConeDetector : MonoBehaviour
{
    [SerializeField] private Transform _player;
    [SerializeField] private List<Transform> _playerView;
    [SerializeField] private Transform _gardView;

    [SerializeField] private float maxDistance;
    [SerializeField] private float angleCone;
    private float cosAngleCone;

    [SerializeField] LayerMask layerMask;

    private int _nbViewRay;

    private EnemyController _enemyController;

    private Vector3 _lastPlayerKnowPos;

    private void Awake()
    {
        _enemyController = GetComponent<EnemyController>();

        if (_player == null)
        {
            _player = GetComponent<Transform>();
        }
        cosAngleCone = Mathf.Cos(angleCone * Mathf.Deg2Rad);
    }
    private void Update()
    {
        //Debug.Log(IsDetected());
        if (IsDetected())
        {
            _enemyController.SearchForPlayer(_lastPlayerKnowPos);
        }


    }

    public bool IsDetected()
    {
        _nbViewRay = 0;
        for (int i = 0; i < _playerView.Count; i++)
        {
            Vector3 toTarget = _playerView[i].position - _gardView.position;
            Vector3 flatToTarget = new Vector3(toTarget.x, 0f, toTarget.z);
            Vector3 flatForward = new Vector3(transform.forward.x, 0f, transform.forward.z);

            Debug.DrawRay(transform.position, flatForward * 6, Color.red);

            if (flatToTarget.sqrMagnitude < maxDistance * maxDistance)
            {
                flatToTarget.Normalize();
                flatForward.Normalize();

                float produitScalair = flatForward.x * flatToTarget.x + flatForward.y * flatToTarget.y + flatForward.z * flatToTarget.z;

                if (produitScalair > cosAngleCone)
                {
                    Vector3 dirToTarget = toTarget.normalized;
                    bool murEntreDeux = Physics.Raycast(_gardView.position, dirToTarget, toTarget.magnitude, layerMask);
                    Debug.DrawRay(_gardView.position, dirToTarget * toTarget.magnitude, murEntreDeux ? Color.red : Color.green);
                    if (!murEntreDeux)
                    {
                        _nbViewRay += 1;
                    }
                }
            }
        }

        float c = (float)_nbViewRay / _playerView.Count;
        _lastPlayerKnowPos = _player.position;
        return c >= 0.5f;
    }
}