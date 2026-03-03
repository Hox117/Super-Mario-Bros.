using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Clase del Bloque Question Block proveniente de Block Base.
/// --Agrega sistema de generación de Objetos.
/// </summary>
public class BrickBlock : BlockBase
{
    [SerializeField] GameObject _breakBricks;

    [SerializeField] AudioClip _audioColision;
    public override void CheckHit()
    {
        _inAnimation = true;
        base.CheckHit();
    }

    protected override IEnumerator hitAnim(Transform transform, Vector3 ubicacionInicial, float velocidad, float offsetY, bool retrocede)
    {
        AudioManager.PlayAudio(_audioColision);
        _isActivated = true;
        Vector3 posicionObjetivo = ubicacionInicial + Vector3.up * offsetY;
        do
        {
            this.MoveTowards(transform, posicionObjetivo, velocidad);
            yield return null;
        } while (transform.position != posicionObjetivo);

        posicionObjetivo = ubicacionInicial;

        CheckDestroyable();

        if (retrocede)
        {
            do
            {
                MoveTowards(transform, posicionObjetivo, velocidad);
                yield return null;
            } while (transform.position != posicionObjetivo);
        }
        posicionObjetivo = transform.position + Vector3.up * offsetY; ;

        if (_coinsDropped)
        {
            GetComponent<Animator>().SetBool("isBlocked", true);
        }
        else
        {
            _isActivated = false;

        }
        _inAnimation = false;
    }

    private void CheckDestroyable()
    {
        if (Main.GameManager.MarioState != EstadosMario.child && _NumberCoinsToDrop == 0)
        {

            Instantiate(_breakBricks, transform.position, Quaternion.identity);
            Object.Destroy(this.gameObject);
        }
    }
}
