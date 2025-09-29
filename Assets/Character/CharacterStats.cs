using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    private int level = 1;

    [SerializeField]
    private int health = 3;

    [SerializeField]
    private float speed = 5f;

    public int Health { get { return health; } }

    [SerializeField]
    private Stat Attack;

    [SerializeField]
    private Stat Defense;

    public Stat Atk => Attack;
    public Stat Def => Defense;

    public float Spd => speed;

}
