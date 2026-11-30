using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerController : MonoBehaviour
{
    public float speed;
    public float speedRotation;
    public Transform target;

    private void Start()
    {

    }
    void Update()
    {
        UpdateTarget();
        Move();
    }

    private void Move()
    {

        Vector3 dir = InputManager.input.Player.Move.ReadValue<Vector2>().normalized;
        transform.position += (new Vector3(dir.x, 0, dir.y) * speed * Time.deltaTime);
    }

    private void UpdateTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length == 0) target = transform;

        float closestDist = float.MaxValue;
        foreach (GameObject enemy in enemies) // No checko isDead 
        {
            if(target == null)
            {
                target = enemy.transform;
                continue;
            }
            float dist = Vector3.Distance(transform.position, enemy.transform.position);

            if (dist < closestDist)
            {
                closestDist = dist;
                target = enemy.transform;
            }
        }



        if (!target) return;
        Vector3 relativePos = target.position - transform.position;
        Quaternion toRotation = Quaternion.LookRotation(relativePos);
        transform.rotation = Quaternion.Lerp(transform.rotation, toRotation, 1 * Time.deltaTime);
    }
}
