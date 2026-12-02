using RiseOn.NativeAdMob;

namespace RiseOn.AdImpression.NativeAdMob {
    public static class NativeAdMobUtils {
        private const Mediation DefaultMediation = Mediation.GoogleAdMob;

        public static AdImpression ToImpression(this AdInfo adInfo) {
            return new(
                source: adInfo.Source
              , unitId: adInfo.UnitId
              , format: adInfo.Format
              , mediation: DefaultMediation
              , value: adInfo.Value
              , currency: adInfo.Currency);
        }
    }
}