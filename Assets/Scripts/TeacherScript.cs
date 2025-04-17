using UnityEngine;
using UnityEngine.UI;

public class TeacherScript : MonoBehaviour
{
    
    public GameObject teacherInteractText;
    private bool playerInRange = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        playerInRange = true;
        if(collision.CompareTag("Player")){
            teacherInteractText.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        playerInRange = false;
        if(collision.CompareTag("Player")){
            teacherInteractText.SetActive(false);
        }
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E)){
            Debug.Log("interaction");
        }
    }
}
