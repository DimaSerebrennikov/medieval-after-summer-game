using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class AvailableSpaceScript : MonoBehaviour
{
    public static bool imInPanel;
    private void Start()
    {
        imInPanel = false;
    }
    public void myDown()
    {
        //Debug.Log("Hello");
        imInPanel = true;
    }
}
