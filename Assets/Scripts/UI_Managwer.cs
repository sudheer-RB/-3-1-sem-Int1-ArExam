using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_Managwer : MonoBehaviour
{
    public static UI_Managwer instance;
    public TextMeshProUGUI text;
    public GameObject txt_go;
    private void Start()
    {
        instance = this;
    }
    public void Set_Text(int i)
    {
        text.text = i.ToString();
    }
}
