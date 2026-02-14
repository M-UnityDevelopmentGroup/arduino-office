using System;
using System.Collections;
using MiniGames;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MiniGameHandler : MonoBehaviour, ITextPackClient
{
    [SerializeField]
    private CanvasGroup CanvasGroup;

    [SerializeField]
    private GameObject[] Schemes;

    [SerializeField]
    private string[] SchemeNames;

    [SerializeField]
    private TMP_Text SchemeNameText;

    [SerializeField]
    private DarkDirector Dark;

    [SerializeField]
    private GameObject returnButton;

    [SerializeField]
    private GameObject doneButton;

    [SerializeField]
    private ConnectAlert Alert;

    private MiniGamesTypes CurrentCHID;
    private string CurrentPuzzle;
    public bool IsEnded;
    const string MorseCodeScene = "Puzzle1";
    const string GarlandScene = "Puzzle2";
    const string VaultScene = "Puzzle3";
    const string DoorScene = "Puzzle4";
    private GameObject CurrentScheme;
    private bool busy;

    public string[] GetKeys() => SchemeNames;

    public void TextPackUpdate() { }

    private void Awake()
    {
        CurrentCHID = (MiniGamesTypes)
            Enum.Parse(typeof(MiniGamesTypes), PlayerPrefs.GetString("CHID", "NULL"));
        switch (CurrentCHID)
        {
            case MiniGamesTypes.MorseCode:
                CurrentPuzzle = MorseCodeScene;
                CurrentScheme = Schemes[0];
                SchemeNameText.text = SchemeNames[0];
                break;
            case MiniGamesTypes.Garland:
                CurrentPuzzle = GarlandScene;
                CurrentScheme = Schemes[1];
                SchemeNameText.text = SchemeNames[1];
                break;
            case MiniGamesTypes.VaultUnlock:
                CurrentPuzzle = VaultScene;
                CurrentScheme = Schemes[2];
                SchemeNameText.text = SchemeNames[2];
                break;
            case MiniGamesTypes.DoorUnlock:
                CurrentPuzzle = DoorScene;
                CurrentScheme = Schemes[3];
                SchemeNameText.text = SchemeNames[3];
                break;
            case MiniGamesTypes.NULL:
                Debug.LogError("CHID is not defined in NPC");
                break;
            default:
                Debug.LogError("CHID has no actions to do");
                break;
        }
        Instantiate(CurrentScheme, CanvasGroup.transform);
    }

    public void GameHandler()
    {
        StopAllCoroutines();
        StartCoroutine(LoadGame(CurrentPuzzle));
        PlayerPrefs.SetString("CHID", "NULL");
    }

    private IEnumerator LoadGame(string SceneToLoad)
    {
        Dark.Dark();
        yield return new WaitForSeconds(1);
        returnButton.SetActive(true);
        CanvasGroup.blocksRaycasts = false;
        CanvasGroup.interactable = false;
        Dark.UnDark();
        //Alert.gameObject.SetActive(true);
        //yield return Alert.WaitUntilConnectionChange(true, true);
        SceneManager.LoadScene(SceneToLoad, LoadSceneMode.Additive);
    }

    public void UnLoadGame()
    {
        SceneManager.UnloadSceneAsync(CurrentPuzzle);
    }

    public void ReturnToSchemeMenu()
    {
        if (!busy)
        {
            busy = true;
            StartCoroutine(Return());
        }
    }

    public IEnumerator Return()
    {
        Dark.Dark();
        yield return new WaitForSeconds(1);
        CanvasGroup.blocksRaycasts = true;
        CanvasGroup.interactable = true;
        returnButton.SetActive(false);
        Dark.UnDark();
        UnLoadGame();
        busy = false;
    }
}
