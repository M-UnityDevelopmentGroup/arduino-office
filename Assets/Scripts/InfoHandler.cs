using UnityEngine;

public class InfoHandler : MonoBehaviour, ITextPackClient
{
    private InfoPanel _infoPanel;

    [SerializeField]
    private string infoTitle;

    [SerializeField]
    [TextArea(3, 10)]
    private string infoDescription;

    [SerializeField]
    private GameObject infoModel;

    public string[] GetKeys() => new string[] { infoTitle, infoDescription };

    public void TextPackUpdate() { }

    private void Awake()
    {
        _infoPanel = FindFirstObjectByType<InfoPanel>(FindObjectsInactive.Include);
    }

    public void ShowInfoPanel()
    {
        _infoPanel.gameObject.SetActive(true);
        _infoPanel.OpenInfoPanel(infoModel, infoDescription, infoTitle);
    }
}
