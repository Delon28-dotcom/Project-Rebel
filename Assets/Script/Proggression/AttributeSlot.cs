using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class AttributeSlot : MonoBehaviour
{
    public AttributeType attributeType;

    [Header("UI Elements")]
    public Text valueText;
    public Button increaseButton;
    public Button decreaseButton;
    public Slider slider;

    private ProgressionManager manager;

    public void Setup(ProgressionManager _manager)
    {
        manager = _manager;

        increaseButton.onClick.AddListener(() => manager.ModifyAttribute(attributeType, 1));
        decreaseButton.onClick.AddListener(() => manager.ModifyAttribute(attributeType, -1));
    }

    public void Refresh()
    {
        int previewValue = manager.GetAttributeValue(attributeType, true);
        valueText.text = previewValue.ToString();
        
        slider.maxValue = 20;
        slider.value = previewValue;
    }
}