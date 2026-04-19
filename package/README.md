# GS2_ChinesePatch

这是一个单独的 Galactic Scale 2 汉化模组。

作者标识使用 `HerSophia`。

基础参考来自：
- starfi5h 的 `SF_ChinesePatch`
- Touhma 版 Galactic Scale 2 当前源码

## 这次补上的内容

相较于 starfi5h 那份旧补丁，这个版本补上了 Touhma 版后来新增和改名的条目，主要包括：

- GS2 生成器新增的滑块、复选框、说明文字。
- `Universe Observe Level` 相关设置。
- `Limit Gas Giant Sizes` 等后续加入的气态巨星设置。
- 多个双星覆盖项和恒星频率项。
- GS2 主界面中几处没有走 `.Translate()` 的提示文字。
- `ApplyObserveLevel` 中直接写死的英文实时提示。
- Touhma 版当前主题内部名，以及旧版 GS2 主题别名的兼容翻译。

## 主要做法

1. 后置补丁 `Localization.Translate(string)`，把 GS2 当前版本的英文键替换成中文。
2. 后置补丁 `PlanetData.typeString`，把 GS2 行星类型名替换为中文。
3. 前置补丁 `GS2MainSettings.ApplyObserveLevel`，把实时提示改成中文。
4. 前置补丁 `UIMessageBox.Show(string, string, string, int)`，把 GS2 里未走 `.Translate()` 的消息框标题、正文、按钮文本补成中文。
5. 后置补丁 `GalacticScale.SystemDisplay.InitHelpText`，替换星系选择界面的帮助文字。

## r2modman 目录

已经整理出一份可直接用于 r2modman 的目录：

`GS2_ChinesePatch/package/`

目录内包含：

- `manifest.json`
- `README.md`
- `BepInEx/plugins/HerSophia-GS2_ChinesePatch/GS2_ChinesePatch.dll`

如果后面还要补图标，可以继续在 `package/` 根目录加 `icon.png`。

## 构建

```powershell
cd K:\DSP-mod\GS2_ChinesePatch
dotnet build -c Release
```

产物在：

`GS2_ChinesePatch/bin/Release/GS2_ChinesePatch.dll`

## 说明

这个项目当前直接引用了本机 r2modman `mod1` 配置中的 `GalacticScale.dll`：

`C:/Users/wuyuw/AppData/Roaming/r2modmanPlus-local/DysonSphereProgram/profiles/mod1/BepInEx/plugins/Galactic_Scale-GalacticScale/GalacticScale.dll`

如果以后换机器，或者换了 profile，需要改一下 `GS2_ChinesePatch.csproj` 里的 `HintPath`。
