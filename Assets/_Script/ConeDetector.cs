using UnityEngine;
using System.Collections.Generic;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class ConeDetector : MonoBehaviour
{
    [SerializeField] private Transform _player;
    [SerializeField] private List<Transform> _playerView;
    [SerializeField] private Transform _gardView;

    private Vector3 flatToTarget;
    private Vector3 flatForward;
    [SerializeField] private float maxDistance;
    [SerializeField] private float angleCone;
    private float cosAngleCone;

    [SerializeField] LayerMask layerMask;

    private int _nbViewRay;

    private Vector3 _lastPlayerKnowPos;

    private EnemyController EnemyController;


    private void Awake()
    {
        EnemyController = GetComponent<EnemyController>();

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
            EnemyController.SearchForPlayer(_lastPlayerKnowPos);
        }
        
    }

    private bool IsDetected()
    {
        bool isDetectedbool = false;
        _nbViewRay = 0;
        for (int i = 0; i < _playerView.Count; i++)
        {

            Vector3 toTarget = _playerView[i].position - _gardView.position;
            Vector3 flatToTarget = new Vector3(toTarget.x, 0f, toTarget.z);

            Vector3 flatForward = new Vector3(transform.forward.x, 0f, transform.forward.z);



            //Debug.DrawRay(transform.position, flatToTarget);
            Debug.DrawRay(transform.position, flatForward * 6, Color.red);




            if (flatToTarget.sqrMagnitude < maxDistance * maxDistance)
            {
                flatToTarget.Normalize();
                flatForward.Normalize();

                float produitScalair = flatForward.x * flatToTarget.x + flatForward.y * flatToTarget.y + flatForward.z * flatToTarget.z;

                if (produitScalair > cosAngleCone)
                {
                    bool murEntreDeux = Physics.Raycast(_gardView.position, flatToTarget, toTarget.magnitude, layerMask);
                    Debug.DrawRay(_gardView.position, flatToTarget * toTarget.magnitude, murEntreDeux ? Color.red : Color.green);
                    if (murEntreDeux)
                    {
                        //Debug.Log("Mur");

                    }
                    else
                    {
                        //Debug.Log("VUE");
                        _lastPlayerKnowPos = _player.position;
                        _nbViewRay += 1;
                    }

                }
                else
                {
                    //Debug.Log("Hors FOV");
                }

            }
            else
            {
                //Debug.Log("Hors porter");
            }

        }
        float c;
        c = (float)_nbViewRay / _playerView.Count;
        if (c<0.5f)
        {
            isDetectedbool = false;
        }
        else
        {
            isDetectedbool = true;
        }
        return isDetectedbool;

    }
}
