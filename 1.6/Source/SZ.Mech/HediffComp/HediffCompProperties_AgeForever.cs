using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SZ.Mech;
using UnityEngine;
using Verse;

public class HediffCompProperties_AgeForever : HediffCompProperties
{
    public HediffCompProperties_AgeForever()
    {
        this.compClass = typeof(HediffComp_AgeForever);
    }

}

public class HediffComp_AgeForever : HediffComp
{

}