using System.Collections.Generic;
using UnityEngine;

public abstract class Device
{
    // attributes

    private string deviceName;

    public static int idCounter = 0;
    private int deviceId;

    private List<Port> ports;
    private int portsCount;

    // constructor

    public Device(string deviceName, int portsCount)
    {
        this.deviceName = deviceName;
        this.ports = new List<Port>();
        this.portsCount = portsCount;

        for (int i = 0; i < portsCount; i++)
        {
            this.ports.Add(new Port("", this));
        }

        deviceId = ++idCounter;
    }

    // getters and setters

    public string GetDeviceName()
    {
        return deviceName;
    }

    public int GetDeviceId()
    {
        return deviceId;
    }

    public List<Port> GetPorts()
    {
        return ports;
    }

    public int GetPortsCount()
    {
        return portsCount;
    }

    // other methods

    public bool isConnectedTo(Device other)
    {
        foreach (Port port in ports)
        {
            if (port.GetConnectedPort().GetParentDevice() == other)
            {
                return true;
            }
        }
        return false;
    }

    public bool isFull()
    {
        return ports.Count >= portsCount;
    }

    public bool connectDevice(Device other)
    {
        if (this.isFull())
        {
            Debug.Log("Impossible de brancher un nouveau port... Ils sont déjà tous branchés.");
            return false;
        }
        else if (other.isFull())
        {
            Debug.Log("Impossible de brancher sur l'autre machine... Ses ports sont tous occupés");
            return false;
        }
        else
        {
            if (this.isConnectedTo(other))
            {
                Debug.Log("Ces appareils sont déjà connectés...");
                return false;
            }
            else
            {
                Port newLocalPort = new Port("", this);
                Port newOtherPort = new Port("", other);

                this.ports.Add(newLocalPort);
                other.GetPorts().Add(newOtherPort);

                newLocalPort.Connect(newOtherPort);

                return true;
            }
        }
    }

    public override string ToString()
    {
        return deviceName + " avec " + portsCount + " ports.";
    }
}
