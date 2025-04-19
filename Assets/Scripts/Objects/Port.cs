using UnityEngine;

public class Port
{
    // attributes

    private string ipAddress;
    private Port connectedTo;
    private Device parentDevice;

    // constructor
    
    public Port(string ipAddress, Device parentDevice)
    {
        this.ipAddress = ipAddress;
        this.connectedTo = null;
        this.parentDevice = parentDevice;
    }

    // getters and setters

    public Port GetConnectedPort(){
        return connectedTo;
    }
    public Device GetParentDevice(){
        return parentDevice;
    }

    public string GetIpAddress(){
        return ipAddress;
    }
    public void SetIpAddress(string newIP){
        ipAddress = newIP;
    }

    // other methods

    public bool isConnected(){
        return connectedTo != null;
    }

    public void Connect(Port other)
    {
        if (isConnected())
        {
            Debug.Log("Ce port est déjà connecté.");
            return;
        }

        this.connectedTo = other;
        other.connectedTo = this;
    }
    
}
