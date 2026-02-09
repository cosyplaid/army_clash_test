using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class UnitsCount : MonoBehaviour
{
    private TextMeshProUGUI _unitsAmountText;

    private void Awake() => _unitsAmountText = GetComponent<TextMeshProUGUI>();

    public void UpdateUnitsAmountText(int count)
    {
        _unitsAmountText.text = count.ToString();
    }
}
