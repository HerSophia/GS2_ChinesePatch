# CHANGELOG

本文件记录此项目的版本变动。

## [1.0.0] - 2026-04-20

### 新增
- 新建独立的 `GS2_ChinesePatch` 模组项目。
- 为 Touhma 版 Galactic Scale 2 补齐当前版本新增的设置项、提示文字和界面文本汉化。
- 补充当前主题内部名与旧版 GS2 主题别名的中文映射。
- 增加对 `PlanetData.typeString` 的汉化处理。
- 增加对 GS2 星系选择界面帮助文字的汉化处理。
- 增加 `r2modman` 可用的 `package/` 目录、`manifest.json`、`README.md` 和图标文件。

### 调整
- 将汉化实现改为适配当前 DSP 版本的运行时补丁方式。
- 使用 `Localization.Translate(string)` 的后置补丁处理大部分 UI 文字。
- 使用 GS2 控件层补丁处理运行时会被重写的下拉框、选择器和当前值文本。

### 修复
- 修复 `Localization.Translate` 补丁参数名错误导致的补丁加载失败。
- 修复 `UIMessageBox.Show(string, string, string, int)` 补丁参数名错误导致的补丁中断。
- 修复设置面板在切换生成器、切换主题或点击左右箭头后，文本回退为英文的问题。
- 修复 `Moons Are Small`、`Birth Planet Theme`、`OceanicJungle`、`InverseSquare` 等运行时文本未持续保持中文的问题。
