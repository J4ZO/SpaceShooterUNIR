using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    
    [Header("References")]
    [SerializeField] private PlayerController player;

    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private GameObject pauseUI;
    public bool isPaused = false;
    
    
    [Header("Actions")]
    [SerializeField] private InputActionReference pauseAction;
    
    void Start()
    {
        Time.timeScale = 1;
        StartMusicBattle();
    }

    // Update is called once per frame
    void Update()
    {

        if (player.IsDead)
        {
            Debug.Log("Player is Dead");
            StartCoroutine(WaitToLose());
        }

        if (pauseAction.action.WasPressedThisFrame() && !player.IsDead)
        {
            PauseToggle();
        }
    }


    private void PauseToggle()
    {
        AudioManager.Instance.StopMusic();
        pauseUI.SetActive(!pauseUI.activeSelf);
        isPaused  = !isPaused;
        AudioManager.Instance.PlayMusic(pauseUI.activeSelf ? 2 : 1, 0.8f);
        Time.timeScale = Mathf.Approximately(Time.timeScale, 1) ? 0 : 1;
    }
    
    private IEnumerator WaitToLose()
    {
        AudioManager.Instance.StopMusic();
        yield return new WaitForSeconds(1f);
        gameOverUI.SetActive(true);
        AudioManager.Instance.PlayMusic( 1,0.8f); 
        Time.timeScale = 0;
        Debug.Log("game over ui appeared");
        
        
    }

    private void StartMusicBattle()
    {
        AudioManager.Instance.PlayClip(1);
        AudioManager.Instance.PlayMusic(1,0.8f);
    }
}
