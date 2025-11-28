using System.Collections;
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

    public void CloseInfoPanel()
    {
        GetComponent<FadeInCanvas>().Fade();
        model.GetComponentInChildren<ScaleFade>().Fade();
        StartCoroutine(nameof(Wait));
    }

    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(0.5f);
        Destroy(model.GetComponentInChildren<ScaleFade>().gameObject);
        gameObject.SetActive(false);
    }
}

