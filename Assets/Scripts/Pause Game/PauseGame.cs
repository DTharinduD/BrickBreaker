using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseGame : MonoBehaviour
{

    public void Pause()
    {
        Time.timeScale = 0f;
        SceneManager.LoadScene("Pause Menu");
    }
}
