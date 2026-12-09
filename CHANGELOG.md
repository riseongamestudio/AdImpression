# Lịch sử thay đổi

Mọi thay đổi đáng kể của `com.riseon.adimpression` được ghi ở đây. Định dạng theo
[Keep a Changelog](https://keepachangelog.com/vi/1.1.0/), đánh số theo
[Semantic Versioning](https://semver.org/lang/vi/).

## [Unreleased]

## [3.0.3] - 2026-12-09

- Dev đọc heading lịch sử của bản đã phát hành không còn nhãn đề xuất.

## [3.0.2] - 2026-12-07

### 3.0.2

- Người bảo trì giữ `.meta` của tooling ngoài Git theo PackageTemplate; metadata của asset trong package vẫn được theo dõi.

## [3.0.1] - 2026-12-05

### Sửa

- Caller gọi static mở liên kết trong README adapter tới CHANGELOG 2.0.0 để xem
  hướng nâng cấp từ `*Adapter` sang `*Utils` và bỏ `ToAppsFlyerMediation()`.

## [3.0.0] - 2026-12-03

### Sửa

- Caller AdMob nhận đúng ID ad unit trong `UnitId` ở cả sáu loại ad, kể cả
  khi nhiều unit dùng chung nguồn quảng cáo. Năm loại có getter đọc
  `ad.GetAdUnitID()`; NativeOverlayAd nhận ID caller truyền vào adapter.
  Consumer dùng `UnitId` cho `AD_UNIT`/`ad_unit_name`; tên nguồn, format,
  mediation, currency và phép đổi doanh thu từ micros sang đơn vị tiền giữ nguyên.

### Nâng cấp API (major)

- Caller NativeOverlayAd đổi `adValue.ToImpression(ad)` thành
  `adValue.ToImpression(ad, unitId)`, với `unitId` là đúng ID đã dùng khi
  `NativeOverlayAd.Load()`. Caller giữ ID theo từng ad và dùng lại trong
  callback `OnAdPaid`. Caller gọi static thêm tham số thứ ba tương ứng:
  `AdMobUtils.ToImpression(adValue, ad, unitId)`. Chữ ký hai tham số cho
  NativeOverlayAd được bỏ; pack không cung cấp shim.
- Caller của năm loại AdMob còn lại giữ nguyên lời gọi. Consumer cần ID nguồn
  quảng cáo đọc `AdSourceId` từ SDK GMA; `UnitId` chứa ID ad unit.

## [2.0.0] - 2026-12-03

- Developer cài pack theo README với yêu cầu Odin, minimum SDK và ba cách cài registry/Git/local; ví dụ registry được cập nhật cùng version phát hành.

### Sửa

- Người bảo trì dùng cùng revision tooling cho launcher, lint và release; validator kiểm meta/GUID ở gốc plugin `.androidlib`.

### Đồng bộ chung

- Người bảo trì dùng launcher, checklist và workflow lint/release cùng revision UPM có kiểm SHA/digest. Dev chạy `python tools/riseon.py check` theo CONTRIBUTING; repo nguồn giữ tooling ngoài archive package.

- Người dùng tra repository nguồn từ metadata package và cài đúng version của manifest trong ví dụ README. Người bảo trì kiểm bytes C# trong worktree, Git blob và archive trước khi phát hành; version giữ nguyên tới bước phát hành.

### Thay đổi

- Người dùng pack cần Unity 6000.3 trở lên và Odin Inspector. Mọi assembly runtime
  có gate Odin; Editor báo rõ yêu cầu nếu thiếu Odin, kể cả khi chỉ dùng core.
- Adapter AdMob chỉ tự bật với `com.google.ads.mobile` từ 9.1.0, AppsFlyer với
  `appsflyer-unity-plugin` từ 6.15.1. SDK dưới mức này không bật adapter;
  core không phụ thuộc SDK. Người import SDK bằng unitypackage hoặc bật symbol
  thủ công phải tự bảo đảm cùng minimum trước khi dùng adapter.
- Người gửi doanh thu AppsFlyer nhận `ArgumentOutOfRangeException` nếu mediation
  không hợp lệ, trước khi gửi SDK. `Mediation.Custom` vẫn ánh xạ Custom khi được
  chọn chủ ý; pack không thay dữ liệu sai bằng Custom.
- Người bảo trì dùng registry RiseOn cho package `com.riseon`; workflow phát hành
  theo tag dùng bộ lọc `**` và kế thừa secrets cho workflow chung để index release.
- Người bảo trì giữ bytes C# có BOM, CRLF và không newline cuối trong Git/artifact.

### Nâng cấp API (major)

- Caller đổi `Mediation.ApplovinMax` thành `Mediation.AppLovinMax`. Giá trị số
  vẫn là 2; tên enum `AppsFlyerSDK.MediationNetwork.ApplovinMax` của SDK giữ nguyên.
  Consumer có dữ liệu enum dạng chuỗi tự đổi tên cũ trong dữ liệu của mình.
- Caller gọi static đổi `AdMaxAdapter` → `AdMaxUtils`, `AdMobAdapter` → `AdMobUtils`,
  `NativeAdMobAdapter` → `NativeAdMobUtils`, `AppsFlyerAdapter` → `AppsFlyerUtils`
  trong namespace cũ. Cú pháp extension `ToImpression()`/`ToAdRevenueData()` giữ nguyên.
  Assembly/namespace và GUID file giữ nguyên; consumer tự cập nhật reflection hoặc
  type string có tên class cũ.
- Caller bỏ `mediation.ToAppsFlyerMediation()`/`AppsFlyerAdapter.ToAppsFlyerMediation()`.
  Mapping chỉ còn là static local function trong `ToAdRevenueData()`;
  caller dùng `impression.ToAdRevenueData()` để lấy dữ liệu gửi SDK.
- Struct `AdImpression`, constructor và sáu field dữ liệu vẫn public để consumer
  đọc kết quả và tích hợp SDK khác. Pack không cung cấp alias hoặc shim API cũ.

## [1.0.3] - 2026-09-28

### Thay đổi

- Symbol bật các adapter mang tiền tố tên pack để không trùng với symbol project tự đặt:
  `HAS_ADMAX` thành `ADIMPRESSION_SUPPORT_ADMAX`, `HAS_ADMOB` thành
  `ADIMPRESSION_SUPPORT_ADMOB`, `HAS_APPSFLYER` thành `ADIMPRESSION_SUPPORT_APPSFLYER`,
  `HAS_NATIVEADMOB` thành `ADIMPRESSION_SUPPORT_NATIVEADMOB`. Các symbol này tự sinh khi
  project có package tương ứng, nên project đang dùng không phải sửa gì.

## [1.0.2] - 2026-09-23

### Thay đổi

- Tổ chức lại thư mục theo bố cục chuẩn của package Unity: `Core/` thành
  `Runtime/`, `Adapter/<Tên>` thành `Runtime/Adapters/<Tên>`. Tên assembly,
  namespace và GUID không đổi, nên project đang dùng không phải sửa gì.
- `LICENSE` đổi tên thành `LICENSE.md` theo bố cục chuẩn của package Unity (nút
  Licenses của Package Manager tìm file này).
- README gốc rút gọn; chi tiết dữ liệu và adapter chuyển sang `Runtime/README.md`
  và `Runtime/Adapters/README.md`.

### Thêm

- `CHANGELOG.md`.
- `documentationUrl` trong `package.json`, trỏ tới README của đúng version trên GitHub.

## [1.0.1] - 2026-09-21

### Thay đổi

- `package.json`: thêm `author` "RiseOn", `displayName` đổi thành "Ad Impression".

## [1.0.0] - 2026-09-21

Bản phát hành đầu tiên dưới dạng package UPM.

### Thêm

- Struct `AdImpression` và enum `Mediation`.
- Adapter đầu vào cho AppLovin MAX, AdMob, NativeAdMob và adapter đầu ra cho
  AppsFlyer, tự bật theo SDK có trong project.
- Giấy phép MIT.