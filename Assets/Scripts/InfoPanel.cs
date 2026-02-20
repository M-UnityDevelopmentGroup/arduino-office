using System.Collections;
using MTPS;
using TMPro;
using UnityEngine;

public class InfoPanel : MonoBehaviour
{
    [SerializeField]
    private GameObject model;

    [SerializeField]
    private TMP_Text infoText;

    [SerializeField]
    private TMP_Text titleText;
    public GameObject Model => model;
    public TMP_Text InfoText => infoText;
    public TMP_Text TitleText => titleText;

    private TextPackDirector textdirector;

    private void Awake() => textdirector = FindFirstObjectByType<TextPackDirector>();

    public void CloseInfoPanel()
    {
        GetComponent<FadeInCanvas>().Fade();
        model.GetComponentInChildren<ScaleFade>().Fade();
        StartCoroutine(nameof(Wait));
    }

    public void OpenInfoPanel(GameObject infoModel, string infoDescription, string infoTitle)
    {
        Instantiate(infoModel, Model.transform);
        infoText.text = textdirector.GetKeyFromTextPack(infoDescription);
        titleText.text = textdirector.GetKeyFromTextPack(infoTitle);
    }

    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(0.4f);
        Destroy(model.GetComponentInChildren<ScaleFade>().gameObject);
    }
}
