using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Stats
{
    public static int MaxHealth(Attributes attributes) => (attributes.vitality * 5) + (attributes.power * 2);

    public static int AttackDamage(Attributes attributes) => (attributes.power * 2) + attributes.agility;

    public static int SpellDamage(Attributes attributes) => attributes.power * 3; // (Sesuai contoh di video, meskipun di video ia menyebut focus tapi menggunakan atribut yang ada)

    public static float CritChance(Attributes attributes) => attributes.agility * 0.5f;
}
