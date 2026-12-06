using UnityEngine;
using TMPro;

public class DebugOnOff : MonoBehaviour
{
    private bool debug = false;
    private GameObject DDOL;
    private Inventory inventory;
    private GameObject hangarReturn;

    private TMP_Text text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (DDOL == null)
        {
            DDOL = GameObject.Find("DDOL");
        }


        if (inventory == null)
        {
            inventory = DDOL.GetComponent<Inventory>();
        }

        if (text == null)
        {
            text = GetComponent<TextMeshProUGUI>();
        }
        if (hangarReturn == null)
        {
            hangarReturn = GameObject.Find("HangarButton");
        }

        debug = inventory.debug;
        if (debug)
        {
            text.text = "Debug: On";
        }
        else
        {
            text.text = "Debug: Off";
        }

        if (inventory.endless)
        {
            hangarReturn.SetActive(true);
        }
        else
        {
            hangarReturn.SetActive(false);
        }
    }

    public void DebugFlip()
    {
        debug = !debug;
        inventory.debug = debug;

        if (text == null)
        {
            text = GetComponent<TextMeshProUGUI>();
        }

        if (debug)
        {
            text.text = "Debug: On";
        }
        else
        {
            text.text = "Debug: Off";
        }
    }
}
