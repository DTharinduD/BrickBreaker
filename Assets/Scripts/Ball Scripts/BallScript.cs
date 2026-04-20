using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class BallScript : MonoBehaviour
{
    private Rigidbody2D _rBody;

    public Text _gameOverText;

    private bool _isBallLaunched = false;

    [SerializeField] private float _ballForce = 200f;

    private void Awake()
    {
        _rBody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {

    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !_isBallLaunched)
        {
            _rBody.isKinematic = false;
            transform.SetParent(null);
            _rBody.AddForce(new Vector2(_ballForce, _ballForce));
            _isBallLaunched = true;
        }
    }

    private void OnCollisionEnter2D(Collision2D target)
    {
        if (target.gameObject.tag == "Wall")
        {
            _gameOverText.gameObject.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}//class
