using UnityEngine;
using UnityEngine.UI;

public class SpellSlot : MonoBehaviour
{
    public Image iconImage;
    public GameObject highlight;

    public SpellSO AssignedSpell { get; private set; }

    [SerializeField] private Color normalColor;
    [SerializeField] private Color highlightColor = Color.white;
    [SerializeField] private Vector3 normalScale = Vector3.one;
    [SerializeField] private Vector3 highlightScale = new Vector3(1.2f, 1.2f, 1.2f);

    public void SetSpell(SpellSO spell)
    {
        AssignedSpell = spell;

        if (spell != null)
        {
            iconImage.sprite = spell.icon;
            iconImage.gameObject.SetActive(true);
        }
        else
        {
            AssignedSpell = null;
            iconImage.sprite = null;
            iconImage.gameObject.SetActive(false);
        }
        
        SetHighlight(false);
    }

    public void SetHighlight(bool isActive)
    {
        highlight.SetActive(isActive);
        
        if (isActive)
        {
            iconImage.color = highlightColor;
            iconImage.rectTransform.localScale = highlightScale;
        }
        else
        {
            iconImage.color = normalColor;
            iconImage.rectTransform.localScale = normalScale;
        }
    }
}