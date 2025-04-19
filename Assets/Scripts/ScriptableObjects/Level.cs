using UnityEngine;

[CreateAssetMenu(fileName = "New Level Template", menuName = "Scriptable Objects/Level")]
public class Level : ScriptableObject
{
    public int levelNumber;

    public bool isConnectedToInternet;

    public int serverCount;
    public int[] pcCount;
}
