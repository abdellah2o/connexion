using TMPro;
using UnityEngine;

public class LevelButton : ButtonEvents
{
    private static int compteur = 1;
    public int levelButtonId;

    void Start()
    {
        levelButtonId = compteur++;
        gameObject.GetComponentInChildren<TMP_Text>(true).text = levelButtonId.ToString();
    }

    public override void LoadLevelScene()
    {
        base.LoadLevelScene();

        LevelManager levelManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<LevelManager>();
        levelManager.levelButtonSelected = gameObject;
        levelManager.level = Resources.Load<Level>("Levels/" + levelManager.levelButtonSelected.GetComponentInChildren<TMP_Text>().text);
    }
}
