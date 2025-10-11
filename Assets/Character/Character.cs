using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    [SerializeField]
    private CharacterSO characterRef;

    [SerializeField]
    private WeaponSO weaponRef;

    private Weapon currentWeapon;

    private CharacterStats characterStats;

    private Animator animator;

    private uint points = 0;

    // Start is called before the first frame update

    private bool isMoving = false;

    //private int isMovingHash = 0;

    #region
    private float combatSkillTimer = 0, utilitySkillTimer = 0, shieldSkillTimer = 0, trapSkillTimer = 0;
    private float combatSkillTimerMax = 0, utilitySkillTimerMax = 0, shieldSkillTimerMax = 0, trapSkillTimerMax = 0;

    public delegate void CombatSkillTimerChanged(float value, WeaponSkillType weaponSkillType);
    public delegate void UtilitySkillTimerChanged(float value, WeaponSkillType weaponSkillType);
    public delegate void ShieldSkillTimerChanged(float value, WeaponSkillType weaponSkillType);
    public delegate void TrapSkillTimerChanged(float value, WeaponSkillType weaponSkillType);

    public CombatSkillTimerChanged OnCombatSkillTimerChanged;
    public UtilitySkillTimerChanged OnUtilitySkillTimerChanged;
    public ShieldSkillTimerChanged OnShieldSkillTimerChanged;
    public TrapSkillTimerChanged OnTrapSkillTimerChanged;

    #endregion

    private void Awake()
    {
        
        animator = GetComponent<Animator>();

        if(animator != null)
        {
            //isMovingHash = Animator.StringToHash("isMoving");
        }

        if (characterRef != null && weaponRef != null)
        {
            characterStats = new CharacterStats(characterRef);
            currentWeapon = new Weapon(weaponRef, this);
        }
        else
        {
            Debug.LogError("CharacterSO reference is missing in Character script attached to " + gameObject.name);
        }
    }



    private void OnEnable()
    {
        SetupMaxTimers();
    }

    void Start()
    {

    }

    public Weapon ReturnCurrentWeapon()
    {
        return currentWeapon;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateTimers();

        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (currentWeapon != null)
            {
                currentWeapon.CombatSkill();
            }
        }
    }

    public float GetCurrentSpeed()
    {
        return characterStats.Spd.Val;
    }

    public CharacterType GetCharacterType()
    {
        return characterRef.CharacterType;
    }

    private void SetupMaxTimers()
    {
        combatSkillTimerMax = currentWeapon.ReturnSkillTimer(WeaponSkillType.Combat);
        utilitySkillTimerMax = currentWeapon.ReturnSkillTimer(WeaponSkillType.Utility);
        shieldSkillTimerMax = currentWeapon.ReturnSkillTimer(WeaponSkillType.Shield);
        trapSkillTimerMax = currentWeapon.ReturnSkillTimer(WeaponSkillType.Trap);
    }


    public void SetCurrentTimer(int id, int value)
    {
        switch(id)
        {
            case 0:
                combatSkillTimer = value;
                break;

            case 1:
                utilitySkillTimer = value;
                break;

            case 2:
                shieldSkillTimer = value;
                break;

            case 3:
                trapSkillTimer = value;
                break;

            default:
                Debug.LogError("Invalid skill ID passed to SetCurrentTimer in Character script attached to " + gameObject.name);
                break;
        }
    }

    private void UpdateTimers()
    {
        if(combatSkillTimer < combatSkillTimerMax)
        {
            combatSkillTimer += Time.deltaTime;
            OnCombatSkillTimerChanged?.Invoke(combatSkillTimer / combatSkillTimerMax, WeaponSkillType.Combat);
        }

        if (utilitySkillTimer < utilitySkillTimerMax)
        {
            utilitySkillTimer += Time.deltaTime;
            OnUtilitySkillTimerChanged?.Invoke(utilitySkillTimer / utilitySkillTimerMax, WeaponSkillType.Utility);
        }

        if (shieldSkillTimer < shieldSkillTimerMax)
        {
            shieldSkillTimer += Time.deltaTime;
            OnShieldSkillTimerChanged?.Invoke(shieldSkillTimer / shieldSkillTimerMax, WeaponSkillType.Shield);
        }

        if (trapSkillTimer < trapSkillTimerMax)
        {
            trapSkillTimer += Time.deltaTime;
            OnTrapSkillTimerChanged?.Invoke(trapSkillTimer / trapSkillTimerMax, WeaponSkillType.Trap);
        }

        if (combatSkillTimer >= combatSkillTimerMax)
        {
            currentWeapon.SetSkillReady(true, WeaponSkillType.Combat);
        }

        if (utilitySkillTimer >= utilitySkillTimerMax)
        {
            currentWeapon.SetSkillReady(true, WeaponSkillType.Utility);
        }

        if (shieldSkillTimer >= shieldSkillTimerMax)
        {
            currentWeapon.SetSkillReady(true, WeaponSkillType.Shield);
        }

        if (trapSkillTimer >= trapSkillTimerMax)
        {
            currentWeapon.SetSkillReady(true, WeaponSkillType.Trap);
        }
    }


}
   

