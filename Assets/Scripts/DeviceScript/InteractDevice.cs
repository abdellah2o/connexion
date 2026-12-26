using UnityEngine;

public class InteractDevice : MonoBehaviour
{
    Vector3 offset;

    void OnMouseDown()
    {
        Vector3 mousePoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        offset = new Vector3(
            mousePoint.x - transform.position.x,
            mousePoint.y - transform.position.y,
            mousePoint.z
        );
    }
    void OnMouseDrag()
    {
        Vector3 mousePoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (mousePoint.x - offset.x > 8)
        {
            mousePoint.x = 8 + offset.x;
        }
        else if(mousePoint.x - offset.x < -8)
        {
            mousePoint.x = -8 + offset.x;
        }

        if (mousePoint.y - offset.y > 4.5f)
        {
            mousePoint.y = 4.5f + offset.y;
        }
        else if(mousePoint.y - offset.y < -2.5f)
        {
            mousePoint.y = -2.5f + offset.y;
        }

        transform.position = new Vector3(mousePoint.x - offset.x, mousePoint.y - offset.y, 0);
    }
}
