using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ElementalShot", menuName = "Skill/Combat/ElementalShot")]
public class ElementalShotSO : CombatSkillSO
{
    public override void UseSkill(Character user)
    {
        //base.UseSkill(weaponRef);
        //Debug.Log("Using Elemental Shot with element: " + SkillElement.ToString());

        if(user == null)
        {
            Debug.LogError("Character user is null in ElementalShotSO.");
            return;
        }

        var wandEffect = user.GetComponent<WandEffect>();

        if (wandEffect != null)
        {
            wandEffect.ShootOrbital(element, 1);
        }
        else
        {
            Debug.LogError("WandEffect component not found on user: " + user.name);
        }


    }
}
