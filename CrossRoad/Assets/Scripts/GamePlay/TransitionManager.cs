using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionManager : MonoBehaviour
{
    public static TransitionManager instance;
    private CanvasGroup canvasGroup;
    [SerializeField] float scaler;
    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (instance == null)
            instance = this;
        else
            Destroy(this.gameObject);
        DontDestroyOnLoad(this);
    }
    private void Start()
    {
        StartCoroutine(Fade(0)); // Start with fully transparent
    }
    public void Transition(string sceneName)
    {
        Time.timeScale = 1f;
        if(!AudioManager.instance.BGMSource.isPlaying)
            AudioManager.instance.BGMSource.Play();
        StartCoroutine(TransitionToScene(sceneName));
    }
    private IEnumerator TransitionToScene(string sceneName)
    {
        yield return Fade(1);
        yield return SceneManager.LoadSceneAsync(sceneName);
        yield return Fade(0);
    }
    /// <summary>
    /// Fade
    /// </summary>
    /// <param name="amount">1 black, 0 transparent</param>
    /// <returns></returns>
    private IEnumerator Fade(int amount)
    {
        canvasGroup.blocksRaycasts = true;
        while (canvasGroup.alpha != amount)
        {
            switch (amount)
            {
                case 1:
                    canvasGroup.alpha += Time.deltaTime * scaler;
                    break;
                case 0:
                    canvasGroup.alpha -= Time.deltaTime * scaler;
                    break;
            }
            yield return null;
        }
        canvasGroup.blocksRaycasts = false;
    }
}
