using UnityEngine;
using UnityEngine.SceneManagement;

public class KillOnDeathLine : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene("DeathMenu");
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
