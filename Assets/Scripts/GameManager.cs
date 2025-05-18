using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject buttonPrefab;
    public GameObject content;

    public int levelCount;

    void Start()
    {
        DontDestroyOnLoad(gameObject);

        for (int i = 0; i < levelCount; i++)
        {
            Instantiate(buttonPrefab, buttonPrefab.transform.position, Quaternion.identity, content.transform);
        }

    }
}
