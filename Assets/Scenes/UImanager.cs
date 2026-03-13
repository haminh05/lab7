using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UImanager : MonoBehaviour
{
    public GameObject panel;
    

    public Button start;
    public Button exit;
    public Button option;
    public Button x;
    // Start is called before the first frame update
    void Start()
    {
        start.onClick.AddListener(OnStartClicked);
        exit.onClick.AddListener(OnExitClicked);
        option.onClick.AddListener(OnOptionClicked);
        x.onClick.AddListener(OnXClicked);
    }

    void OnStartClicked()
    {
        Debug.Log("Start button clicked");
        //panel.SetActive(false);
        
    }
    void OnXClicked()
    {
        Debug.Log("X button clicked");
        panel.SetActive(false);
        
    }
    void OnExitClicked()
    {
        Debug.Log("Exit button clicked");
        Application.Quit();
    }
    void OnOptionClicked()
    {
        Debug.Log("Option button clicked");
        panel.SetActive(true);
    }

}
