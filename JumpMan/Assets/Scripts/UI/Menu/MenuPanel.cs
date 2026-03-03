using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuPanel : MonoBehaviour, ICancelHandler
{

    public GameObject seleccionPorDefecto;

    public void OnCancel(BaseEventData eventData)
    {
        Debug.Log("Cancel detectado");

        FindObjectOfType<MenuNavigation>().GoBack();
    }

}
