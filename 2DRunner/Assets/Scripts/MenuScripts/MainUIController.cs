using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainUIController : MonoBehaviour
{
    [SerializeField] private Animator mainPanel;
    [SerializeField] private AudioSource soundButt;
    public void ButtonPress(GameObject panelMenu)
    {
        if (Input.touchCount < 2)
        {
            mainPanel.SetTrigger("Pressed");
            soundButt.Play();
            panelMenu.SetActive(true);
        }
    } 
}
