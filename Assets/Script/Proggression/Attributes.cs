using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[System.Serializable]
public class Attributes
{
    public int power;
    public int vitality;
    public int agility;

    public Attributes Clone()
    {
        return new Attributes
        {
            power = this.power,
            vitality = this.vitality,
            agility = this.agility
        };
    }

    public int Get(AttributeType type)
    {
        return type switch
        {
            AttributeType.Power => power,
            AttributeType.Vitality => vitality,
            AttributeType.Agility => agility,
            _ => 0,
        };
    }

    public void Set(AttributeType type, int amount)
    {
        switch (type)
        {
            case AttributeType.Power: power = amount; break;
            case AttributeType.Vitality: vitality = amount; break;
            case AttributeType.Agility: agility = amount; break;
        }
    }
}

public enum AttributeType
{
    Power,
    Vitality,
    Agility
}