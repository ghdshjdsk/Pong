using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPaddle : BasePaddle
{

    void Update()
    {

    }

    void FixedUpdate()
    {
        _rigidbody2D.AddForce(Vector2.up * Input.GetAxis("Vertical") * speed);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Ball ball = collision.gameObject.GetComponent<Ball>();
        if (ball != null)
        {
            Vector2 normal = collision.GetContact(0).normal;
            ball.AddForce(-normal);
        }
    }
}
