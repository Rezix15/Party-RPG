using UnityEngine;

public class PlayerUIManager : MonoBehaviour
{
    [SerializeField]
    private Character player;

    [SerializeField]
    private AbilityUI[] skillBtns;

    private Weapon playerWeapon;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerWeapon = player.ReturnCurrentWeapon();
        ApplyWeaponUI();

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        if (player != null)
        {
            player.OnCombatSkillTimerChanged += UpdateSkillUI;
            player.OnUtilitySkillTimerChanged += UpdateSkillUI;
            player.OnShieldSkillTimerChanged += UpdateSkillUI;
            player.OnTrapSkillTimerChanged += UpdateSkillUI;
        }
    }

    private void OnDisable()
    {
        if (player != null)
        {
            player.OnCombatSkillTimerChanged -= UpdateSkillUI;
            player.OnUtilitySkillTimerChanged -= UpdateSkillUI;
            player.OnShieldSkillTimerChanged -= UpdateSkillUI;
            player.OnTrapSkillTimerChanged -= UpdateSkillUI;
        }
    }

    private void UpdateSkillUI(float value, WeaponSkillType weaponSkillType)
    {
        skillBtns[(int)weaponSkillType].SetFillAmount(value);
    }

    

    void ApplyWeaponUI()
    {
        if (playerWeapon == null) return;

        skillBtns[(int)WeaponSkillType.Combat].SetColorFill(playerWeapon.ReturnSkillColor(WeaponSkillType.Combat));
        skillBtns[(int)WeaponSkillType.Combat].UIClicked(() => SkillBtnClicked((int)WeaponSkillType.Combat));


        skillBtns[(int)WeaponSkillType.Utility].SetColorFill(playerWeapon.ReturnSkillColor(WeaponSkillType.Utility));
        skillBtns[(int)WeaponSkillType.Utility].UIClicked(() => SkillBtnClicked((int)WeaponSkillType.Utility));

        skillBtns[(int)WeaponSkillType.Shield].SetColorFill(playerWeapon.ReturnSkillColor(WeaponSkillType.Shield));
        skillBtns[(int)WeaponSkillType.Shield].UIClicked(() => SkillBtnClicked((int)WeaponSkillType.Shield));

        skillBtns[(int)WeaponSkillType.Trap].SetColorFill(playerWeapon.ReturnSkillColor(WeaponSkillType.Trap));
        skillBtns[(int)WeaponSkillType.Trap].UIClicked(() => SkillBtnClicked((int)WeaponSkillType.Trap));



        //for (int i = 0; i < skillBtns.Length; i++)
        //{
        //    var index = i;
        //    var skillType = (WeaponSkillType)index;

        //    skillBtns[index].ResetListeners();
        //    skillBtns[index].SetColorFill(playerWeapon.ReturnSkillColor(skillType));
        //    skillBtns[index].UIClicked(() => SkillBtnClicked(index));
        //}
    }


    private void SkillBtnClicked(int id)
    {
        if (!skillBtns[id].GetCanBeSelected())
        {
            Debug.Log("Skill on Cooldown");
            return;
        }

        switch(id)
        {
            case 0:
                playerWeapon.CombatSkill();
                
                break;

            case 1:
                playerWeapon.UtilitySkill();
                break;

            case 2:
                playerWeapon.ShieldSkill();
                break;

            case 3:
                playerWeapon.TrapSkill();
                break;
        }


        skillBtns[id].SetFillAmount(0);
        player.SetCurrentTimer(id, 0);
        //skillBtns[id].SetCanBeSelected(false);


    }
    
}
