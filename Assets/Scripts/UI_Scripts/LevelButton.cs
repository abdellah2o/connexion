using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelButton : MonoBehaviour
{
    private static int compteur = 1;
    public int levelButtonId;

    void Start()
    {
        levelButtonId = compteur++;
        gameObject.GetComponentInChildren<TMP_Text>(true).text = levelButtonId.ToString();
    }

    public void LoadLevel()
    {
        SceneManager.LoadScene(levelButtonId.ToString());
    }

}
