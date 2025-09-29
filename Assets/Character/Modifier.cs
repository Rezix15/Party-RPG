using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Inspired by https://forum.unity.com/threads/tutorial-character-stats-aka-attributes-system.504095/

[System.Serializable]
public class Modifier
{
    public readonly float value;
    public readonly ModType type;

    public Modifier(float modVal, ModType modType)
    {
        value = modVal;
        type = modType;
    }
}


