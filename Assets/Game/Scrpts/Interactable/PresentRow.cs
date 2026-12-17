using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PresentRow : MonoBehaviour
{
    [SerializeField] private TMP_Text title;
    [SerializeField] private Image giftIcon;
    [SerializeField] private TMP_Text organics;
    [SerializeField] private TMP_Text metals;
    [SerializeField] private TMP_Text plastics;
    [SerializeField] private Button craftButton;
    [SerializeField] private TMP_Text buttonLabel;

    public void Setup(string presentName, Sprite icon, UnityAction craft)
    {
        title.text = presentName;
        giftIcon.sprite = icon;
        gameObject.name = presentName;
        craftButton.onClick.AddListener(craft);
        gameObject.SetActive(true);
    }

    public void ShowCosts(ResourceManager resources, int organicCost, int metalCost, int plasticCost)
    {
        ShowCost(organics, organicCost, resources.Organics);
        ShowCost(metals, metalCost, resources.Metals);
        ShowCost(plastics, plasticCost, resources.Plastics);
    }

    private void ShowCost(TMP_Text label, int cost, int available)
    {
        label.text = cost.ToString();
        label.color = available >= cost ? Color.white : new Color32(255, 135, 120, 255);
    }

    public void SetState(bool delivered, bool allowed, bool affordable)
    {
        title.text = delivered ? name + "  <size=65%>SENT</size>" : name;
        title.color = delivered ? new Color32(154, 222, 164, 255) : Color.white;
        craftButton.interactable = allowed && affordable;
        buttonLabel.text = affordable ? "CRAFT" : "NEED MORE";
        if (!allowed) buttonLabel.text = "DELIVERED";
        buttonLabel.color = craftButton.interactable ? Color.white : new Color32(218, 204, 185, 255);
    }
}
