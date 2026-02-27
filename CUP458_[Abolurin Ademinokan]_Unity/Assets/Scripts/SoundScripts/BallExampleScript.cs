using System.Collections;
using UnityEngine;

public class BallExampleScript : MonoBehaviour
{
    public ParticleSystem ps;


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
            GetComponent<SfxPlayer>().PlaySFX();
            // Destroy(gameObject);

            // If you test it, the sound will not play because we're destroyin the object.
            ps.Play();
            GetComponent<MeshRenderer>().enabled = false;
            GetComponent<Collider>().enabled = false;
            StartCoroutine(DelayDestroy());
        }
    }

    private IEnumerator DelayDestroy()
    {
        yield return new WaitForSeconds(1f);
        Destroy(transform.parent.gameObject); // Destroy the parent object after the delay
    }


}
