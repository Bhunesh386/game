// Assets/Scripts/Ads/AdManager.cs
//
// ╔══════════════════════════════════════════════════════════════╗
// ║  AdMob Setup Steps:                                         ║
// ║  1. Import Google Mobile Ads Unity Plugin from:              ║
// ║     https://github.com/googleads/googleads-mobile-unity      ║
// ║  2. Add App ID to Assets > Google Mobile Ads > Settings      ║
// ║  3. Replace stub methods with real BannerView /              ║
// ║     InterstitialAd / RewardedAd calls                        ║
// ║  4. Test with test ad unit IDs before going live              ║
// ╚══════════════════════════════════════════════════════════════╝

using System;
using UnityEngine;

/// <summary>
/// Stub AdMob manager. Replace the TODO bodies with real
/// Google Mobile Ads SDK calls after importing the plugin.
/// </summary>
public class AdManager : MonoBehaviour
{
    public static AdManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeAds();
    }

    /// <summary>Initialize the ad SDK (replace with MobileAds.Initialize).</summary>
    private void InitializeAds()
    {
        Debug.Log("[AdManager] Ad SDK initialized (stub)");
    }

    /// <summary>
    /// Show an interstitial ad. Called by GameManager every N deaths.
    /// </summary>
    public void ShowInterstitial()
    {
        // Replace with real interstitial load + show:
        // InterstitialAd.Load(adUnitId, adRequest, (ad, error) => { ad.Show(); });
        Debug.Log("[AdManager] Interstitial triggered (stub)");
    }

    /// <summary>
    /// Show a rewarded ad. Invokes onComplete when the user finishes watching.
    /// </summary>
    /// <param name="onComplete">Callback fired after reward is granted.</param>
    public void ShowRewarded(Action onComplete)
    {
        // Replace with real rewarded ad load + show + OnUserEarnedReward callback:
        // RewardedAd.Load(adUnitId, adRequest, (ad, error) => {
        //     ad.OnUserEarnedReward += (sender, reward) => onComplete?.Invoke();
        //     ad.Show();
        // });
        Debug.Log("[AdManager] Rewarded ad triggered (stub — granting reward immediately)");
        onComplete?.Invoke();
    }
}
