using UnityEngine;

public class Computer : AddressableDevice
{
    // constructor

    public Computer() : base("Ordinateur", 1)
    {
        // see the superclass constructor
    }

    public void SetIpAddress(string newIP)
    {
        SetIpAddress(newIP, 0);
    }

    public override string ToString()
    {
        return base.ToString();
    }

}
