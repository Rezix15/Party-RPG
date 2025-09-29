using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class InputHandler : MonoBehaviour
{
    [SerializeField] private PlayerInput playerInput;

    private PlayerController playerController;

    private void Awake()
    {
        playerInput.defaultActionMap = "Player";
        playerController = new PlayerController();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void HandleInput(float vInput, float hInput)
    {
        
    }
}
