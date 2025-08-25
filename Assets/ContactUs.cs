using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ContactUs : MonoBehaviour
{
    [SerializeField] GameObject warningPopup, submittedPopup;
    [SerializeField] TMP_InputField[] inputs;

    
    public void OnSubmit_Btn_Click()
    {
        int j = 0;
        for (int i = 0; i < inputs.Length; i++)
        {
            if (inputs[i].text != "")
            {
                j++;
            }
        }

        if (j == inputs.Length)
        {
            submittedPopup.SetActive(true);
        }
        else
        {
            warningPopup.SetActive(true);
        }
    }
}
