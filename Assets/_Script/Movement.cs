using System;
using UnityEngine;

public class Movement : MonoBehaviour
{ 
    [SerializeField] private Vector3 _mouvementVector = Vector3.zero;
    private Vector3 _startPosition;
    [SerializeField] private float _distance;
    [SerializeField] private float _speed;


    void Awake()
    {
        _startPosition = transform.position;
        
    }

    // Update is called once per frame
    void Update()
    {
        float offset = Mathf.PingPong(Time.time*_speed, _distance);
        transform.position = _startPosition + _mouvementVector * offset;
        
    }
}
