using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] private DarkDirector dark;
    [SerializeField] private Transform room;
    public void StartGame()
    {
        StartCoroutine(nameof(DarkStart));
    }
    private void Update()
    {
        room.Rotate(Vector3.up*15*Time.deltaTime);
    }
    public void Exit()
    {
        StartCoroutine(nameof(DarkExit));
    }
    public IEnumerator DarkStart()
    {
        dark.Dark();
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("Game");
    }
    public IEnumerator DarkExit()
    {
        dark.Dark();
        yield return new WaitForSeconds(0.5f);
        Application.Quit();
    }
}
