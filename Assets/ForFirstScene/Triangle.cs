using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Triangle : MonoBehaviour
{
    public GameObject MyLogoLabel;
    public void MyLoadScene()
    {
            GameObject.Destroy(MyLogoLabel);
    }
}
