using System.Collections.Generic;
using UnityEngine;

public class Magic : MonoBehaviour
{
    [Header("References")]
    public Player player;
    public SpellUIManager spellUIManager;

    [Header("Spell State")]
    // Daftar semua kaset sihir yang pemain pegang
    [SerializeField] private List<SpellSO> availableSpells = new List<SpellSO>();
    
    // Memunculkan Index di Inspector agar mudah dipantau
    [SerializeField] private int currentIndex = 0;
    
    private float nextCastTime;

    // Mengambil kaset sihir yang saat ini sedang dipilih
    public SpellSO CurrentSpell
    {
        get
        {
            if (availableSpells.Count > 0)
                return availableSpells[currentIndex];
            return null;
        }
    }

    // Syarat boleh merapal: Ada sihir yang terpasang & cooldown selesai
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

    // --- FUNGSI MENGGANTI SIHIR HOTBAR ---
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

    // =========================================================
    // --- FUNGSI BARU (EPISODE 16): MEMPELAJARI SIHIR DARI LOOT
    // =========================================================
    public void LearnSpell(SpellSO newSpell)
    {
        // 1. Jika belum punya sihir ini, tambahkan ke dalam daftar tas
        if (!availableSpells.Contains(newSpell))
        {
            availableSpells.Add(newSpell);
        }

        // 2. Pastikan index pemilihan hotbar tidak error/keluar batas
        currentIndex = Mathf.Clamp(currentIndex, 0, availableSpells.Count - 1);

        // 3. Perbarui tampilan slot di UI
        if (spellUIManager != null)
        {
            spellUIManager.ShowSpells(availableSpells);
        }

        // 4. Nyalakan highlight untuk slot sihir yang sedang aktif
        if (availableSpells.Count > 0)
        {
            HighlightCurrentSpell();
        }
    }
}