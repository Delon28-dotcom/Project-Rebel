using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Menggunakan UI bawaan Unity (Legacy Text)

public class ProgressionManager : MonoBehaviour
{
    [Header("UI References")]
    public Text pointsText; // Diubah dari TextMeshProUGUI menjadi Text
    public AttributeSlot[] attributeSlots;
    public StatSlot[] statSlots; 

    public System.Action OnAttributesConfirmed;

    [Header("Settings")]
    public int availablePoints = 5;
    private int startingPoints;

    public Attributes baseAttributes;
    public Attributes previewAttributes;

    void Start()
    {
        ServiceLocator.Register(this);

        startingPoints = availablePoints;
        if (baseAttributes != null)
        {
            previewAttributes = baseAttributes.Clone();
        }

        if (attributeSlots != null)
        {
            foreach (AttributeSlot slot in attributeSlots)
            {
                if (slot != null)
                {
                    slot.Setup(this);
                }
            }
        }

        RefreshUI();
        OnAttributesConfirmed?.Invoke();
    }

    private void OnDestroy()
    {
        ServiceLocator.Unregister<ProgressionManager>();
    }

    public void RefreshUI()
    {
        if (pointsText != null)
        {
            pointsText.text = availablePoints.ToString();
        }

        if (attributeSlots != null)
        {
            foreach (AttributeSlot slot in attributeSlots)
            {
                if (slot != null)
                {
                    slot.Refresh();
                }
            }
        }

        RefreshStatsMenu();
    }

    public int GetAttributeValue(AttributeType type, bool isPreview)
    {
        if (previewAttributes == null || baseAttributes == null) return 0;
        
        if (isPreview)
        {
            return previewAttributes.Get(type);
        }
        else
        {
            // Option 2: Stat tidak bisa dikurangi di bawah nilai permanen
            return baseAttributes.Get(type);
        }
    }

    public void ModifyAttribute(AttributeType type, int amount)
    {
        if (previewAttributes == null || baseAttributes == null) return;
        
        int currentPreview = previewAttributes.Get(type);

        if (amount > 0 && availablePoints <= 0) return;

        int permanentBase = baseAttributes.Get(type);
        if (amount < 0 && currentPreview <= permanentBase) return;

        previewAttributes.Set(type, currentPreview + amount);
        availablePoints -= amount;

        RefreshUI();
    }

    public void ConfirmChanges()
    {
        if (previewAttributes != null)
        {
            baseAttributes = previewAttributes.Clone();
        }
        startingPoints = availablePoints;
        RefreshUI();
        OnAttributesConfirmed?.Invoke();
    }

    public void CancelChanges()
    {
        if (baseAttributes != null)
        {
            previewAttributes = baseAttributes.Clone();
        }
        availablePoints = startingPoints;
        RefreshUI();
    }

    private void RefreshStatsMenu()
    {
        if (statSlots == null) return;

        if (statSlots.Length > 0 && statSlots[0] != null && baseAttributes != null && previewAttributes != null)
        {
            statSlots[0].Refresh(Stats.MaxHealth(baseAttributes), Stats.MaxHealth(previewAttributes));
        }
        if (statSlots.Length > 1 && statSlots[1] != null && baseAttributes != null && previewAttributes != null)
        {
            statSlots[1].Refresh(Stats.AttackDamage(baseAttributes), Stats.AttackDamage(previewAttributes));
        }
        if (statSlots.Length > 2 && statSlots[2] != null && baseAttributes != null && previewAttributes != null)
        {
            statSlots[2].Refresh(Stats.SpellDamage(baseAttributes), Stats.SpellDamage(previewAttributes));
        }
        if (statSlots.Length > 3 && statSlots[3] != null && baseAttributes != null && previewAttributes != null)
        {
            statSlots[3].Refresh(Stats.CritChance(baseAttributes), Stats.CritChance(previewAttributes));
        }
    }
}