using System.Collections;
using System.Collections.Generic;
using UnityEngine;

interface IBuyable
{
    int GetPrice();

    bool PlayerAccessibility { get; set; }
}
