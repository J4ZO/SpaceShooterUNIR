using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagement : MonoBehaviour
{
    private void Start()
    {
        Time.timeScale = 1;
    }

    public void RestartScene()
    {
        AudioManager.Instance.StopMusic();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void SceneChange(int sceneIndex)
    {
        AudioManager.Instance.StopMusic();
        SceneManager.LoadScene(sceneIndex);
        if(sceneIndex == 0) AudioManager.Instance.PlayMusic(0,1f);
    }
}
