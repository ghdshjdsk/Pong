using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComputerPaddle : BasePaddle
{
    public Rigidbody2D ball;

    private void FixedUpdate()
    {
        if (ball.velocity.x > 0)
        {
            if (ball.transform.position.y > this.transform.position.y)
            {
                _rigidbody2D.AddForce(Vector2.up * speed);
            }
            else if (ball.transform.position.y < this.transform.position.y)
            {
                _rigidbody2D.AddForce(Vector2.down * speed);
            }
        }
        else
        {
            if (this.transform.position.y > 0)
            {
                _rigidbody2D.AddForce(Vector2.down * speed);
            }
            else if (this.transform.position.y < 0)
            {
                _rigidbody2D.AddForce(Vector2.up * speed);
            }
        }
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
