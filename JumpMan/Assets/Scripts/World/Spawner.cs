using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
   [SerializeField] PlayerController prefabMario;
    void Awake()
    {
        Spawn(CheckCheckPoints());
    }

    private void Spawn(Vector3 transform)
    {
        var mario = GameObject.FindAnyObjectByType<PlayerController>();
        if (mario == null)
        {
            Instantiate(this.prefabMario, transform, Quaternion.identity);
        }
        else
        {
            mario.transform.position = transform;
        }
    }

    private Vector3 CheckCheckPoints()
    {
        CheckPoints[] checkPoints = FindObjectsByType<CheckPoints>(FindObjectsSortMode.None);
        if (checkPoints != null)
        {
            foreach (CheckPoints check in checkPoints)
            {
                if (check.checkpoint == Main.levelManager.checkpoint)
                {
                    return check.transform.position;
                }
            }
        }
        return this.transform.position;
    }
   
}
