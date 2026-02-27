using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using System.Collections;

public class Collectable_Script_Level3 : MonoBehaviour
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
            // Destroy(gameObject); // Destroy after collecting the Collectable
            // SceneManager.LoadScene("level 1");
            Game_Manager.Instance.Score_Rock_3 += 1;
            Game_Manager.Instance.RocksCollectedLevel_3();

            GetComponent<SfxPlayer>().PlaySFX();
            // Destroy(gameObject);

            ps.Play();
            GetComponent<MeshRenderer>().enabled = false;
            GetComponent<Collider>().enabled = false;
            StartCoroutine(DelayedDestroy());

            if (Game_Manager.Instance.Score_Rock_3 == 4)
            {
                Debug.Log("Number of rocks completed!");
            }

        }
    }

    private IEnumerator DelayedDestroy()
    {
        yield return new WaitForSeconds(1f);
        Destroy(transform.parent.gameObject);
    }

}
