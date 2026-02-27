using UnityEngine.SceneManagement;
using Unity.VectorGraphics;
using UnityEngine;
// using UnityEngine.SceneManagement;

public class WallCollision : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider collision)
        {
            // Debug.Log("Collision detected with: " + collision.gameObject.name);

        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player collided with the wall!");
            Destroy(collision.gameObject);
            Game_Manager.Instance.respawn += 1;
            SceneManager.LoadScene("Level 3");

        }

        }
}
