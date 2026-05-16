# Demo3DAI 敌人 AI 行为系统 Spec

## 摘要

基于 `doc/第一款游戏的需求.md`，实现一个可运行的 3D 敌人 AI demo。场景 `Demo3DAI` 使用 50x50 地面、四周墙体、第三人称键鼠控制、蓝色 Capsule 玩家、红色 Capsule 敌人、方块拼接枪支、子弹射击、巡逻/追击/丢失返回/攻击、血量与死亡、失败/胜利弹框。胜利条件采用已确认方案：击杀全部 3 个敌人。

## 玩法与参数

- 玩家控制：
  - WASD 移动，鼠标控制第三人称相机 yaw/pitch，左键发射子弹。
  - 玩家使用 `CharacterController`，移动速度 `6`，重力 `-20`，相机跟随距离 `6`，高度偏移 `2`。
  - 玩家 Capsule 为蓝色，枪由 2-3 个 Cube 组成，枪口 `Muzzle` 位于角色前方。

- 场景搭建：
  - 运行时或编辑器内生成 50x50 地面，中心在 `(0,0,0)`。
  - 四周墙体包围，防止玩家和 NPC 掉落，墙高建议 `3`，厚度 `1`。
  - 使用 `NavMeshSurface` 为地面生成可走区域，敌人使用 `NavMeshAgent`。

- 敌人配置：
  - 默认 3 个敌人，红色 Capsule，出生点分布在场景不同区域。
  - 每个敌人有独立巡逻点，例如围绕出生点 3-4 个点循环。
  - 敌人血量 `50`，玩家血量 `100`。
  - 发现距离 `14`，丢失距离 `20`，攻击距离 `8`，攻击冷却 `1.2s`。
  - 敌人枪口朝自身 forward 发射子弹。

## 实现方案

- 替换当前 `Demo3DAIBootstrap` 的占位 UI，改为创建完整 demo：
  - 创建地面、墙、玩家、敌人、相机、HUD、胜负弹框。
  - 保留 `Common.SceneLoader`，弹框按钮复用 `LoadMainScene()` 和 `LoadDemo3DAI()`。
  - 不改动 `Demo2DAI` 和主菜单逻辑。

- 新增 Demo3DAI 独立脚本，全部放在 `Assets/Demo3DAI/Scripts/`：
  - `Demo3DAIGameBootstrap`：场景生成、材质创建、NavMesh 构建、对象初始化。
  - `PlayerController3D`：第三人称移动、角色朝向、相机跟随。
  - `Shooter` + `Projectile`：玩家/敌人通用发射逻辑和命中扣血。
  - `Health`：血量、受伤、死亡事件、阵营区分。
  - `EnemyAIController`：巡逻、追击、攻击、丢失目标返回巡逻状态机。
  - `Demo3DAIHud`：玩家血条、敌人头顶血条、胜利/失败弹框。

- AI 状态机：
  - `Patrol`：按巡逻点循环移动。
  - `Chase`：玩家进入发现距离后追击。
  - `Attack`：玩家进入攻击距离后停止或缓慢转向，按冷却发射子弹。
  - `ReturnToPatrol`：玩家超出丢失距离后回到最近巡逻点并继续巡逻。
  - 玩家死亡后停止 AI 和玩家输入；所有敌人死亡后触发胜利。

- UI 规则：
  - 玩家血条固定在屏幕左上角。
  - 敌人血条为 World Space Canvas，挂在敌人头顶，始终朝向主相机。
  - 失败弹框标题为“失败”，按钮为“回到大厅”“复活重新开始游戏”。
  - 胜利弹框标题为“胜利”，按钮为“回到大厅”“重新开始游戏”。

## 测试计划

- 编译验证：Unity Console 无 C# 编译错误；`dotnet build` 无新增 error。
- 场景验证：打开 `Demo3DAI` 后有 50x50 地面、四周墙、玩家、3 个敌人、第三人称相机。
- 玩家验证：WASD 可移动，鼠标控制视角，左键可从枪口方向发射子弹。
- AI 验证：敌人默认巡逻；玩家靠近后追击；玩家拉远后返回巡逻；进入攻击范围后敌人发射子弹。
- 血量/死亡验证：玩家受击扣血并显示 HUD；敌人受击扣血并显示头顶血条；玩家死亡弹失败；3 个敌人全灭弹胜利。
- 跳转验证：失败/胜利弹框中的回大厅按钮返回 `MainScene`，重新开始按钮重新加载 `Demo3DAI`。

## Assumptions

- 输入使用 Unity 旧输入 API（`Input.GetAxisRaw`、`Input.GetMouseButton`），因为项目 `activeInputHandler: 2` 支持 Both，能避免依赖生成的 Input Actions 类。
- 第一版不引入动画、模型、美术资源、对象池、音效和复杂掩体，只使用 Unity 原生 Primitive。
- 子弹命中用 Trigger/Collider 检测，按阵营避免自伤和友伤。
- 敌人寻路使用 `com.unity.ai.navigation` 的 `NavMeshSurface` + `UnityEngine.AI.NavMeshAgent`。
- 后续如果要扩展难度、波次、寻路障碍、技能或对象池，应在 Demo3DAI 独立目录内扩展，不污染 Common 或 Demo2DAI。
