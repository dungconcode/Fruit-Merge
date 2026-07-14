using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class LoadScence : MonoBehaviour
{
   public void LoadNextScence()
    {
        SceneManager.LoadScene("LoadToScence");
    }
    public void QuitGamee()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Application.Quit();
    }
}
