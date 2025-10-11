using UnityEngine;

[CreateAssetMenu(fileName = "Elemental Boost", menuName = "Skill/Utility/ElementalBoost")]
public class ElementalBoostSO : UtilitySkillSO
{
    [SerializeField]
    private float boostAmount;

    public float BoostAmount => boostAmount;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
