using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerInputManager : MonoBehaviour
{
    PlayerInput playerInput;
    
     /// <summary>
    /// Used for the A button. Can call started, performed, canceled.
    /// <param name="started">When A is pressed</param>
    /// <param name="inProgess">When A is held down</param>
    /// <param name="canceled">When A is no longer pressed/held down</param>
    /// </summary>
    public TrackedAction aButton = new TrackedAction("A Pressed");
    
    /// <summary>
    /// Used for The B button. Can call started, performed, canceled.
    /// <param name="started">When B is pressed</param>
    /// <param name="inProgess">When B is held down</param>
    /// <param name="canceled">When B is no longer pressed/held down</param>
    /// </summary>
    public TrackedAction bButton = new TrackedAction("B Pressed");

    public TrackedActionGroup aOrB;
    
    /// <summary>
    /// Used for the dpad. call ReadValue.
    /// <param name="ReadValue">Returns the dpad inputs as a Vector2</param>
    /// </summary>
    public TrackedAction dpad = new TrackedAction("Dpad");

    string CurrentControlScheme { get; set; }
    public event System.Action<string> ControlSchemeChanged;
    
    readonly List<TrackedAction> tracked = new();
    readonly Dictionary<System.Guid, TrackedAction> byId = new();
    
    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        
        aOrB = new TrackedActionGroup(aButton, bButton);
        
        var fields = GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        foreach (var field in fields)
        {
            if(field.FieldType == typeof(TrackedAction) && field.GetValue(this) is TrackedAction t)
                tracked.Add(t);
        }
    }

    void Start()
    {
        // Sets up all the inputs.
        foreach (var t in tracked)
        {
            var action = playerInput.actions.FindAction(t.Name, throwIfNotFound: true);
            t.Bind(action);
            byId[action.id] = t;

            action.started += OnStarted;
            action.performed += OnPerformed;
            action.canceled += OnCanceled;
        }

        CurrentControlScheme = playerInput.currentControlScheme;
    }

    void OnDestroy()
    {
        foreach (var t in tracked)
        {
            if(t.Action == null) continue;
            t.Action.started -= OnStarted;
            t.Action.performed -= OnPerformed;
            t.Action.canceled -= OnCanceled;
        }
        byId.Clear();
    }

    void OnStarted(InputAction.CallbackContext ctx) =>
        byId[ctx.action.id].Record(InputActionPhase.Started);

    void OnPerformed(InputAction.CallbackContext ctx) =>
        byId[ctx.action.id].Record(InputActionPhase.Performed);

    void OnCanceled(InputAction.CallbackContext ctx) =>
        byId[ctx.action.id].Record(InputActionPhase.Canceled);

    // When switching controller scheme. eg keyboard -> gamepad
    void OnControllerChanged(PlayerInput input)
    {
        CurrentControlScheme = input.currentControlScheme;
        ControlSchemeChanged?.Invoke(CurrentControlScheme);
    }
}

public class TrackedAction
{
    public string Name { get; }
    public InputAction Action { get; private set; }
    
    public TrackedAction(string actionName) => Name = actionName;
    
    int startedFrame = -1;
    int performedFrame = -1;
    int canceledFrame = -1;

    public bool started => startedFrame == Time.frameCount;
    public bool performed => performedFrame == Time.frameCount;
    public bool inProgress => phase == InputActionPhase.Started || phase == InputActionPhase.Performed;
    public bool canceled => canceledFrame == Time.frameCount;
    
    public Vector2 ReadValue => Action.ReadValue<Vector2>();

    public InputActionPhase phase { get; private set; } = InputActionPhase.Waiting;

    /// <summary>
    /// Binds this TrackedAction to an InputAction
    /// </summary>
    /// <param name="action">The InputAction to bind</param>
    internal void Bind(InputAction action)
    {
        Action = action;
        startedFrame = performedFrame = canceledFrame = -1;
    }

    /// <summary>
    /// When pressing a button
    /// </summary>
    /// <param name="newPhase">The current phase of the input</param>
    internal void Record(InputActionPhase newPhase)
    {
        phase = newPhase;

        switch (newPhase)
        {
            case InputActionPhase.Started: startedFrame = Time.frameCount; break;
            case InputActionPhase.Performed: performedFrame = Time.frameCount; break;
            case InputActionPhase.Canceled: canceledFrame = Time.frameCount; break;
        }
    }
}

public class TrackedActionGroup
{
    readonly TrackedAction[] actions;
    
    public TrackedActionGroup(params TrackedAction[] actions) => this.actions = actions;
    
    public bool started    => Any(a => a.started);
    public bool performed  => Any(a => a.performed);
    public bool inProgress => Any(a => a.inProgress);
    public bool canceled   => Any(a => a.canceled);

    bool Any(System.Func<TrackedAction, bool> check)
    {
        foreach (var a in actions)
            if (check(a))
                return true;
        
        return false;
    }
}