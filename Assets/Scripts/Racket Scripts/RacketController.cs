using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RacketController : MonoBehaviour
{
    private Rigidbody2D _rBody;

    private void Awake()
    {
        _rBody = GetComponent<Rigidbody2D>();
    }

    [SerializeField]
    private float _racketSpeed = 10f;

    private void Update()
    {
        Vector3 _currentPosition = transform.position;
        _currentPosition.x = Mathf.Clamp(_currentPosition.x, -2.2f, 2.2f);
        transform.position = _currentPosition;
    }

    private void FixedUpdate()
    {
        float _horizontalInput = Input.GetAxis("Horizontal");
       if (_horizontalInput > 0)
        {
            _rBody.velocity = new Vector2(_horizontalInput * _racketSpeed, 0);
        }
        else if(_horizontalInput < 0)
        {
            _rBody.velocity = new Vector2(_horizontalInput * _racketSpeed, 0);
        }
        else
        {
            _rBody.velocity = Vector2.zero;
        }
    }
}//class
