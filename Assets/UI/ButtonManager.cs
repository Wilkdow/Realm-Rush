using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    int whichTurret = 0;
    public int WhichTurret { get { return whichTurret; } }

   public void SelectTower(int turretIndex)
    {
        whichTurret = turretIndex;
    }
}
