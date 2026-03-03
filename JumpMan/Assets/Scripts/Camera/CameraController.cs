using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// Clase que se encarga de gestionar el seguimiento de la cámara al jugador
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    private GameObject _mario;


    
    private float _camXposition;
    private void Start()
    {
        _mario = FindAnyObjectByType<PlayerController>().gameObject;
        _camXposition = transform.position.x;

    }

    private void LateUpdate()
    {
        if (_mario == null)
        {
            Debug.LogWarning("Mario no se ha encontrado en la escena");
            return;
        }
        if (_mario.transform.position.x > _camXposition)
        {
            _camXposition = _mario.transform.position.x;
        }

        transform.position = new Vector3(
        _camXposition,
        transform.position.y,
        transform.position.z);
    }
}
