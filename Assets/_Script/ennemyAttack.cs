using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class ennemyAttack : MonoBehaviour
{
    [SerializeField] private GameObject _loseCanva;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _loseCanva.SetActive(true);
            other.transform.gameObject.SetActive(false);
            StartCoroutine("ReturnMenu");
        }
    }

    IEnumerator ReturnMenu()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("Menu");

    }
}
