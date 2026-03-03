using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// NombreNiveles puede ser una Zona, nivel completamente nuevo o escena.
/// Las escenas no siguen la nomenclatura de los niveles y zonas.
/// Las zonas se muestran con un ºX.
/// </summary>
public enum NombreNiveles
{
    N_1_1, ToAnotherLevel, ToAnotherZone, N_1_1º1 ,  FinalScreen, Menu, ScoreScreen
}
