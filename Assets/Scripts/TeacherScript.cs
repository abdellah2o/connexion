using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class TeacherScript : MonoBehaviour
{
    
    public GameObject teacherInteractText;
    private bool playerInRange = false;

    [SerializeField]
    private GameObject teacherPanel;

    private GameObject player;
    public GameObject manager;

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
        if(collision.CompareTag("Player") && teacherInteractText != null){
            teacherInteractText.SetActive(false);
        }
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        manager = GameObject.FindGameObjectWithTag("GameController");
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E)){
            teacherPanel.SetActive(!teacherPanel.activeSelf);
            teacherInteractText.SetActive(!teacherPanel.activeSelf);

            if (teacherPanel.activeInHierarchy)
            {
                GameObject canva = GameObject.FindGameObjectWithTag("Canva");
                if (canva.GetComponent<ButtonEvents>().sentenceDialogue.text == "")
                {
                    canva.GetComponent<ButtonEvents>().ChangeSentence("Bonjour, quel bon vent vous amène ?");
                }
            }

            player.GetComponent<PlayerMovement>().enabled = !teacherPanel.activeSelf;
            player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
    }
}
