using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// Clase del Bloque Invisible Block proveniente de Question Block.
/// --Comprueba la posicion de los pies de Mario y activa su collider en base a ello.
/// </summary>
public class InvisibleBlock : QuestionBlock
{
    SpriteRenderer _spriteRenderer;
    
    protected override void Start()
    {
        base.Start();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        if ( _spriteRenderer != null )
        _spriteRenderer.enabled = false;
    }
    private void Update()
    {
        CheckPiesMario();
    }
   
    /// <summary>
    /// Si la posicion de Mario es mas alta que la del bloque, no hay colision
    /// </summary>
   void CheckPiesMario()
    {
        if (_mario == null) return;
        float piesMario = _mario.transform.position.y + _mario.transform.lossyScale.y / 2;
        float posicionBloque = transform.position.y - transform.localScale.y / 2;

        if (piesMario > posicionBloque && !_isActivated)
        {
            GetComponent<Collider2D>().enabled = false;
        }
        else
        {
            StartCoroutine(waitForSeconds());
        }
    }

    IEnumerator waitForSeconds()
    {
        yield return new WaitForSeconds(0.1f);
        GetComponent<Collider2D>().enabled = true;
    }

    public override void CheckHit()
    {
        if (!_isActivated)
        base.CheckHit();
    }


    protected override  IEnumerator hitAnim(Transform transformActual, Vector3 transformOriginal, float Velocidad, float OffsetY, bool Return)
    {
        _isActivated = true;
        _inAnimation = true;
        _spriteRenderer.enabled = true;
        Vector3 PosicionObjetivo = transformOriginal + Vector3.up * OffsetY;
        do
        {
            this.MoveTowards(transformActual, PosicionObjetivo, Velocidad);
            yield return null;
        } while (transformActual.position != PosicionObjetivo);

        PosicionObjetivo = transformOriginal;

       
        if (Return)
        {
            do
            {
                MoveTowards(transformActual, PosicionObjetivo, Velocidad);
                yield return null;
            } while (transformActual.position != PosicionObjetivo);
        }
        PosicionObjetivo = transformActual.position + Vector3.up * OffsetY; ;

        GetComponent<Animator>().SetBool("isBlocked", true);
        _inAnimation = false;
    }

  


}
