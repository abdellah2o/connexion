using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonEvents : MonoBehaviour
{
    public GameObject welcomeUI;
    public GameObject levelSelectionUI;

    public TMP_Text sentenceDialogue;
    
    public void LoadLevelScene(string levelName){
        SceneManager.LoadScene(levelName);
    }

    public void LoadLevelSelection(){
        welcomeUI.SetActive(false);
        levelSelectionUI.SetActive(true);
    }

    public void LoadWelcomeUI(){
        levelSelectionUI.SetActive(false);
        welcomeUI.SetActive(true);
    }

    private IEnumerator DialogueEffect(TMP_Text actualText, string sentenceToDisplay){
        actualText.text = "";
        
        for (int i = 0; i < sentenceToDisplay.Length; i++)
        {
            actualText.text += sentenceToDisplay[i];
            yield return new WaitForSeconds(0.03f);
        }
    }

    public void ChangeSentence(string sentenceToDisplay){
        StopAllCoroutines();
        StartCoroutine(DialogueEffect(sentenceDialogue, sentenceToDisplay));
    }
}
