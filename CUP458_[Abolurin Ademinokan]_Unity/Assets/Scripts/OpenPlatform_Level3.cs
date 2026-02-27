using UnityEngine;

public class OpenPlatform_Level3 : MonoBehaviour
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
            // This is to increase both collectable counts and teleport to the next level
            if(Game_Manager.Instance.Score_Rock_3 == 4)
            {
                Game_Manager.Instance.Score_Rock_3 += 1;
            }
           
        }
    }
}
