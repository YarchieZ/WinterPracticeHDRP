using TMPro;
using UnityEngine;

public class PlayerTooltip : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tooltipText;
    private string _hint;

    public void SetHint(string message)
    {
        CancelInvoke(nameof(Hide));
        _hint = message;
        tooltipText.text = message;
    }

    public void Show(string message, float duration = 2f)
    {
        CancelInvoke(nameof(Hide));
        tooltipText.text = message;
        Invoke(nameof(Hide), duration);
    }

    private void Hide()
    {
        tooltipText.text = _hint ?? "";
    }
}
