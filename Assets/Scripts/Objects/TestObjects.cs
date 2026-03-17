using UnityEngine;

public class TestObjects : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Routeur routeur = new Routeur(2);
        Switch s = new Switch(5);
        Computer computer1 = new Computer();
        Computer computer2 = new Computer();
        Computer computer3 = new Computer();
        Computer computer4 = new Computer();
        
        Routeur externe = new Routeur(2);
        Computer admin = new Computer();

        routeur.connectDevice(s);
        s.connectDevice(computer1);
        s.connectDevice(computer2);
        s.connectDevice(computer3);
        s.connectDevice(computer4);

        externe.connectDevice(admin);
        externe.connectDevice(routeur);


        routeur.SetIpAddress("192.168.0.2", 0);
        routeur.SetIpAddress("192.168.0.266", 1);

        computer1.SetIpAddress("255.255.255.255", 0);
        computer2.SetIpAddress("192.168.0", 0);
        computer3.SetIpAddress("192.168.0.", 0);

        Debug.Log("deux routeurs connectés " + routeur.isConnectedTo(externe));

        Debug.Log("switch plein " + s.isFull());

        Debug.Log("les ip du routeur ");
        Debug.Log("bonne ip " + routeur.GetPorts()[0].GetIpAddress() + routeur.haveValidIpAddress(0));
        Debug.Log("mauvaise ip " + routeur.GetPorts()[1].GetIpAddress() + routeur.haveValidIpAddress(1));
        
        Debug.Log("Les ip des pc");
        Debug.Log("bonne ip " + computer1.GetPorts()[0].GetIpAddress() + " " + computer1.haveValidIpAddress(0));
        Debug.Log("mauvaise ip " + computer2.GetPorts()[0].GetIpAddress() + " " + computer2.haveValidIpAddress(0));
        Debug.Log("mauvaise ip " + computer3.GetPorts()[0].GetIpAddress() + " " + computer3.haveValidIpAddress(0));


    }
}
