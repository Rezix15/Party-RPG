using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public abstract class WeaponSO : ScriptableObject
{
    [SerializeField, TextArea]
    protected string description;

    [SerializeField]
    protected int weaponSlotAvailable;

    [SerializeField]
    protected CombatSkillSO combatSkill;

    [SerializeField]
    protected ShieldSkillSO shieldSkill;

    [SerializeField]
    protected UtilitySkillSO utilitySkill;

    [SerializeField]
    protected TrapSkillSO trapSkill;

    public string Description => description;
    public int WeaponSlotCount => weaponSlotAvailable;

    public CombatSkillSO CombatSkill => combatSkill;
    public ShieldSkillSO ShieldSkill => shieldSkill;        
    public UtilitySkillSO UtilitySkill => utilitySkill; 
    public TrapSkillSO TrapSkill => trapSkill;

    // Start is called before the first frame update

    //public virtual void UseCombatSkill()
    //{
    //    combatSkill.UseSkill(this);
    //}

    //public virtual void UseShieldSkill() { }

    //public virtual void UseUtilitySkill() { }

    //public virtual void UseTrapSkill() { }

    public virtual void ApplyEffect(Character currentUser)
    {

    }

    public void OnSkillReady(Character user, WeaponSkillType weaponSkillType)
    {
        if(user == null) return;

        var effect = user.GetComponent<WeaponEffect>();

        if (effect == null) return;

        //if(weaponSkillType == null) return;

        if(combatSkill == null || shieldSkill == null || utilitySkill == null || trapSkill == null) return;

        switch (weaponSkillType)
        {
            case WeaponSkillType.Combat:
                effect.CombatSkillEffect();
                break;

            case WeaponSkillType.Shield:
                effect.ShieldSkillEffect();
                break;

            case WeaponSkillType.Utility:
                effect.UtilitySkillEffect();
                break;

            case WeaponSkillType.Trap:
                effect.TrapSkillEffect();
                break;

            default:
                break;
        }
    }


    //public void OnCombatSkillReady(Character user)
    //{
    //    if (user == null) return;

    //    if (CombatSkill == null) return;

    //    var effect = user.GetComponent<WeaponEffect>();

    //    if(effect == null) return;

    //    effect.CombatSkillEffect();
    //}

    //public void OnShieldSkillReady(Character user)
    //{
    //    if (user == null) return;

    //    if (ShieldSkill == null) return;

    //    var effect = user.GetComponent<WeaponEffect>();

    //    if (effect == null) return;

    //    effect.ShieldSkillEffect();
    //}

    //public void OnUtilitySkillReady(Character user)
    //{
    //    if (user == null) return;
    //    if (UtilitySkill == null) return;
    //    var effect = user.GetComponent<WeaponEffect>();
    //    if (effect == null) return;
    //    effect.UtilitySkillEffect();
    //}

    //public void OnTrapSkillReady(Character user)
    //{
    //    if (user == null) return;
    //    if (TrapSkill == null) return;
    //    var effect = user.GetComponent<WeaponEffect>();
    //    if (effect == null) return;
    //    effect.TrapSkillEffect();
    //}







    //public void AddCharacter(Character character)
    //{


    //    this.character = character;
    //}


}
