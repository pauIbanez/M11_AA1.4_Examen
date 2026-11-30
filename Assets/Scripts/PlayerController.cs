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
        Move();
    }

    private void Move()
    {

        Vector3 dir = InputManager.input.Player.Move.ReadValue<Vector2>().normalized;
        transform.Translate(new Vector3(dir.x, 0, dir.y) * speed * Time.deltaTime);
    }
}
