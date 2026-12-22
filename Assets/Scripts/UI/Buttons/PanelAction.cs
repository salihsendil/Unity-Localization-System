
using UnityEngine;

[RequireComponent(typeof(UIButtonHandler))]
public class PanelAction : BaseUIButtonAction
{
    [Header("References")]
    [SerializeField] private GameObject panel;

    public override void Execute()
    {
        bool willOpen = !panel.activeSelf;

        panel.SetActive(willOpen);
    }
}
