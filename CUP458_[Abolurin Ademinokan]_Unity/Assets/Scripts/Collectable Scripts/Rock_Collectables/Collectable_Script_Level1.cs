using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class Collectable_Script_Level1 : MonoBehaviour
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
            Game_Manager.Instance.Score_Rock_1 += 1;
            Game_Manager.Instance.RocksCollectedLevel_1();

            GetComponent<SfxPlayer>().PlaySFX();
            // Destroy(gameObject);

            ps.Play();
            GetComponent<MeshRenderer>().enabled = false;
            GetComponent<Collider>().enabled = false;
            StartCoroutine(DelayedDestroy());


            if (Game_Manager.Instance.Score_Rock_1 == 4)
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