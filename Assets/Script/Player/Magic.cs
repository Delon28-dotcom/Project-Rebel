using System.Collections.Generic;
using UnityEngine;

public class Magic : MonoBehaviour
{
    [Header("References")]
    public Player player;
    public SpellUIManager spellUIManager;

    [Header("Spell State")]
    [SerializeField] private List<SpellSO> availableSpells = new List<SpellSO>();
    
    // Ditambahkan [SerializeField] agar muncul di Inspector persis seperti di YouTube
    [SerializeField] private int currentIndex = 0;
    
    private float nextCastTime;

    public SpellSO CurrentSpell
    {
        get
        {
            if (availableSpells.Count > 0)
                return availableSpells[currentIndex];
            return null;
        }
    }

    public bool CanCast => CurrentSpell != null && Time.time >= nextCastTime;

    private void Start()
    {
        if (spellUIManager != null)
        {
            spellUIManager.ShowSpells(availableSpells);
            HighlightCurrentSpell();
        }
    }

    public void CastSpell()
    {
        if (!CanCast || CurrentSpell == null) return;
        
        nextCastTime = Time.time + CurrentSpell.cooldown;
        CurrentSpell.Cast(player);
    }

    public void NextSpell()
    {
        if (availableSpells.Count == 0) return;
        
        currentIndex++;
        currentIndex = currentIndex % availableSpells.Count;
        HighlightCurrentSpell();
    }

    public void PreviousSpell()
    {
        if (availableSpells.Count == 0) return;
        
        currentIndex--;
        if (currentIndex < 0)
        {
            currentIndex += availableSpells.Count;
        }
        HighlightCurrentSpell();
    }

    private void HighlightCurrentSpell()
    {
        if (CurrentSpell != null && spellUIManager != null)
        {
            spellUIManager.HighlightSpell(CurrentSpell);
        }
    }

    public void AnimationFinished()
    {
        player.AttackAnimationFinished();
    }
}