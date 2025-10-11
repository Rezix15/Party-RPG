using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using System.Linq;

public class MageTrait : Trait
{
    // Start is called before the first frame update

    private Element currentElement;

    [SerializeField]
    private int maxOrbitalCount = 4;

    private List<ElementalOrbital> elementalOrbitals = new();

    //private float orbSpeed = 5.0f, radius = 0.8f, timeCount = 0;

    private Character currentCharacter;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void ApplyTrait(Character character)
    {
        currentCharacter = character;

        //currentWeapon.AddTrait(this);
        //SpawnOrbital(currentCharacter.transform.position);
        //SpinOrbital(character.transform.position);
    }
}
