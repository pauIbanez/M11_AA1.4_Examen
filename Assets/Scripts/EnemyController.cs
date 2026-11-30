using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyController : MonoBehaviour
{
    public float speedRotation;
    public float speed;
    public float stoppingDistance;
    public Transform player;
    public Animator animator;

    public event Action<EnemyController> OnDeath;

    private void Awake()
    {
        animator.applyRootMotion = true;
    }
    private void Update()
    {
        if (!player) return;
        Vector3 relativePos = player.position - transform.position;
        Quaternion toRotation = Quaternion.LookRotation(relativePos);
        transform.rotation = Quaternion.Lerp(transform.rotation, toRotation, 1 * Time.deltaTime);

        Move();
    }

    void Move()
    {
        Vector3 relativePos = player.position - transform.position;

        float vel = speed;
        if (Vector3.Distance(player.position, transform.position) < stoppingDistance) vel = relativePos.magnitude; // Correct is lerp speed with the proportion of distance by 3 as time
        animator.SetFloat("Velocity", Mathf.Clamp(vel, 0, speed)); // Ta feo y costoso
    }

    public void Kill()
    {
        GetComponent<Rigidbody>().isKinematic = true;
        animator.enabled = false;
        GetComponent<Collider>().enabled = false;

        Rigidbody[] rbs = GetComponentsInChildren<Rigidbody>(true);
        Debug.Log(rbs.Length);
        foreach (var rb in rbs)
        {
            rb.isKinematic = false;
        }
        OnDeath?.Invoke(this);
        Destroy(this);
    }


}
