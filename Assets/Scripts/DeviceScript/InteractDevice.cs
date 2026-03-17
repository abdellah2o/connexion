using UnityEngine;

public class InteractDevice : MonoBehaviour
{
    void OnMouseDrag()
    {
        Vector3 mousePoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (mousePoint.x > 8)
        {
            mousePoint.x = 8;
        }
        else if(mousePoint.x < -8)
        {
            mousePoint.x = -8;
        }

        if (mousePoint.y > 4.5f)
        {
            mousePoint.y = 4.5f;
        }
        else if(mousePoint.y < -2.5f)
        {
            mousePoint.y = -2.5f;
        }

        transform.position = new Vector3(mousePoint.x, mousePoint.y, 0);
    }
}
