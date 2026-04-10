using UnityEngine;
using System.Collections;

public class PSDestroy : MonoBehaviour {

private ParticleSystem particleSystem;

    // Use this for initialization
    void Start () {
        particleSystem = GetComponent<ParticleSystem>();
        if (particleSystem != null)
        {
            Destroy(gameObject, particleSystem.main.duration);
        }
    }
	
	// Update is called once per frame
	void Update () {
	
	}
}
