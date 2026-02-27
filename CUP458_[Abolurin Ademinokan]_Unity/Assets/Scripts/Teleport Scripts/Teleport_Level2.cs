using UnityEngine;

public class Teleport_Level2 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (Game_Manager.Instance.Score_Rock_2 == 4 && Game_Manager.Instance.Score_Humanoid_2 == 4)
            {
                Debug.Log("You're going to the next level");

                // This is to increase both collectable counts and teleport to the next level
                Game_Manager.Instance.Score_Rock_2 += 1;
                Game_Manager.Instance.Score_Humanoid_2 += 1;
            }
        }
    }

}
