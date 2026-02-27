using UnityEngine.SceneManagement;
using UnityEngine;
using System.Collections;

public class Collectable_Level2 : MonoBehaviour
{

    public ParticleSystem ps;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 180 * Time.deltaTime, 0, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Collectable collected!");
            Game_Manager.Instance.Score_Rock_2 += 1;
            Game_Manager.Instance.RocksCollectedLevel_2();

            GetComponent<SfxPlayer>().PlaySFX();
            // Destroy(gameObject);

            ps.Play();
            GetComponent<MeshRenderer>().enabled = false;
            GetComponent<Collider>().enabled = false;
            StartCoroutine(DelayedDestroy());

            if (Game_Manager.Instance.Score_Rock_2 == 4)
            {
                Debug.Log("Number of rocks completed!");
            }

            if (Game_Manager.Instance.Score_Humanoid_2 == 4)
            {
                Debug.Log("Number of humanoids completed!");
            }
        }
    }
    private IEnumerator DelayedDestroy()
    {
        yield return new WaitForSeconds(1f);
        Destroy(transform.parent.gameObject);
    }

}

