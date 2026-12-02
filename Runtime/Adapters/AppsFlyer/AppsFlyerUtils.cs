using System;
using AppsFlyerSDK;

namespace RiseOn.AdImpression.AppsFlyer {
    public static class AppsFlyerUtils {
        public static AFAdRevenueData ToAdRevenueData(this AdImpression impression) {
            return new(
                monetization: impression.Source
              , mediation: ToAppsFlyerMediation(impression.Mediation)
              , currency: impression.Currency
              , revenue: impression.Value);

            static MediationNetwork ToAppsFlyerMediation(Mediation mediation) {
                return mediation switch {
                    Mediation.GoogleAdMob => MediationNetwork.GoogleAdMob
                  , Mediation.IronSource => MediationNetwork.IronSource
                  , Mediation.AppLovinMax => MediationNetwork.ApplovinMax
                  , Mediation.Fyber => MediationNetwork.Fyber
                  , Mediation.Appodeal => MediationNetwork.Appodeal
                  , Mediation.Admost => MediationNetwork.Admost
                  , Mediation.Topon => MediationNetwork.Topon
                  , Mediation.Tradplus => MediationNetwork.Tradplus
                  , Mediation.Yandex => MediationNetwork.Yandex
                  , Mediation.ChartBoost => MediationNetwork.ChartBoost
                  , Mediation.Unity => MediationNetwork.Unity
                  , Mediation.ToponPte => MediationNetwork.ToponPte
                  , Mediation.Custom => MediationNetwork.Custom
                  , Mediation.DirectMonetization => MediationNetwork.DirectMonetization
                  , _ => throw new ArgumentOutOfRangeException(nameof(mediation), mediation, "No AppsFlyer mediation mapping exists for this value.")
                };
            }
        }
    }
}