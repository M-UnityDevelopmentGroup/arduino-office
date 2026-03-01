using System.Collections;
using MiniGames;
using Unity.Burst;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

[BurstCompile]
public class MiniGameItem : MonoBehaviour, IItem
{
    [SerializeField]
    private GameObject Camera;

    [SerializeField]
    private ProximityPromptDirector ProximityPrompt;

    [SerializeField]
    private bool DisableCameraAfterComplete = true;

    [SerializeField]
    private MiniGamesTypes CHID;

    [SerializeField]
    private DarkDirector Dark;

    [SerializeField]
    private UnityEvent OnGameComplete;

    [SerializeField]
    private float DelayBeforeEvent = 0;

    [SerializeField]
    private DialGiver Dial;

    private MiniGameHandler Handler;
    private bool IsInteracted;

    public void InteractWithItem()
    {
        if (!IsInteracted)
        {
            IsInteracted = true;
            FindFirstObjectByType<ItemInteract>().enabled = false;
            Camera.SetActive(true);
            StartCoroutine(Dialog());
        }
    }

    public void EncounterWithItem()
    {
        if (ProximityPrompt != null)
            ProximityPrompt.Enable();
    }

    public void BreakUpWithItem()
    {
        if (ProximityPrompt != null)
            ProximityPrompt.Disable();
    }

    public IEnumerator Dialog()
    {
        if (Dial != null)
            yield return StartCoroutine(Dial.StartDialAndWaitUntilEnd());
        yield return StartCoroutine(LoadGame());
        PlayerPrefs.SetInt("MiniGames", PlayerPrefs.GetInt("MiniGames", 0) + 1);
    }

    public IEnumerator LoadGame()
    {
        Dark.Dark();
        yield return new WaitForSeconds(1);
        Dark.UnDark();
        PlayerPrefs.SetString("CHID", CHID.ToString());
        SceneManager.LoadScene("SchemeScene", LoadSceneMode.Additive);
        yield return new WaitForSeconds(1);
        Handler = FindFirstObjectByType<MiniGameHandler>();
        yield return new WaitUntil(() => Handler.IsEnded);
        Dark.Dark();
        if (DelayBeforeEvent.Equals(0))
            OnGameComplete.Invoke();
        yield return new WaitForSeconds(1);
        Handler.UnLoadGame();
        SceneManager.UnloadSceneAsync("SchemeScene");
        Dark.UnDark();
        if (!DelayBeforeEvent.Equals(0))
            OnGameComplete.Invoke();
        Camera.SetActive(!DisableCameraAfterComplete);
        yield return new WaitUntil(() => SceneManager.loadedSceneCount.Equals(1));
        yield return new WaitForSeconds(1);
        FindFirstObjectByType<ItemInteract>(FindObjectsInactive.Include).enabled = true;
    }
}
