# 主场景与场景跳转实现计划

## 摘要

基于 [需求文档](/D:/Git/TestDemo/TestDemo/doc/主场景和跳转场景的需求.md)，项目需要建立 3 个 Unity 场景：`MainScene`、`Demo3DAI`、`Demo2DAI`。`MainScene` 作为游戏入口，提供两个垂直排列按钮，分别跳转到两款互不相关的 demo 游戏；两个游戏需要独立目录隔离脚本与资源；返回主场景的能力要封装到公共模块，后续可复用于死亡、结算、暂停等流程。

## 关键实现

- 建立目录隔离：
  - `Assets/Common/`：公共脚本、公共 UI、场景跳转封装、通用资源。
  - `Assets/MainMenu/`：主场景相关 UI 逻辑和资源。
  - `Assets/Demo3DAI/`：第一款 3D AI 游戏的场景、脚本、资源。
  - `Assets/Demo2DAI/`：第二款 2D AI 游戏的场景、脚本、资源。
  - 资源加载按需求使用 `Resources`，各游戏资源放在各自目录下的 `Resources` 子目录，避免交叉引用。

- 创建并配置场景：
  - 新建 `MainScene.unity`、`Demo3DAI.unity`、`Demo2DAI.unity`。
  - 将 3 个场景加入 `ProjectSettings/EditorBuildSettings.asset`，移除或保留 `SampleScene` 需明确，默认建议移除默认启动用途，改为 `MainScene` 第一启动场景。
  - 每个场景至少包含 Camera 和 Light，避免空场景运行异常或黑屏。

- 公共跳转封装：
  - 在 `Assets/Common/Scripts/` 下提供统一场景跳转服务，例如 `SceneLoader`。
  - 暴露固定方法：
    - `LoadMainScene()`
    - `LoadDemo3DAI()`
    - `LoadDemo2DAI()`
    - `LoadScene(string sceneName)`
  - 场景名集中定义，避免 UI 和游戏逻辑里散落字符串。
  - 第一版使用同步 `SceneManager.LoadScene`；预留异步加载扩展，但不在当前 demo 里过度实现。

- 主场景 UI：
  - `MainScene` 使用 Canvas + Vertical Layout Group。
  - 两个按钮垂直排列：
    - “进入 Demo3DAI”
    - “进入 Demo2DAI”
  - 按钮事件只调用公共跳转封装，不直接写 `SceneManager.LoadScene`。

- 游戏返回主场景：
  - 在 `Demo3DAI` 和 `Demo2DAI` 场景中各放一个简单返回入口，建议先用右上角“返回主菜单”按钮。
  - 返回逻辑同样调用 `SceneLoader.LoadMainScene()`。
  - 后续死亡、胜利、失败、暂停菜单都复用该公共方法。

## 需要补充或扩展的点

- 场景生命周期：
  - 是否需要进入游戏前清理上一局状态。
  - 是否需要公共 `GameSession` 或每个游戏独立的状态管理。
  - 是否允许从游戏返回主菜单后再次进入同一游戏并完整重置。

- 加载体验：
  - 当前可直接切场景。
  - 后续可扩展 Loading 界面、进度条、淡入淡出、异步加载。

- 返回主菜单触发方式：
  - 当前建议 UI 按钮。
  - 后续可扩展为死亡后自动返回、结算页返回、暂停菜单返回、快捷键返回。

- 资源规范：
  - 需要明确 `Resources` 路径命名，例如：
    - `Assets/Demo3DAI/Resources/...`
    - `Assets/Demo2DAI/Resources/...`
    - `Assets/Common/Resources/...`
  - 两款游戏禁止直接引用对方目录下的资源或脚本。

- UI 风格：
  - 当前需求只要求两个按钮垂直排列。
  - 可补充标题、按钮文案、背景、适配分辨率、中文字体规范。

- 测试与验证：
  - Unity 中运行 `MainScene`，点击两个按钮分别进入对应游戏场景。
  - 在两个游戏场景点击返回按钮，能回到 `MainScene`。
  - Build Settings 中 3 个场景均启用，且 `MainScene` 是第一个场景。
  - 检查代码中没有游戏 A 引用游戏 B 的脚本或资源。
  - 检查 Console 无编译错误、空引用错误、场景名不存在错误。

## 假设

- 当前项目是 Unity 6000.0.37f1，使用 UGUI 和 URP。
- 当前只做 demo 聚合入口和场景跳转，不实现两款游戏的具体玩法。
- 资源加载优先使用 `Resources`，不使用 AssetBundle 或 Addressables。
- `MainScene` 作为默认启动场景。
- 两款游戏互不依赖，公共能力只能放在 `Common`。
