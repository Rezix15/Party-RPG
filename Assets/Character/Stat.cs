using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Inspired by https://forum.unity.com/threads/tutorial-character-stats-aka-attributes-system.504095/

[System.Serializable]
public class Stat
{
    private float baseVal;
    private bool isDirty = true;
    private float val;
    private List<Modifier> modifiers;

    //public float TrueValue => CalculateFinalValue();

    public float Val
    {
        get
        {
            if (isDirty)
            {
                val = CalculateFinalValue();
                isDirty = false;
            }
            return val;
        }
    }

    public Stat(float value)
    {
        baseVal = value;
        modifiers = new List<Modifier>();
    }

    public void LevelUpStat(float growth)
    {

        val += (growth * 2);
    }

    private float CalculateFinalValue()
    {
        float finalValue = baseVal;

        if (modifiers != null)
        {
            for (int i = 0; i < modifiers.Count; i++)
            {
                Modifier mod = modifiers[i];

                if (mod.type == ModType.Flat)
                {
                    finalValue += mod.value;
                }
                else if (mod.type == ModType.Percent)
                {
                    finalValue *= 1 + mod.value;
                }

            }

        }

        return (float)Math.Round(finalValue, 4);
    }

    public void AddModifier(Modifier mod)
    {
        isDirty = true;
        modifiers.Add(mod);
    }

    public void RemoveModifier(Modifier mod)
    {
        isDirty = true;
        if (mod != null)
        {
            modifiers.Remove(mod);
        }

    }
}
