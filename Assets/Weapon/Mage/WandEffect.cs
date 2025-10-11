using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WandEffect : WeaponEffect
{
    private ElementalOrbital elementalOrbital;

    private float orbSpeed = 2.5f, radius = 1f, timeCount = 0;

    private List<ElementalOrbital> elementalOrbitals = new();

    //private Queue<ElementalOrbital> elementOrbs = new();

    private int orbitalMaxCount;

    private Vector3 targetPos;

    private WandSO wand;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void InitializeWand(Character character, WandSO wand, ElementalOrbital orbPrefab, int maxOrbitalCount)
    {
        currentUser = character;
        //Initialize(trait, weapon);
        this.wand = wand;
        elementalOrbital = orbPrefab;
        orbitalMaxCount = maxOrbitalCount;
        //SpawnOrbital();

    }

    IEnumerator SpinOrbital()
    {
        while (true)
        {
            //Debug.Log("This true? length: " + actionOrbitals.Count);

            targetPos = currentUser.transform.position;

            timeCount += Time.deltaTime * orbSpeed;

            for (int i = 0; i < elementalOrbitals.Count; i++)
            {
                float angleVal = (Mathf.PI * 2 * i) / elementalOrbitals.Count + timeCount;
                float xVal = Mathf.Cos(angleVal) * radius + targetPos.x;
                float yVal = Mathf.Sin(angleVal) * radius + targetPos.z;

                //Debug.Log("xVal: " + xVal + " , yVal: " + yVal + " ,angleVal: " + angleVal);
                elementalOrbitals[i].transform.position = new Vector3(xVal, targetPos.y + 0.5f, yVal);
            }

            yield return null;
        }
    }

    public void ShootOrbital(Element desiredElement, int direction)
    {
        ElementalOrbital elementalOrb = null;
        var charPos = currentUser.transform.position;


        for (int i = 0; i < elementalOrbitals.Count; i++)
        {
            if (elementalOrbitals[i].GetElement() == desiredElement)
            {
                elementalOrb = elementalOrbitals[i];
                break;
            }
        }


        if (elementalOrb != null)
        {
            elementalOrbitals.Remove(elementalOrb);

            elementalOrb.transform.position = new Vector3(charPos.x, Mathf.Round(charPos.y + 1), Mathf.Round(charPos.z + direction));

            elementalOrb.Shoot(direction);

            //elementOrbs.Dequeue();
            //elementalOrb.LaunchOrbital(currentUser.transform.forward);


        }
    }

    

    public override void CombatSkillEffect()
    {
        SpawnOrbital(wand.CombatSkill.SkillElement);
    }

    public override void ShieldSkillEffect()
    {
        SpawnOrbital(wand.ShieldSkill.SkillElement);
    }

    public override void UtilitySkillEffect()
    {
        SpawnOrbital(wand.UtilitySkill.SkillElement);
    }

    public override void TrapSkillEffect()
    {
        SpawnOrbital(wand.TrapSkill.SkillElement);
    }

    IEnumerator AwaitForCharacterSkillReady()
    {
        yield return null;
    }

    private void SpawnOrbital(Element element)
    {
        if (elementalOrbitals.Count >= orbitalMaxCount)
        {
            return;
        }

        targetPos = currentUser.transform.position;

        var orbPos = new Vector3(targetPos.x, targetPos.y + 0.5f, targetPos.z);

        var orb = Instantiate(elementalOrbital, orbPos, Quaternion.identity);

        orb.SetElement(element);

        elementalOrbitals.Add(orb);
        //elementOrbs.Enqueue(orb);

        StartCoroutine(SpinOrbital());
    }

    


}
