using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuMain : MonoBehaviour
{
    [SerializeField] private GameObject canvas;
    [SerializeField] private GameObject canvasOther;
    public DescriptionItems descriptionItemsScript;
    private void Start()
    {
        //descriptionItemsScript = FindObjectOfType<DescriptionItems>();
    }
    public void MenuDisabler()
    {
        TypeSoundScript.PlayTypeSound();
        canvas.SetActive(false);
        descriptionItemsScript.SaveOrLoadTimeScale(false);
    }
    public void RestartButtonFunc()
    {
        canvas.SetActive(false);
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
    public void OtherButtonfunc()
    {
        TypeSoundScript.PlayTypeSound();
        canvasOther.SetActive(true);
        canvas.SetActive(false);
    }
    public void ExitButtonFunc()
    {
        Application.Quit();
    }
}