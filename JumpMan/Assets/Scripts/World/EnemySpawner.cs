
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour,IActivable
{
    [SerializeField] private GameObject Enemy;

    private void Update()
    {
        if (FindObjectOfType<Activador>() != null && FindObjectOfType<Activador>().transform.position.x > transform.position.x && FindObjectOfType<Barredor>()!= null && FindObjectOfType<Barredor>().transform.position.x < transform.position.x)
        {
            Activate();
        } else if (FindObjectOfType<Barredor>() != null && FindObjectOfType<Barredor>().transform.position.x > transform.position.x)
        {
            Destroy(gameObject);
        }
    }
    public void Activate()
    {
        Instantiate (Enemy,transform.position,Quaternion.identity);
        transform.DetachChildren();
        Destroy(this.gameObject);
    }
}
