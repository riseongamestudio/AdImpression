using GoogleMobileAds.Api;

namespace RiseOn.AdImpression.AdMob {
    public static class AdMobUtils {
        private const Mediation DefaultMediation = Mediation.GoogleAdMob;
        private const double ValueMultiplier = 1e-6;

        private readonly struct AdInfo {
            public readonly string Source;
            public readonly string UnitId;
            public readonly string Format;

            public AdInfo(
                string format
              , ResponseInfo responseInfo) {
                var adapterInfo = responseInfo.GetLoadedAdapterResponseInfo();

                Source = adapterInfo.AdSourceName;
                UnitId = adapterInfo.AdSourceId;
                Format = format;
            }
        }

        private static AdImpression ToImpression(this AdValue adValue, AdInfo adInfo) => new(
            source: adInfo.Source
          , unitId: adInfo.UnitId
          , format: adInfo.Format
          , mediation: DefaultMediation
          , value: adValue.Value * ValueMultiplier
          , currency: adValue.CurrencyCode);

        public static AdImpression ToImpression(this AdValue adValue, AppOpenAd ad) => adValue.ToImpression(new AdInfo(
            "APP_OPEN"
          , ad.GetResponseInfo()));

        public static AdImpression ToImpression(this AdValue adValue, BannerView ad) => adValue.ToImpression(new AdInfo(
            "BANNER"
          , ad.GetResponseInfo()));

        public static AdImpression ToImpression(this AdValue adValue, InterstitialAd ad) => adValue.ToImpression(new AdInfo(
            "INTERSTITIAL"
          , ad.GetResponseInfo()));

        public static AdImpression ToImpression(this AdValue adValue, RewardedAd ad) => adValue.ToImpression(new AdInfo(
            "REWARDED"
          , ad.GetResponseInfo()));

        public static AdImpression ToImpression(this AdValue adValue, RewardedInterstitialAd ad) => adValue.ToImpression(new AdInfo(
            "REWARDED_INTERSTITIAL"
          , ad.GetResponseInfo()));

        public static AdImpression ToImpression(this AdValue adValue, NativeOverlayAd ad) => adValue.ToImpression(new AdInfo(
            "NATIVE_OVERLAY"
          , ad.GetResponseInfo()));
    }
}