using UnityEngine;
using UnityEngine.SceneManagement;  

public class SceneTransition : MonoBehaviour
{
    public string sceneToLoad;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene(sceneToLoad); // ← ganti dari SceneTransition
        }
    }
}