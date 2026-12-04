using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public Text time;
    public GameObject gameoverUI;
    private void Awake()
    {
        if (instance!=null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }


    void Update()
    {
        time.text = Time.timeSinceLevelLoad.ToString("00");
    }

    public void Restartgame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void Quit()
    {
        Application.Quit();
    }
    public void GameOver(bool dead)
    {
        if (dead)
        {
            Time.timeScale = 0f;
            instance.gameoverUI.SetActive(true);
        }
    }
}
