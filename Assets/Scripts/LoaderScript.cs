using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoaderScript : MonoBehaviour
{
    public GameObject[] ArrayOfObjects;
    float timer;
    int progress;
    private void Start()
    {
        progress = 0;
        timer = 0;
    }
    private void Update()
    {
        for (int i = 0; i < ArrayOfObjects.Length; i++)
        {
            if (timer > 1 && progress == 0)
            {
                ArrayOfObjects[0].SetActive(true);
                progress = 1;
            }
            else if (timer > 2 && progress == 1)
            {
                ArrayOfObjects[1].SetActive(true);
                ArrayOfObjects[2].SetActive(true);
                progress = 2;
            }
            else if (timer > 3 && progress == 2)
            {
                ArrayOfObjects[3].SetActive(true);
                progress = 3;
            }
            else if (timer > 4 && progress == 3)
            {
                ArrayOfObjects[4].SetActive(true);
                progress = 4;
            }
            else if (timer > 5 && progress == 4)
            {
                ArrayOfObjects[5].SetActive(true);
                ArrayOfObjects[6].SetActive(true);
                ArrayOfObjects[7].SetActive(true);
                ArrayOfObjects[8].SetActive(true);
                ArrayOfObjects[9].SetActive(true);
                ArrayOfObjects[10].SetActive(true);
                ArrayOfObjects[11].SetActive(true);
                ArrayOfObjects[12].SetActive(true);
                GameObject.Destroy(gameObject);//удаляется объект, чтобы не замедлять апдейт
            }
        }
        timer += Time.deltaTime;
    }
}
