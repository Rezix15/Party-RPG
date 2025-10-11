using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TrapAbility : Ability
{
    [SerializeField]
    private TrapObj trapPrefab;


    public override void UseAbility(int abilityLevel, int energy)
    {
        base.UseAbility(abilityLevel, energy);

        if (trapPrefab == null) return;

        Instantiate(trapPrefab, Vector3.zero, Quaternion.identity);
    }
}