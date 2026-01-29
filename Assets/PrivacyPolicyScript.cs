using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrivacyPolicyScript : MonoBehaviour
{
    private void Awake()
    {
        if (ItsFirstOpenScript.privacyPolicy)
        {

        }
        else
        {
            gameObject.SetActive(false);
        }
        ItsFirstOpenScript.privacyPolicy = false;
    }

    public void ButtonPrivacy()
    {
        Application.OpenURL("https://pages.flycricket.io/medieval-after-summe/privacy.html");
    }
}
