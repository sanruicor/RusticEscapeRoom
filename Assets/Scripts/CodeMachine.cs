using TMPro;
using UnityEngine;

public class CodeMachine : MonoBehaviour
{
    [SerializeField] private LightSwitch[] bits;
    [SerializeField] private TextMeshProUGUI display;

    void Start()
    {
        foreach (LightSwitch bit in bits)
        {
            bit.lightSwitchStatusChanged.AddListener(BitChanged);
        }
    }

    private void BitChanged(LightSwitch lightSwitch, LightSwitch.SwitchStatus status)
    {
        Debug.Log("[CodeMachine] BitChanged");
        int number = 0;
        int powerOf2 = 1;
        foreach (LightSwitch bit in bits)
        {
            if (bit.Status == LightSwitch.SwitchStatus.On)
            {
                number += powerOf2;
            }
            powerOf2 *= 2;
        }
        Debug.Log("[CodeMachine] " + number);
        display.text = number.ToString();
        GameManager.instance.CheckCodeMachine(number);
    }
}
