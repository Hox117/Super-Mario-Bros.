using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// Clase llamada desde una animación que destruye el objeto FireBall
/// </summary>
public class ExplodeFireBall : StateMachineBehaviour
{
    
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Debug.Log("Destruyendo");
        Destroy(animator.gameObject);
    }
}
