using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MenuButton : MonoBehaviour
{
    [SerializeField]
    private GameObject canvasMenu;
    [SerializeField] TextMeshProUGUI textRecrod;
    [SerializeField] GameObject image1;
    [SerializeField] GameObject image2;
    public DescriptionItems descriptionItemsScript;
    private void Start()
    {
        //descriptionItemsScript = FindObjectOfType<DescriptionItems>();
    }
    public void MenuButtonFunc()
    {

        TypeSoundScript.PlayTypeSound();
        canvasMenu.SetActive(true);
        //if (PlayerPrefs.GetInt("Record") >= 25)
        //{
        //    textRecrod.SetText(PlayerPrefs.GetInt("Record").ToString());
        //    image1.SetActive(true);
        //    image2.SetActive(true);
        //}

        descriptionItemsScript.SaveOrLoadTimeScale(true);
        
    }
}
