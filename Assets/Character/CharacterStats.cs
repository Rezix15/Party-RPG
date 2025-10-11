using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStats
{
    private int level = 1;

    private int health = 3;

  

    private Stat Attack;

    private Stat Defense;

    private Stat Speed;

    private Stat Acceleration;

    public int Level => level;
    public int Health => health;
    public Stat Atk => Attack;
    public Stat Def => Defense;
    public Stat Spd => Speed;
    public Stat Acc => Acceleration;


    public CharacterStats(CharacterSO characterSO)
    {
        Attack = new Stat(characterSO.BaseAtk);
        Defense = new Stat(characterSO.BaseDef);
        Speed = new Stat(characterSO.BaseSpd);
        Acceleration = new Stat(characterSO.BaseAcceleration);
    }

    public void AddModifier(Modifier mod, Stat stat)
    {
        stat.AddModifier(mod);
    }

}
