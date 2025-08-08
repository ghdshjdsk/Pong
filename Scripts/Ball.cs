using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    public float speed = 200f;

    public float addSpeed = 10f;
    private Rigidbody2D _rigidbody2D;

    void Awake()
    {
        _rigidbody2D = this.GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        ResetPosition();
    }

    public void ResetPosition()
    {
        _rigidbody2D.transform.position = Vector3.zero;
        _rigidbody2D.velocity = Vector3.zero;

        AddStartingForce();
    }
    private void AddStartingForce()
    {
        float x = Random.value < 0.5f ? 1f : -1.0f;
        float y = Random.value < 0.5f ? Random.Range(-0.5f, -1f)
                                    : Random.Range(0.5f, 1f);
        _rigidbody2D.AddForce(new Vector2(x, y) * speed);
    }

    public void AddForce(Vector2 vector)
    {
        _rigidbody2D.AddForce(vector * addSpeed);
    }
}
