using System.Collections.Generic;
using UnityEngine;

public class Routeur : AddressableDevice
{
    // constructor

    public Routeur(int portCount) : base("Routeur", portCount)
    {
        // see the superclass constructor
    }

    public override string ToString()
    {
        return base.ToString();
    }
}
