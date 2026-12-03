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
                string unitId
              , string format
              , ResponseInfo responseInfo) {
                var adapterInfo = responseInfo.GetLoadedAdapterResponseInfo();

                Source = adapterInfo.AdSourceName;
                UnitId = unitId;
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
            ad.GetAdUnitID()
          , "APP_OPEN"
          , ad.GetResponseInfo()));

        public static AdImpression ToImpression(this AdValue adValue, BannerView ad) => adValue.ToImpression(new AdInfo(
            ad.GetAdUnitID()
          , "BANNER"
          , ad.GetResponseInfo()));

        public static AdImpression ToImpression(this AdValue adValue, InterstitialAd ad) => adValue.ToImpression(new AdInfo(
            ad.GetAdUnitID()
          , "INTERSTITIAL"
          , ad.GetResponseInfo()));

        public static AdImpression ToImpression(this AdValue adValue, RewardedAd ad) => adValue.ToImpression(new AdInfo(
            ad.GetAdUnitID()
          , "REWARDED"
          , ad.GetResponseInfo()));

        public static AdImpression ToImpression(this AdValue adValue, RewardedInterstitialAd ad) => adValue.ToImpression(new AdInfo(
            ad.GetAdUnitID()
          , "REWARDED_INTERSTITIAL"
          , ad.GetResponseInfo()));

        public static AdImpression ToImpression(
            this AdValue adValue
          , NativeOverlayAd ad
          , string unitId) => adValue.ToImpression(new AdInfo(
            unitId
          , "NATIVE_OVERLAY"
          , ad.GetResponseInfo()));
    }
}