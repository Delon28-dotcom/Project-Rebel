using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Menggunakan UI bawaan Unity

public class StatSlot : MonoBehaviour // <-- NAMA INI HARUS PERSIS "StatSlot"
{
    public string displayName;

    public Text nameText;
    public Text valueText;
    public Text previewText;

    private void Awake()
    {
        nameText.text = displayName;
    }

    public void Refresh(float baseValue, float previewValue)
    {
        valueText.text = previewValue.ToString();

        float diff = previewValue - baseValue;

        if (diff > 0)
        {
            previewText.text = "+" + diff.ToString("F1"); 
        }
        else if (diff < 0)
        {
            previewText.text = diff.ToString("F1");
        }
        else
        {
            previewText.text = "";
        }
    }
}