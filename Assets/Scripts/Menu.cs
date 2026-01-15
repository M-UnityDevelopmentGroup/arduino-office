using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField]
    private DarkDirector dark;

    [SerializeField]
    private Transform room;

    [SerializeField]
    private RectTransform menuPanel;

    [SerializeField]
    private RectTransform settingsPanel;

    [SerializeField]
    private GameObject MTPSPanel;
    private RectTransform _tempStartPanel;
    private RectTransform _tempExitPanel;

    private void Update() => room.Rotate(Vector3.up * (Time.deltaTime * 15));

    public void StartGame() => StartCoroutine(Dark(false));

    public void Exit() => StartCoroutine(Dark(true));

    public void Settings(bool exit) => StartCoroutine(AnimSettings(exit));

    private IEnumerator AnimSettings(bool exit)
    {
        _tempStartPanel = exit ? settingsPanel : menuPanel;
        _tempExitPanel = exit ? menuPanel : settingsPanel;
        yield return _tempStartPanel.DOAnchorPosY(-1500, 1f, true);
        _tempStartPanel.DOSizeDelta(new Vector2(menuPanel.sizeDelta.x, -3000), 0.5f, true);
        yield return _tempExitPanel.DOAnchorPosY(0, 1f, true);
        _tempExitPanel.DOSizeDelta(new Vector2(menuPanel.sizeDelta.x, 0), 0.5f, true);
    }

    private IEnumerator Dark(bool exit)
    {
        dark.Dark();
        yield return new WaitForSeconds(0.5f);
        if (exit)
            Application.Quit();
        else
            SceneManager.LoadScene("Game");
    }
}
