using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConfigureMachine : MonoBehaviour
{
    [SerializeField] private Toolbar toolbar;
    [SerializeField] private GameObject network;
    [SerializeField] private TMP_InputField textIP;
    [SerializeField] private TMP_InputField textPortsCount;

    [SerializeField] private GameObject cablePrefab;

    public void AddDevice()
    {
        GameObject gameObjectDevice = Resources.Load<GameObject>("Prefabs/" + toolbar.deviceTypeMessage);
        GameObject instance = Instantiate(gameObjectDevice, network.transform);

        if (toolbar.deviceTypeMessage == "Computer")
        {
            instance.GetComponent<ComputerDevice>().computer.SetIpAddress(textIP.text);
        }
        else if (toolbar.deviceTypeMessage == "Routeur")
        {
            instance.GetComponent<RouteurDevice>().routeur = new Routeur(int.Parse(textPortsCount.text.Trim()));
        }
        else if (toolbar.deviceTypeMessage == "Switch")
        {
            Debug.Log("text : " + textPortsCount.text + "; type : " + textPortsCount.text.GetType());
            instance.GetComponent<SwitchDevice>().mySwitch = new Switch(int.Parse(textPortsCount.text));
        }

        textIP.text = "";
        textPortsCount.text = "";

        print(instance.ToString());

        gameObject.SetActive(false);

    }

    public void AddCable()
    {
        // Empty GameObject which contains every cable on the scene
        Transform cables = network.transform.Find("Cables");

        GameObject cable = Instantiate(cablePrefab, network.transform);
        cable.transform.SetParent(cables);
        
    }
}
