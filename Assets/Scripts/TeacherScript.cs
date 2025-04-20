using UnityEngine;
using UnityEngine.UI;

public class TeacherScript : MonoBehaviour
{
    
    public GameObject teacherInteractText;
    private bool playerInRange = false;

    [SerializeField]
    private GameObject teacherPanel;

    private GameObject player;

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

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E)){
            teacherPanel.SetActive(!teacherPanel.activeSelf);
            teacherInteractText.SetActive(!teacherPanel.activeSelf);

            player.GetComponent<PlayerMovement>().enabled = !teacherPanel.activeSelf;
            player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
    }
}
