using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerPrefsScript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI myLastRecord;
    // Start is called before the first frame update
    void Start()
    {
        if (!PlayerPrefs.HasKey("Record"))
        {
            PlayerPrefs.SetInt("Record", 0);
        }
        else if (PlayerPrefs.GetInt("Record") > 18)
        {
            myLastRecord.SetText(PlayerPrefs.GetInt("Record").ToString());
        }
        if (!PlayerPrefs.HasKey("Character"))
        {
            PlayerPrefs.SetInt("Character", 2);
        }

    }
}
