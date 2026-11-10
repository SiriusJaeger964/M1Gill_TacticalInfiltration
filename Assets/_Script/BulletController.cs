using UnityEngine;

public class BulletController : MonoBehaviour
{
    [SerializeField] private float _bulletSpeed = 5f;
    [SerializeField] private LayerMask _hitMask;
    [Tooltip("Angle d'impact (0 = perpendiculaire au mur). Au-dessus : rebond, en dessous : traverse.")]
    [SerializeField] private float _ricochetAngle = 60f;

    private Vector3 _direction;

    private void Start()
    {
        _direction = transform.forward;
    }

    private void FixedUpdate()
    {
        float step = _bulletSpeed * Time.fixedDeltaTime;

        if (Physics.Raycast(transform.position, _direction, out RaycastHit hit, step, _hitMask))
        {
            float angle = Vector3.Angle(-_direction, hit.normal);

            if (angle >= _ricochetAngle)
            {
                // Rebond
                _direction = Vector3.Reflect(_direction, hit.normal);
                transform.position = hit.point + hit.normal * 0.01f;
                transform.forward = _direction;
                return;
            }
            step = step / 2;
            Destroy(gameObject, 1);
            // Sinon : traverse, on continue tout droit
        }

        transform.position += _direction * step;
    }
}