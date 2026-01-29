using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Script : MonoBehaviour
{
    [SerializeField] GameObject imageLogo;
    [SerializeField] GameObject imageInternet;
    bool available;
    private void Start()
    {
        available = false;
    }
    void Update()
    {
        if (!available)
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                imageLogo.SetActive(true);
                imageInternet.SetActive(false);
                available = true;
            }
            else
            {
                imageInternet.SetActive(true);
            }
        }
    }
}
