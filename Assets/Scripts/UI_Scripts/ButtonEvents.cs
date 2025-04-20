using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonEvents : MonoBehaviour
{
    public void LoadLevelScene(){
        SceneManager.LoadScene("LevelScene");
    }
}
