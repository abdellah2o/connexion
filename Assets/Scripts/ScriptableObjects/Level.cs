using UnityEngine;

[CreateAssetMenu(fileName = "New Level Template", menuName = "Scriptable Objects/Level")]
public class Level : ScriptableObject
{
    public int maxDevices;
    public int maxRouteurs;
    public int maxSwitches;
    public int maxConnections;

    public int minPathLength;
    public int maxPathLength;
}
