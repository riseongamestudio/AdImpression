namespace RiseOn.AdImpression.AdMax {
    public static class AdMaxUtils {
        private const Mediation DefaultMediation = Mediation.AppLovinMax;
        private const string Currency = "USD";

        public static AdImpression ToImpression(this MaxSdkBase.AdInfo adInfo) {
            return new(
                source: adInfo.NetworkName
              , unitId: adInfo.AdUnitIdentifier
              , format: adInfo.AdFormat
              , mediation: DefaultMediation
              , value: adInfo.Revenue
              , currency: Currency);
        }
    }
}