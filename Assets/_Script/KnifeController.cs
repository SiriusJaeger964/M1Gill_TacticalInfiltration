using UnityEngine;

public class KnifeController : MonoBehaviour
{
    private Camera _cam;


    [SerializeField] private LayerMask _wallMask;
    [SerializeField] private GameObject bulletPrefab;

    private void Awake()
    {
        _cam = Camera.main;

    }

    private void Update()
    {
        Ray ray = _cam.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, new Vector3(0f, transform.position.y, 0f));

        if (plane.Raycast(ray, out float rayDistance))
        {
            Vector3 direction = (ray.GetPoint(rayDistance) - transform.position).normalized;
            float distance = 30f;

            if (Physics.Raycast(transform.position, direction, out RaycastHit hit, distance, _wallMask))
                distance = hit.distance;
            
        }
        
        if (Input.GetMouseButtonDown(0))
        {
            Destroy(Instantiate(bulletPrefab, transform.position + transform.forward, transform.rotation), 0.08f);
        }
    }
}