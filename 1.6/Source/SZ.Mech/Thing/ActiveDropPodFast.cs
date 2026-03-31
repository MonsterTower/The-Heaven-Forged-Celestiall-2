using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

public class ActiveDropPodFast : ActiveTransporter
{
    protected override void Tick()
    {
        age += 100;
        base.Tick();
    }
}

