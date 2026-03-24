using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MixingElement : MonoBehaviour
{
    public ElementData data;
    public GameObject elementPrefab;

    private RectTransform rectTransform;

    Rect getWorldRect(RectTransform rt)
    {
        var corners = new Vector3[4];
        rt.GetWorldCorners(corners);
        return new Rect(
            corners[0].x,
            corners[0].y,
            corners[2].x - corners[0].x,
            corners[2].y - corners[0].y
            );
    }

    bool IsOverlapping(MixingElement other)
    {
        var a = getWorldRect(rectTransform);
        var b = getWorldRect(other.rectTransform);

        return a.Overlaps(b);
    }

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void checkOverlap()
    {
        //todo: optimize
        var all = FindObjectsOfType<MixingElement>();

        foreach (var other in all)
        {
            if (other == this) continue;

            if (IsOverlapping(other))
            {
                var result = RecipeManager.instance.GetResult(data, other.data);

                if(result != null)
                {
                    CreateResult(result);
                    Destroy(other.gameObject);
                    Destroy(gameObject);
                    return;
                }
            }
        }
    }

    private void CreateResult(ElementData result)
    {
        var newElement = Instantiate(elementPrefab, transform.parent);
        var drag = newElement.GetComponent<DraggableElement>();
        drag.data = result;
        var mixer = newElement.GetComponent<MixingElement>();
        mixer.data = result;

        newElement.GetComponent<UnityEngine.UI.Image>().sprite = data.icon;
    }
}
