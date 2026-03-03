using UnityEngine.InputSystem;

/// <summary>
/// Clase estática accesible desde Main, gestiona los controles utilizables.
/// </summary>
public class InputManager 
{
    private static PlayerInput _actions;
    
    public static PlayerInput Actions {
        get {
            if (_actions == null)
            {
                _actions = new PlayerInput();
            }
            return _actions;
        }
        
    }

    /// <summary>
    /// Cambia el Mapa de Inputs
    /// </summary>
    /// <param name="mapToActivate"> Mapa de Inputs a Activar</param>
    public static void SwitchMap(InputActionMap mapToActivate)
    {
        _actions.Disable();

        mapToActivate.Enable();
    }
}
