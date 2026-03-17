using System;
using TMPro;
using UnityEngine;

public class ConfigureMachine : MonoBehaviour
{
    [SerializeField] private Toolbar toolbar;
    [SerializeField] private GameObject network;
    [SerializeField] private GameObject textIP;
    [SerializeField] private TMP_Text textPortsCount;

    public void AddDevice()
    {
        GameObject gameObjectDevice = Resources.Load<GameObject>("Prefabs/" + toolbar.deviceTypeMessage);
        GameObject instance = Instantiate(gameObjectDevice, network.transform);

        if (toolbar.deviceTypeMessage == "Computer")
        {
            instance.GetComponent<ComputerDevice>().computer.SetIpAddress(textIP.GetComponent<TMP_Text>().text);
        }
        else if (toolbar.deviceTypeMessage == "Routeur")
        {
            instance.GetComponent<RouteurDevice>().routeur = new Routeur(int.Parse(textPortsCount.GetComponent<TMP_Text>().text));
        }
        else if (toolbar.deviceTypeMessage == "Switch")
        {
            instance.GetComponent<SwitchDevice>().mySwitch = new Switch(int.Parse(textPortsCount.text));
        }

        textIP.GetComponent<TMP_Text>().text = "";
        textPortsCount.GetComponent<TMP_Text>().text = "";

        print(instance.ToString());

        gameObject.SetActive(false);

    }
}
