using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Activator : MonoBehaviour
{
    [SerializeField]
    float delay = 1f;

    MeshCollider meshCollider;

    // Start is called before the first frame update
    void Start()
    {
        meshCollider = this.GetComponent<MeshCollider>();   
    }

    // Update is called once per frame
    void Update()
    {
        delay -= Time.deltaTime;
        if(delay < 0f) { meshCollider.enabled = true; }
    }
}
