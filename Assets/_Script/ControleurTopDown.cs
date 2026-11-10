using UnityEngine;

[RequireComponent (typeof(Rigidbody))]
public class ControleurTopDown : MonoBehaviour
{
    [SerializeField] private float _speed ;
    [SerializeField] private Rigidbody rb;
    private Vector3 inputVector;

    private Camera _cam;
    private Vector3 _targetPoint;
    private bool _hasTarget;
    [SerializeField]  private float _rotationSpeed;

    [SerializeField]  private LineRenderer _LineLaser;


    [SerializeField] private LayerMask _wallMask;
    private void Awake()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }
        _cam = Camera.main;

        if (_LineLaser == null )
        {
            _LineLaser = GetComponentInChildren<LineRenderer>();
        }
        
    }

    

    private void Update()
    {
        inputVector = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));

        Ray ray = _cam.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, new Vector3(0f, transform.position.y, 0f));


        _hasTarget = plane.Raycast(ray, out float distance);
        if (_hasTarget)
            _targetPoint = ray.GetPoint(distance);
    
    }

    private void FixedUpdate()
    {
        inputVector.Normalize();
        Vector2 normInputVector = inputVector.normalized;
        Vector3 boundedInputVector = Vector3.ClampMagnitude(inputVector, 1f);
        //rb.MovePosition(rb.position + inputVector * _speed);
        rb.linearVelocity = boundedInputVector * _speed;


        if (!_hasTarget) return;

        Vector3 direction = _targetPoint - rb.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, targetRotation, _rotationSpeed * Time.fixedDeltaTime));
    }
}
