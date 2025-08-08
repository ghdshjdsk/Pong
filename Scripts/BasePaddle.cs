using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasePaddle : MonoBehaviour
{
    public float speed = 20f;
    protected Rigidbody2D _rigidbody2D;

    void Awake()
    {
        _rigidbody2D = this.GetComponent<Rigidbody2D>();
    }
}
