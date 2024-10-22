using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GoldBalance : MonoBehaviour
{
    TMP_Text tmp;

    void Awake()
    {
        tmp = GetComponent<TMP_Text>();
    }

    public void UpdateCurrentBalance(int balance)
    {
        tmp.text = "Gold: " + balance.ToString();
    }
}
