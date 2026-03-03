using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Clase del objeto PointDrop que muestra una puntuación que se desplaza por la escena por unos segundos y luego desaparece
/// </summary>
public class PuntosDrop : MonoBehaviour
{
    TextMeshPro textMeshPro;
    private void Awake()
    {
        textMeshPro = GetComponent<TextMeshPro>();
        if (textMeshPro == null) Debug.Log("AIUDA");
    }
    private void Start()
    {
        GetComponent<Rigidbody2D>().velocity = new Vector2(1f, 1f).normalized * .7f;
        StartCoroutine(WaitTodie());
    }
    public void Init(int points)
    {
        if (points > 0)
        {
            textMeshPro.text = points.ToString();
        } else
        {
            Main.GameManager.ChangeVidas(1);
            textMeshPro.text = "1UP";
        }
    }

    IEnumerator WaitTodie()
    {
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }

}
