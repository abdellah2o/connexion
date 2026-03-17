using System.Collections.Generic;
using UnityEngine;

public class Switch : Device
{
    // constructor
    
    public Switch(int portsCount) : base("Switch", portsCount){
        // see the superclass constructor
    }

    public override string ToString()
    {
        return base.ToString();
    }
}