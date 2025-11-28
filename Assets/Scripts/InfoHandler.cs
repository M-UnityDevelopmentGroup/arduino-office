using UnityEngine;

public class InfoHandler : MonoBehaviour
{
    private InfoPanel _infoPanel;

    [SerializeField]
    private string infoTitle;

    [SerializeField]
    [TextArea(3, 10)]
    private string infoDescription;

    [SerializeField]
    private GameObject infoModel;

    private void Awake()
    {
        _infoPanel = FindFirstObjectByType<InfoPanel>(FindObjectsInactive.Include);
    }

    public void ShowInfoPanel()
    {
        Instantiate(infoModel, _infoPanel.Model.transform);
        _infoPanel.InfoText.text = infoDescription;
        _infoPanel.TitleText.text = infoTitle;
        _infoPanel.gameObject.SetActive(true);
    }
}
