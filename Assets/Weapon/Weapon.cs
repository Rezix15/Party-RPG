using Unity.VisualScripting;
using UnityEngine;

public class Weapon
{
    private WeaponSO weaponRef;
    private Character currentUser;

    private float combatSkillCooldown = 0;
    private float utilitySkillCooldown = 0;
    private float shieldSkillCooldown = 0;
    private float trapSkillCooldown = 0;

    private bool combatSkillReady;
    private bool utilitySkillReady;
    private bool shieldSkillReady;
    private bool trapSkillReady;

    private int combatEffectCount = 0, shieldEffectCount = 0, utilityEffectCount = 0, trapEffectCount = 0;

    public Weapon(WeaponSO weaponSO, Character character)
    {
        if (weaponSO == null)
        {
            Debug.LogError("WeaponSO reference is missing in Weapon class.");
            return;
        }

        if(character == null)
        {
            Debug.LogError("Character reference is missing in Weapon class.");
            return;
        }

        currentUser = character;
        weaponRef = weaponSO;

        

        combatSkillCooldown = weaponRef.CombatSkill.Cooldown;
        utilitySkillCooldown = weaponRef.UtilitySkill.Cooldown;
        shieldSkillCooldown = weaponRef.ShieldSkill.Cooldown;
        trapSkillCooldown = weaponRef.TrapSkill.Cooldown;

        weaponRef.ApplyEffect(currentUser);

        
    }

    public void CombatSkill()
    {
        weaponRef.CombatSkill.UseSkill(currentUser);
    }

    public void UtilitySkill()
    {

    }

    public void ShieldSkill()
    {

    }

    public void TrapSkill()
    {

    }

    public float ReturnSkillTimer(WeaponSkillType skillType)
    {
        switch(skillType)
        {
            case WeaponSkillType.Combat:
                return combatSkillCooldown;
            case WeaponSkillType.Utility:
                return utilitySkillCooldown;
            case WeaponSkillType.Shield:
                return shieldSkillCooldown;
            case WeaponSkillType.Trap:
                return trapSkillCooldown;
            default:
                Debug.LogError("Invalid WeaponSkillType provided.");
                return -1f;
        }
    }

    public Color ReturnSkillColor(WeaponSkillType weaponSkillType)
    {
        switch (weaponSkillType)
        {
            case WeaponSkillType.Combat:
                return weaponRef.CombatSkill.SkillColor;
            case WeaponSkillType.Utility:
                return weaponRef.UtilitySkill.SkillColor;
            case WeaponSkillType.Shield:
                return weaponRef.ShieldSkill.SkillColor;
            case WeaponSkillType.Trap:
                return weaponRef.TrapSkill.SkillColor;

            default:
                Debug.LogError("Invalid WeaponSkillType provided.");
                return Color.white;
        }
    }

    public void SetSkillReady(bool isReady, WeaponSkillType weaponSkillType)
    {
        switch (weaponSkillType)
        {
            case WeaponSkillType.Combat:
                combatSkillReady = isReady;
                if (isReady && combatEffectCount == 0)
                {
                    weaponRef.OnSkillReady(currentUser, weaponSkillType);
                    combatEffectCount++;
                }
                break;

            case WeaponSkillType.Utility:
                utilitySkillReady = isReady;
                if (isReady && utilityEffectCount == 0)
                {
                    weaponRef.OnSkillReady(currentUser, weaponSkillType);
                    utilityEffectCount++;
                }
                break;

            case WeaponSkillType.Shield:
                shieldSkillReady = isReady;
                if (isReady && shieldEffectCount == 0)
                {
                    weaponRef.OnSkillReady(currentUser, weaponSkillType);
                    shieldEffectCount++;
                }
                break;

            case WeaponSkillType.Trap:
                trapSkillReady = isReady;
                if (isReady && trapEffectCount == 0)
                {
                    weaponRef.OnSkillReady(currentUser, weaponSkillType);
                    trapEffectCount++;
                }
                break;


            default:
                Debug.LogError("Invalid WeaponSkillType provided.");
                break;


        }
    }

    
}
