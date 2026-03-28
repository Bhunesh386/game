# Android Build Setup

## 1. Switch Platform
- **File > Build Settings > Switch Platform** to **Android**

## 2. Player Settings
| Setting | Value |
|---|---|
| Company Name | YourName |
| Package Name | `com.yourname.controlchaos` |
| Minimum API Level | **23** (Android 6.0) |
| Target API Level | **33** |
| Scripting Backend | **IL2CPP** |
| Target Architectures | **ARMv7 + ARM64** |

## 3. Quality Settings
- **Project Settings > Quality**
- Set all levels to **Simple** or a custom low-spec profile
- Disable shadows on the lowest tier

## 4. Resolution & Orientation
- **Player Settings > Resolution and Presentation**
- Default Orientation: **Portrait**
- Reference Resolution: **1080 × 1920**

## 5. AdMob Setup
1. Import **Google Mobile Ads Unity Plugin** from [googleads-mobile-unity](https://github.com/googleads/googleads-mobile-unity)
2. Open **Assets > Google Mobile Ads > Settings**
3. Enter your **App ID**
4. Replace stub methods in `AdManager.cs` with real SDK calls
5. Use **test ad unit IDs** during development

## 6. Build
- **File > Build Settings > Build** to generate the APK
- For AAB (Play Store): **File > Build Settings > Build App Bundle**

## 7. Testing Checklist
- [ ] Runs at 60 FPS on mid-range Android device
- [ ] Touch input responsive in portrait mode
- [ ] No crashes on scene reload (restart)
- [ ] Ads load and display correctly (with test IDs)
- [ ] High score persists across sessions
