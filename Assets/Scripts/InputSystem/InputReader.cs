
using UnityEngine;
using UnityEngine.InputSystem;
using System;

[CreateAssetMenu(menuName = "Input Reader")]
public class InputReader : ScriptableObject, MyAction.IGameplayActions,
    MyAction.IBuildingActions, MyAction.IBaseActions, MyAction.IInventoryActions
{
    // Base Events
    public event Action<Vector3> MoveEvent;
    public event Action<Vector2> LookEvent;
   
    // Gameplay Events
    public event Action InteractEvent;
    public event Action EnterBuildingModeEvent;
    public event Action EnterInventoryEvent;
    
    // Building Events
    public event Action ExitBuildingModeEvent;
    public event Action BuildEvent;
    public event Action<int> SelectBuildPieceEvent;
    
    // Inventory Events
    public event Action ExitInventoryEvent;
    
    
    private MyAction _inputActions;
    
    private void OnEnable()
    {
        if (_inputActions == null)
        {
            _inputActions = new MyAction();
            _inputActions.Gameplay.SetCallbacks(this);
            _inputActions.Building.SetCallbacks(this);
            _inputActions.Base.SetCallbacks(this);
            _inputActions.Inventory.SetCallbacks(this);
        }

        InitializeInputModes();
    }
    
    private void InitializeInputModes()
    {
        _inputActions.Base.Enable();
        _inputActions.Gameplay.Enable();
        _inputActions.Building.Disable();
        _inputActions.Inventory.Disable();
    }
    
    private void EnterBuildingMode()
    {
       _inputActions.Building.Enable();
       _inputActions.Gameplay.Disable();
       
         
    }
    private void ExitBuildingMode()
    {
        _inputActions.Building.Disable();
        _inputActions.Gameplay.Enable();
    }
    
    private void EnterInventory()
    {
        _inputActions.Inventory.Enable();
        _inputActions.Gameplay.Disable();
        _inputActions.Building.Disable();
        _inputActions.Base.Disable();
    }
    private void ExitInventory()
    {
        _inputActions.Inventory.Disable();
        _inputActions.Gameplay.Enable();
        _inputActions.Building.Disable();
        _inputActions.Base.Enable();
    }
    
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            InteractEvent?.Invoke();
        }
    }
    
    public void OnExitBuildingMode(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            ExitBuildingModeEvent?.Invoke();
            ExitBuildingMode();
        }
    }

    public void OnSelectBuildPiece(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            int index = (int)context.ReadValue<float>();
            SelectBuildPieceEvent?.Invoke(index);
        }
    }

    public void OnBuild(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            BuildEvent?.Invoke();
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
       MoveEvent?.Invoke(context.ReadValue<Vector3>());
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        LookEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnEnterInventory(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            EnterInventoryEvent?.Invoke();
            EnterInventory();
        }
    }

    public void OnEnterBuildingMode(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            EnterBuildingModeEvent?.Invoke();
            EnterBuildingMode();
        }
    }

    public void OnExitInventory(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            ExitInventoryEvent?.Invoke();
            ExitInventory();
        }
    }
}
