using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillSO : ScriptableObject
{
    //[SerializeField]
    //protected string skillName;

    [SerializeField, TextArea]
    protected string description;

    [SerializeField]
    protected Color skillColor;

    [SerializeField]
    protected float cooldown;

    [SerializeField]
    protected Element element = Element.None;

    public string Description => description;

    public Color SkillColor => skillColor;

    public float Cooldown => cooldown;

    public Element SkillElement => element;

    public virtual void UseSkill(Character user)
    {

    }    
}
