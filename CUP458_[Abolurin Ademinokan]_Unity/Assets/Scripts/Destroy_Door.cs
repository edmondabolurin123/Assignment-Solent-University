using UnityEngine;

public class Destroy_Door : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Game_Manager.Instance.Score_Rock_3 == 5)
        {
            Debug.Log("Door Opened!");
            Destroy(gameObject);
        }
    }
}
