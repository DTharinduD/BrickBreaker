using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BricksScript : MonoBehaviour
{
    private UIManager _uiManager;
    
    private void Awake()
    {
        _uiManager = GameObject.Find("UIManager").GetComponent<UIManager>();
    }

    private void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D target)
    {
        if (target.gameObject.tag == "Ball")
        {
            _uiManager.UpdateScore();
            Destroy(this.gameObject);
        }
    }

}//class
