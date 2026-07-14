using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class StartMenu : MonoBehaviour
{
    [SerializeField] private GameObject settingPanel;
    [SerializeField] private GameObject blackBG;
    private void Start()
    {
        settingPanel.SetActive(false);
        blackBG.SetActive(false);
    }
    public void Cancle()
    {
        settingPanel.SetActive(false);
        blackBG.SetActive(false);
    }
    public void Setting()
    {
        settingPanel.SetActive(true);
        blackBG.SetActive(true);
    }
}
