using UnityEngine;

public class InputManager
{
    public static InputSystem_Actions Inputs { get; private set; }

    static InputManager()
    {
        Inputs = new InputSystem_Actions();
        Inputs.Enable();
    }
}
