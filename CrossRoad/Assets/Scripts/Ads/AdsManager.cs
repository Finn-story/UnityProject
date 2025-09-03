using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Advertisements;

public class AdsManager : MonoBehaviour, IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
{
    public static AdsManager Instance;
#if UNITY_IOS
    private string gameId = "5928728"; // Replace with your iOS Game ID
    private string rewardPlacementId = "Rewarded_iOS"; // Replace with your placement ID
    private string interstitialPlacementId = "Interstitial_iOS"; // Replace with your placement ID
#elif UNITY_ANDROID
    private string gameId = "5928729"; // Replace with your Android Game ID
    private string rewardPlacementId = "Rewarded_Android"; // Replace with your placement ID
    private string interstitialPlacementId = "Interstitial_Android"; // Replace with your placement ID
#endif
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(this.gameObject);
        DontDestroyOnLoad(this);
        Advertisement.Initialize(gameId, false, this);
    }
    public void ShowRewardedAd()
    {
        Advertisement.Show(rewardPlacementId, this);
    }
    public void ShowInterstitialAd()
    {
        Advertisement.Show(interstitialPlacementId, this);
    }  
    #region Initialize
    public void OnInitializationComplete()
    {
        Debug.Log("Unity Ads Initialization Complete");
        Advertisement.Load(rewardPlacementId, this);
        Advertisement.Load(interstitialPlacementId, this);
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.LogError($"Unity Ads Initialization Failed: {error} - {message}");
    }
    #endregion

    #region load ads
    public void OnUnityAdsAdLoaded(string placementId)
    {
        Debug.Log($"Unity Ads Ad Loaded: {placementId}");
    }

    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        Debug.LogError($"Unity Ads Failed to Load Ad: {placementId} - {error} - {message}");
    }
    #endregion
    #region show ads
    public void OnUnityAdsShowClick(string placementId)
    {
        
    }

    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        TransitionManager.instance.Transition("GamePlay");
    }

    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        Debug.Assert(false, $"Unity Ads Show Failed: {placementId} - {error} - {message}");
    }

    public void OnUnityAdsShowStart(string placementId)
    {
        AudioManager.instance.BGMSource.Stop();
    }

    #endregion

}
