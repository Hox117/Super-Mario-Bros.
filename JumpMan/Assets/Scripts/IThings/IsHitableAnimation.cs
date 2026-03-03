using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Interfaz que define que un objeto es golpeable
/// </summary>
public interface IsHitableAnimation 
{
    /// <summary>
    /// Código que ejecuta la lógica de golpeo
    /// </summary>
    void CheckHit();
}
