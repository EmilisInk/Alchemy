using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ElementSpawner : MonoBehaviour, IPointerDownHandler
{
    public GameObject elementPrefab;
    public Transform mixingArea;
    public ElementData data;
    
    public void OnPointerDown(PointerEventData eventData)
    {
        var newElement = Instantiate(elementPrefab, mixingArea);
        var drag = newElement.GetComponent<DraggableElement>();
        drag.data = data;
        var mixer = newElement.GetComponent<MixingElement>();
        mixer.data = data;

        newElement.GetComponent<Image>().sprite = data.icon;
        //newElement.transform.position = eventData.position;
    }
}
