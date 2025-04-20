using UnityEngine;

[CreateAssetMenu(fileName = "New Level Template", menuName = "Scriptable Objects/Level")]
public class Level : ScriptableObject
{
    public int levelNumber;

    public int maxDevices;
    public int maxRouteurs;
    public int maxSwitches;
    public int maxConnections;

    public int minPathLength;
    public int maxPathLength;

    public GameObject sourceComputer;
    public GameObject targetComputer;
}
