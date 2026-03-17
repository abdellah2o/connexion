using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AddressableDevice : Device
{
    // constructors

    public AddressableDevice(string deviceName, int portsCount) : base(deviceName, portsCount)
    {
        // see the superclass constructor
    }

    // getters and setters

    public void SetIpAddress(string newIP, int i)
    {
        this.GetPorts()[i].SetIpAddress(newIP);
    }

    // other methods

    public bool haveValidIpAddress(int index)
    {
        // variable index is the index of the Port we work on, in the ports List
        string ip = this.GetPorts()[index].GetIpAddress();

        if (string.IsNullOrWhiteSpace(ip))
        {
            return false;
        }

        int j = 0;
        string segment;
        for (int i = 0; i < 4; i++)
        {
            segment = "";
            while (j < ip.Length && char.IsDigit(ip[j]))
            {
                segment += ip[j];
                j++;
                if (segment.Length > 3)
                {
                    return false;
                }
            }

            if (segment.Length == 0 || (segment.Length > 1 && segment[0] == '0'))
            {
                return false;
            }

            int segmentValue = int.Parse(segment);
            if (segmentValue > 255 || segmentValue < 0)
            {
                return false;
            }

            if (i < 3)
            {
                if (j >= ip.Length || ip[j] != '.')
                {
                    return false;
                }
                j++;
            }

        }

        return true;
    }

    public override string ToString()
    {
        return base.ToString();
    }

}