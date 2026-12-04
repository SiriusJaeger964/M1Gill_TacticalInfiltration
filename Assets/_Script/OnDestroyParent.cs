using System;
using UnityEngine;

public class OnDestroyParent : MonoBehaviour
{
    [SerializeField] private GameObject _objectToDestroy;
    private void Awake()
    {
        if ( _objectToDestroy == null)
        {
            _objectToDestroy = transform.parent.gameObject;
        }
    }
    private void OnDestroy()
    {
        Destroy(_objectToDestroy);
    }
}
