using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "New Wand", menuName = "Weapon/Mage/Wands")]
//[RequireComponent(typeof(MageTrait))]
public class WandSO : WeaponSO
{
    [SerializeField]
    private ElementalOrbital orbPrefab;

    [SerializeField]
    private Element elementalAffinity;

    [SerializeField]
    private int orbitalMaxCount;


    //public override void UseCombatSkill()
    //{
    //    base.UseCombatSkill();
    //}

    public override void ApplyEffect(Character currentUser)
    {
        if(currentUser.GetCharacterType() != CharacterType.Mage)
        {
            Debug.LogError("Wand can only be applied to MageTrait.");
            return;
        }

        var wandEffect = currentUser.AddComponent<WandEffect>();

        wandEffect.InitializeWand(currentUser, this, orbPrefab, orbitalMaxCount);

        
    }



    //public override void CombatSkill()
    //{
    //    Debug.Log("Wand Combat Skill Activated");
    //}

    //public override void DefensiveSkill()
    //{
        
    //}

    
}
