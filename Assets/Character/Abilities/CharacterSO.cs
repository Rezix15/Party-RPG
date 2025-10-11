using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Character", menuName = "Character/CharacterSO")]
public class CharacterSO : ScriptableObject
{
    [SerializeField]
    private CharacterType characterType;

    [SerializeField]
    private float baseAtk;

    [SerializeField]
    private float baseSpd;

    [SerializeField]
    private float baseDef;

    [SerializeField]
    private float baseAcceleration;

    public CharacterType CharacterType => characterType;
    public float BaseAtk => baseAtk;
    public float BaseSpd => baseSpd;
    public float BaseDef => baseDef;
    public float BaseAcceleration => baseAcceleration;

    

}
