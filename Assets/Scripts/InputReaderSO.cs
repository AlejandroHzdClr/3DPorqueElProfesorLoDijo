using System;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "InputReaderSO", menuName = "Scriptable Objects/InputReaderSO")]
public class InputReaderSO : ScriptableObject, MyInputActions.IGameplayActions
{
    public event Action OnJumpStarted, OnJumpPerformed, OnJumpCanceled;
    public event Action<int> OnNewItem;
    public event Action<float> MouseOnNewItem;

    public event Action<Vector2> OnMoveEvent; //Cuando se dispare este evento pasará un Vector2
    //Entidad que se encarga de leer los inputs y lanzar eventos
    private MyInputActions _inputSystemActions;
    
    private void OnEnable()
    {
        _inputSystemActions = new MyInputActions();
        _inputSystemActions.Gameplay.Enable();
        _inputSystemActions.UI.Disable();
        _inputSystemActions.Gameplay.AddCallbacks(this);
    }

    private void OnDisable()
    {
        _inputSystemActions.Gameplay.Disable();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            
        }
        else if (context.performed)
        {
            
        }
        else
        {
            
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        OnMoveEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnMouseNextItem(InputAction.CallbackContext context)
    {
        MouseOnNewItem?.Invoke(context.ReadValue<float>());
    }

    public void OnItem1(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            OnNewItem?.Invoke(0);
        }
    }

    public void OnItem2(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            OnNewItem?.Invoke(1);
        }
    }

    public void OnItem3(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            OnNewItem?.Invoke(2);
        }
    }

    public void OnItem4(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            OnNewItem?.Invoke(3);
        }
    }
}
