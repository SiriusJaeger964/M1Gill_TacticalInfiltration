using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinTrigger : MonoBehaviour
{
    [SerializeField] private GameObject _winCanva;
    private void Awake()
    {
        _winCanva.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _winCanva.SetActive(true);
            StartCoroutine(ReturnMenu());
            
        }
    }

    IEnumerator ReturnMenu()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("Menu");

    }
}
