using UnityEngine;

public class Toolbar : MonoBehaviour
{
    public GameObject network;
    public GameObject configurePanel;
    [SerializeField] private GameObject IPpanel;
    [SerializeField] private GameObject portsCountPanel;
    private Vector3 ipPanelPos;
    private Vector3 portsCountPanelPos;

    public LevelManager levelManager;

    public string deviceTypeMessage;

    void Awake()
    {
        levelManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<LevelManager>();

        ipPanelPos = IPpanel.transform.position;
        portsCountPanelPos = portsCountPanel.transform.position;
    }

    public void ClickAddDeviceButton(string deviceType)
    {
        // Debug.Log(network.transform.childCount - 1);
        if (!configurePanel.activeInHierarchy)
        {
            if (network.transform.childCount - 1 < levelManager.level.maxDevices)
            {
                configurePanel.SetActive(true);
            }
        }

        if (deviceType == "Computer")
        {
            IPpanel.SetActive(true);
            portsCountPanel.SetActive(false);
            portsCountPanel.transform.position = portsCountPanelPos;
        }
        else
        {
            IPpanel.SetActive(false);
            portsCountPanel.SetActive(true);
            portsCountPanel.transform.position = ipPanelPos;
        }

        deviceTypeMessage = deviceType;
    }

    public void ClickAddCable()
    {
        deviceTypeMessage = "Cable";
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            configurePanel.SetActive(false);
        }
    }
}
