using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Trait : MonoBehaviour
{
    [SerializeField]
    protected Weapon currentWeapon;
    public abstract void ApplyTrait(Character character);
}
