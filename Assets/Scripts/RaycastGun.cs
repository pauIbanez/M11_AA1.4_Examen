using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastGun : MonoBehaviour
{
    public LineRenderer line;
    public float lineFadeSpeed;
    public LayerMask mask;
    public float knockbackForce = 10;
    void Update()
    {
        line.startColor = new Color(line.startColor.r, line.startColor.g, line.startColor.b, line.startColor.a - Time.deltaTime * lineFadeSpeed);
        line.endColor = new Color(line.endColor.r, line.endColor.g, line.endColor.b, line.endColor.a - Time.deltaTime * lineFadeSpeed);

        if (InputManager.input.Player.Attack.WasPressedThisFrame())
        {
            line.startColor = new Color(line.startColor.r, line.startColor.g, line.startColor.b, 1);
            line.endColor = new Color(line.endColor.r, line.endColor.g, line.endColor.b, 1);

            line.SetPosition(0, transform.position);
            line.SetPosition(1, transform.position + transform.forward * 1000);

            RaycastHit hit;
            if (Physics.Raycast(transform.position, transform.forward, out hit, 100, mask))
            {
                Debug.Log(hit.rigidbody);
                if (hit.rigidbody) hit.rigidbody.AddForceAtPosition(hit.normal * -knockbackForce, hit.point, ForceMode.Impulse);

                if (hit.collider.tag != "Enemy") return;

                hit.collider.GetComponent<EnemyController>().Kill();
            }
        }
    }
}
