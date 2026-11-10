using UnityEngine;

public class CameraFolow : MonoBehaviour
{
    [SerializeField] private Vector3 _camOffset;
    [SerializeField] private Transform _FocusPoint;
    [SerializeField] private Transform _player;
    [SerializeField] private float _reactivity;
    private Camera _cam;
    private bool _Aim;
    private void Awake()
    {
        _cam = Camera.main;
        _Aim = true;
    }
    private void Update()
    {
        // clique droite pour viser
        //if (Input.GetMouseButtonDown(1))
        //{
        //    _Aim = true;
        //}
        //if (Input.GetMouseButtonUp(1))
        //{
        //    _Aim = false;
        //}
    }

    private void LateUpdate()
    {
        if (_Aim)
        {
            Plane plane = new Plane(Vector3.up, _player.position);
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (plane.Raycast(ray, out float distance))
            {
                Vector3 mouseWorldPos = ray.GetPoint(distance);
                _FocusPoint.position = (_player.position + mouseWorldPos) / 2f;
            }

            Vector3 posTarget = _FocusPoint.transform.position + _camOffset;
            _cam.transform.position = Vector3.Lerp(_cam.transform.position, posTarget, Time.deltaTime * _reactivity);
        }
        else
        {
            Vector3 posTarget = _player.position + _camOffset;
            _cam.transform.position = Vector3.Lerp(_cam.transform.position, posTarget, Time.deltaTime * _reactivity);
        }

        
        
        //Mathf.Lerp(_cam.transform.position.y, posTarget.y, Time.deltaTime);
        //Mathf.Lerp(_cam.transform.position.z, posTarget.z, Time.deltaTime);
    }

}
