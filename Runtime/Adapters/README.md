# Adapter

[← RiseOn.AdImpression](../../README.md)

Adapter chuyển dữ liệu doanh thu của SDK quảng cáo thành
[`AdImpression`](../README.md) (đầu vào), hoặc chuyển `AdImpression` sang dạng
dịch vụ đo lường cần (đầu ra).

## Tự bật theo SDK

Mỗi adapter là một assembly riêng. Asmdef của nó dùng `versionDefines` để sinh
symbol khi project có package tương ứng, và `defineConstraints` để chỉ biên dịch
khi có symbol đó và `ODIN_INSPECTOR`. Project thiếu SDK hoặc SDK dưới mức tối
thiểu thì adapter không được biên dịch; core vẫn dùng được. Caller cần adapter
phải cài đúng package và version tối thiểu trước khi gọi extension hoặc class
`*Utils`; thiếu type/extension thì kiểm SDK và symbol theo bảng dưới.
Pack yêu cầu Unity 6000.3 trở lên và Odin Inspector, kể cả khi chỉ dùng core.

| Adapter | Chiều | Bật khi có package | Symbol | Hàm |
|---|---|---|---|---|
| `RiseOn.AdImpression.AdMax` | MAX → AdImpression | `com.applovin.mediation.ads` | `ADIMPRESSION_SUPPORT_ADMAX` | `adInfo.ToImpression()` với `MaxSdkBase.AdInfo` |
| `RiseOn.AdImpression.AdMob` | AdMob → AdImpression | `com.google.ads.mobile` ≥ 9.1.0 | `ADIMPRESSION_SUPPORT_ADMOB` | `adValue.ToImpression(ad)` với `ad` là `AppOpenAd`, `BannerView`, `InterstitialAd`, `RewardedAd`, `RewardedInterstitialAd`, `NativeOverlayAd` |
| `RiseOn.AdImpression.NativeAdMob` | NativeAdMob → AdImpression | `com.riseon.nativeadmob` | `ADIMPRESSION_SUPPORT_NATIVEADMOB` | `adInfo.ToImpression()` với `RiseOn.NativeAdMob.AdInfo` |
| `RiseOn.AdImpression.AppsFlyer` | AdImpression → AppsFlyer | `appsflyer-unity-plugin` ≥ 6.15.1 | `ADIMPRESSION_SUPPORT_APPSFLYER` | `impression.ToAdRevenueData()` |

Unity chỉ nhận ra SDK cài qua UPM. SDK import bằng `.unitypackage`, hoặc AppsFlyer
bản OpenUPM (`com.appsflyer.unity`, khác tên package), thì thêm tay symbol tương
ứng vào *Player Settings → Scripting Define Symbols* để bật adapter.
Người cài theo cách này phải tự kiểm cùng minimum: GMA ≥ 9.1.0, AppsFlyer
≥ 6.15.1; symbol thủ công bỏ qua kiểm version của UPM. `NativeOverlayAd` cần
bản phân phối GMA từ 9.1.0; `AFAdRevenueData` và `MediationNetwork` cần AppsFlyer 6.15.1.

## Ví dụ: gửi doanh thu MAX lên AppsFlyer

```csharp
using System.Collections.Generic;
using AppsFlyerSDK;
using RiseOn.AdImpression.AdMax;
using RiseOn.AdImpression.AppsFlyer;

MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += (adUnitId, adInfo) => {
    var impression = adInfo.ToImpression();
    AppsFlyer.logAdRevenue(
        impression.ToAdRevenueData()
      , new Dictionary<string, string> {
            { AdRevenueScheme.AD_UNIT, impression.UnitId }
          , { AdRevenueScheme.AD_TYPE, impression.Format }
        });
};
```

## Firebase

Chưa có adapter riêng. Event chuẩn `ad_impression` ánh xạ thẳng từ các trường:
`ad_platform` ← `Mediation` (đổi sang chuỗi), `ad_source` ← `Source`,
`ad_format` ← `Format`, `ad_unit_name` ← `UnitId`, `value` ← `Value`,
`currency` ← `Currency`.

## Lưu ý

- Caller truyền `Mediation` không hợp lệ sẽ nhận `ArgumentOutOfRangeException`
  từ `ToAdRevenueData()`, trước khi gọi SDK. Chỉ `Mediation.Custom` được chọn
  chủ ý mới ánh xạ sang `MediationNetwork.Custom`.
- Caller dùng extension giữ nguyên cú pháp. Caller gọi static dùng
  `AdMaxUtils`, `AdMobUtils`, `NativeAdMobUtils` hoặc `AppsFlyerUtils` trong
  namespace tương ứng; xem hướng nâng cấp trong [CHANGELOG](../../CHANGELOG.md#unreleased).
- Bên trong namespace của một adapter, tên đoạn cuối che mất type cùng tên của
  SDK: trong `RiseOn.AdImpression.AppsFlyer`, chữ `AppsFlyer` là namespace đó,
  nên gọi class của SDK phải viết đủ `AppsFlyerSDK.AppsFlyer`.
