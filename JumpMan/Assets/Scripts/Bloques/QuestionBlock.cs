using System.Collections;
using UnityEngine;

/// <summary>
/// Clase del Bloque Question Block proveniente de Block Base.
/// --Agrega sistema de generación de Objetos.
/// </summary>
public class QuestionBlock : BlockBase
{
    /// <summary>
    /// Item para soltar
    /// </summary>
    [SerializeField] private GameObject _itemInside;

    [SerializeField] protected AudioClip _audioDropItem;

    public override void CheckHit()
    {
        if (!_isActivated)
        {
            base.CheckHit();
            if (PuedeSoltarObjeto())
            {
                GameObject item = Instantiate(
                     _itemInside,
                     new Vector3(
                         transform.position.x,
                         transform.position.y,
                         transform.position.z + 0.1f
                         ),
                     transform.rotation
                 );
                StartCoroutine(SpawnItem(item));
            }
        }


        GetComponent<Animator>().SetBool("isBlocked", true);
    }

    private bool PuedeSoltarObjeto()
    {
        return _itemInside != null && _velocityItemInside != 0 && _offsetItemInside != 0;
    }

    /// <summary>
    /// Crea el objeto y lo activa para que pueda hacer su lógica tras unos segundos
    /// </summary>

    protected virtual IEnumerator SpawnItem(GameObject item)
    {
        AudioManager.PlayAudio(_audioDropItem);
        yield return StartCoroutine(
            hitAnim(item.transform, item.transform.position, _velocityItemInside, _offsetItemInside, false)
        );


        if (item.GetComponent<PowerUp>() != null)
        {
            item.GetComponent<PowerUp>().Activate();
        }

        if (item.GetComponent<Star>() != null)
        {
            item.GetComponent<Star>().Activate();
        }
        if (item.GetComponent<VidaExtra>() != null)
        {
            item.GetComponent<VidaExtra>().Activate();
        }
    }


}
