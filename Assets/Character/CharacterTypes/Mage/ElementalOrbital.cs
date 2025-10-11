using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ElementalOrbital : MonoBehaviour
{
    // Start is called before the first frame update
    private Element currentElement;

    [SerializeField]
    private List<Material> elementMaterials;

    private TrailRenderer orbitalTrail;

    private Renderer orbitalRenderer;

    private Rigidbody rb;

    private void Awake()
    {
        orbitalRenderer = gameObject.GetComponent<Renderer>();
        orbitalTrail = gameObject.GetComponent<TrailRenderer>();
        rb = gameObject.GetComponent<Rigidbody>(); 
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        //InitializeElement();
    }

    public void SetElement(Element element)
    {
        currentElement = element;

        switch(currentElement)
        {
            case Element.Fire:
                orbitalRenderer.material = elementMaterials[0];
                //orbitalTrail.material.color = elementMaterials[0].color;
                break;

            case Element.Earth:
                orbitalRenderer.material = elementMaterials[1];
                //orbitalTrail.material.color = elementMaterials[1].color;
                break;

            case Element.Wind:
                orbitalRenderer.material = elementMaterials[2];
                //orbitalTrail.material.color = elementMaterials[2].color;
                break;

            case Element.Water:
                orbitalRenderer.material = elementMaterials[3];
                //orbitalTrail.material.color = elementMaterials[3].color;
                break;

            default:
                break;
        }
        //var randIndex = Random.Range(0, 4);

        //currentElement = (Element)randIndex;

        //orbitalRenderer.material = elementMaterials[randIndex];

        //orbitalTrail.material = elementMaterials[randIndex];
    }

    public Element GetElement()
    {
        return currentElement;
    }

    //private void LaunchOrbital(Vector3 direction)
    //{
    //    Rigidbody rb = GetComponent<Rigidbody>();
    //    rb.AddForce(direction * 10f, ForceMode.Impulse);
    //}

    public void Shoot(int direction)
    {
        if (rb == null) return;

        rb.useGravity = true;
        rb.AddForce(transform.forward * direction * 10f, ForceMode.Impulse);
    }



}
