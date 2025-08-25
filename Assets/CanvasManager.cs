using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    public GameObject Home;
    public List<GameObject> Panels;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool isAnyActive = false;
            for (int i = 0; i < Panels.Count; i++)
            {
                if(Panels[i].activeSelf)
                {
                    Panels[i].SetActive(false);
                    isAnyActive = true;
                }

                if(!isAnyActive)
                {
                    Debug.Log("Quit");
                    Application.Quit();
                }
            }
        }
    }
}
