
using System;
using Tyu.Scripts.SO;
using UnityEngine;
using UnityEngine.InputSystem;

public class Input : MonoBehaviour, Controls.IPlayerActions
{
    public Vector2 Dir {  get; private set; }

    public Vector2 LastDir { get; private set; }

    public float mouseAngle { get; private set; }

    private Controls contols;

    //Move Event <Vector2>
    public event Action<Vector2> OnMoved;


    //Attack Event <None>
    public event Action OnAttacked;


    //Dashed Event <None>
    public event Action Dashed;


    //OnSkillUsed Event <None>
    public event Action OnSkillUsed;


    //OnInteractPressed Event <None>
    public event Action OnlnteractPressed;


    //OnBagToggIed Event <None>
    public event Action OnBagToggled;
    

    //OnItemUsed Event <None>
    public event Action OnItemUsed;


    //OnItemThrow Event <None>
    public event Action OnItemThrow;


    private void Awake()
    {
        if(contols == null)
        {
            contols = new();

            contols.Player.SetCallbacks(this);
            contols.Enable();
        }
    }

    public void SetGameplayInput(bool available)
    {
        if (available)
            contols.Player.Enable();
        else
            contols.Player.Disable();
    }

    private void Update()
    {
        if (Mouse.current == null || Camera.main == null) return;
        Vector2 screenMouse = Mouse.current.position.ReadValue();
        Vector2 worldMouse = Camera.main.ScreenToWorldPoint(screenMouse);
        Vector2 direction = worldMouse - (Vector2)transform.parent.position;
        mouseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
            Dir = context.ReadValue<Vector2>();
            OnMoved?.Invoke(Dir);
        if(Dir != Vector2.zero)
        {
            LastDir = Dir;
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            OnAttacked?.Invoke();
        }
    }


    public void OnSkill(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            OnSkillUsed?.Invoke();
        }
    }

    public void OnDash(InputAction.CallbackContext context)
    {
       if(context.performed)
        {
            Dashed?.Invoke();
        }
    }

    public void OnOpen(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            OnBagToggled?.Invoke();
        }
    }

    public void OnUse(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            OnItemUsed?.Invoke();
        }
    }

    public void OnThrow(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            OnItemThrow?.Invoke();
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            OnlnteractPressed?.Invoke();
        }
    }
}
