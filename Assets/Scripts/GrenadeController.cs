using System.Collections;
using System.Collections.Generic;
using Unity.Android.Gradle;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GrenadeController : MonoBehaviour
{
    Rigidbody rb;
    public LayerMask mask;
    public float launchForce;
    public float timer;
    public float radius;
    public float explosionForce;
    public GameObject particles;
    public GameObject grenadePrefab;
    void Start()
    {
        GetComponent<Rigidbody>().rotation = Random.rotation;
        GetComponent<Rigidbody>().AddForce(transform.forward * launchForce);
        Destroy(gameObject, timer);
    }

    void Update()
    {
        
    }

    private void OnDestroy()
    {
        
        Instantiate(particles, transform.position, Quaternion.Euler(Vector3.zero));
        Vector3 explosionPos = transform.position;
        Collider[] colliders = Physics.OverlapSphere(explosionPos, radius);
        foreach (Collider hit in colliders)
        {
            Rigidbody rb = hit.GetComponent<Rigidbody>();
            if (hit.tag == "Enemy") hit.GetComponent<EnemyController>().Kill();
            if (rb != null)
                rb.AddExplosionForce(explosionForce, explosionPos, radius, 3.0f);
        }
    }
}
