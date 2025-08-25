using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuButton : MonoBehaviour
{
    private PauseMenu PauseMenu;



    public void Start()
    {

       GameObject PauseMenu = GameObject.Find("Pause");
    }
    public void MenuMenuButton()
    {
        PauseMenu.GameIsPaused = false;
        SceneManager.LoadScene(0);
        Time.timeScale = 1f;
    }




    void Update()
    {
        
    }
}
