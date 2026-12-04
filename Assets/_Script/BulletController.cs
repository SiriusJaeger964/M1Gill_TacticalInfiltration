using UnityEngine;

public class BulletController : MonoBehaviour
{
    private const int EntityLayer = 7;

    [SerializeField] private float _bulletSpeed = 5f;
    [SerializeField] private LayerMask _wallMask;
    [Tooltip("Angle d'impact (0 = perpendiculaire au mur). Au-dessus : rebond, en dessous : la balle est détruite.")]
    [SerializeField] private float _ricochetAngle = 60f;

    private Vector3 _direction;

    private void Start()
    {
        _direction = transform.forward;
    }

    private void FixedUpdate()
    {
        float step = _bulletSpeed * Time.fixedDeltaTime;

        if (Physics.Raycast(transform.position, _direction, out RaycastHit hit, step, _wallMask))
        {
            float angle = Vector3.Angle(-_direction, hit.normal);

            if (angle >= _ricochetAngle)
            {
                _direction = Vector3.Reflect(_direction, hit.normal);
                transform.position = hit.point + hit.normal * 0.01f;
                transform.forward = _direction;
            }
            else
            {
                Destroy(gameObject);
            }

            return;
        }

        transform.position += _direction * step;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer != EntityLayer) return;

        Destroy(other.gameObject);
        Destroy(gameObject);
    }
}