using UnityEngine;

public class Cable : MonoBehaviour
{
    private LineRenderer lr;
    [SerializeField]
    private Transform[] points = new Transform[2];

    void Start()
    {
        lr = GetComponent<LineRenderer>();

        // Set the material
        lr.material = new Material(Shader.Find("Sprites/Default"));

        // Set the color
        lr.startColor = Color.black;
        lr.endColor = Color.black;

        // Set the width
        lr.startWidth = 0.1f;
        lr.endWidth = 0.1f;

        // Set the number of vertices
        lr.positionCount = 2;
    }

    public void SetupLine()
    {
        Vector3 verticePos;
        for (int i = 0; i < 2; i++)
        {
            verticePos = new Vector3(points[i].position.x, points[i].position.y, 1);
            lr.SetPosition(i, verticePos);
        }
    }

    // Update is called once per frame
    void Update()
    {
        SetupLine();
    }
}
