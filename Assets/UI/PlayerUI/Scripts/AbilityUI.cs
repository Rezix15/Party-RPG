using System;
using UnityEngine;
using UnityEngine.UI;

public class AbilityUI : MonoBehaviour
{
    [SerializeField]
    private Image fill;

    private Button mainButton;

    private bool canBeSelected;

    void Awake()
    {
        mainButton = gameObject.GetComponent<Button>();

        if (mainButton == null)
        {
            Debug.LogError("Button component is missing in AbilityUI script attached to " + gameObject.name);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SetColorFill(Color newColor)
    {
        fill.color = newColor;
    }

    public void SetFillAmount(float amount)
    {
        fill.fillAmount = amount;

        if (fill.fillAmount >= 1)
        {
            canBeSelected = true;
        }



    }


    public void UIClicked(Action action)
    {
        //if (mainButton == null) return;

        mainButton.onClick.AddListener(() => action());
        SetFillAmount(0);
        canBeSelected = false;
    }

    public void ResetListeners()
    {
        if (mainButton == null) return;
        mainButton.onClick.RemoveAllListeners();
    }

    private void SetCanBeSelected(bool value)
    {
        canBeSelected = value;
    }

    public bool GetCanBeSelected()
    {
        return canBeSelected;
    }
}
