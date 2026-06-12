# 2D First Game

一款使用 Unity 开发的 2D 横版动作小游戏。玩家操控骑士在固定关卡中移动、跳跃与攻击，消灭所有敌人即可获胜；生命值耗尽则失败。

---

## 功能概览

- **主菜单**：开始游戏、设置、退出
- **战斗玩法**：移动、跳跃、近战攻击，对抗史莱姆与哥布林等敌人
- **生命系统**：3 颗心，受伤闪烁反馈，死亡后显示失败面板
- **胜利条件**：消灭关卡内全部怪物
- **暂停菜单**（`ESC`）：继续、设置、重新开始、返回主菜单
- **结算界面**：胜利 / 失败后支持重试或返回开始界面
- **音频系统**：菜单 / 游戏 BGM 切换，跳跃、攻击、受伤等音效，音量设置持久化
- **分辨率适配**：相机自动贴合 Tilemap 边界，UI 随屏幕缩放，血条固定在关卡内部左上角

---

## 环境要求

| 项目 | 版本 |
|------|------|
| Unity Editor | **2022.3.62f3c1**（LTS） |
| 平台 | Windows（已测试 Standalone 构建） |

> 建议使用与 `ProjectSettings/ProjectVersion.txt` 一致的 Unity 版本打开，避免序列化差异。

---

## 快速开始

1. 克隆仓库到本地  
2. 使用 Unity Hub 添加项目，选择 **Unity 2022.3.62f3c1**  
3. 打开入口场景：`Assets/Scenes/startScene.unity`  
4. 点击 **Play** 运行  

### 构建发布

1. `File → Build Settings`  
2. 确认 Scenes In Build 包含：  
   - `Assets/Scenes/startScene.unity`（Index 0）  
   - `Assets/Scenes/game.unity`（Index 1）  
3. 选择目标平台并 **Build**

---

## 操作说明

| 操作 | 按键 |
|------|------|
| 左右移动 | `A` / `D` 或方向键 |
| 跳跃 | `Space` |
| 攻击 | 鼠标左键 |
| 暂停 / 继续 | `ESC` |

---

## 项目结构

```
Assets/
├── Scenes/
│   ├── startScene.unity      # 入口场景（BootPanel 初始化）
│   └── game.unity            # 游戏关卡（附加加载，不卸载）
├── Scripts/
│   ├── humanaction.cs        # 玩家移动、跳跃、动画
│   ├── HumanAttack.cs        # 玩家攻击
│   ├── PlayerHealth.cs       # 玩家生命与死亡
│   ├── MonsterAttack.cs      # 怪物 AI、受击、胜利检测
│   ├── MonsterMoveBase.cs    # 怪物移动基类
│   ├── FireTrigger.cs        # 火焰陷阱伤害
│   ├── StartMenu.cs          # 开始界面逻辑
│   ├── SettingMenu.cs        # 设置界面（音量）
│   └── Manager/              # 框架与管理器（见下文）
├── Resources/
│   ├── UI/                   # UI 预制体（Canvas、各 Panel）
│   ├── Music/                # BGM 与音效
│   ├── Animations/           # 角色动画
│   └── art/                  # 美术资源
├── tile/                     # Tilemap 与 Palette
└── Prefeb/                   # 场景预制体引用
```

---

## 架构说明

### 场景流程

```
startScene（常驻）
    │
    ├─ BootPanel.Start()
    │     ├─ 初始化 UiManager / ResManager / MusicManager 等
    │     ├─ Additive 加载 game 场景
    │     └─ 显示 StartPanel
    │
    └─ 点击 Start → GameSceneController.StartNewRound()
          ├─ 复位玩家、怪物状态（快照机制）
          ├─ 切换游戏相机与 BGM
          └─ 进入正式游玩（IsGameplayActive = true）
```

`game` 场景在启动后**保持附加加载**，重开或返回菜单时通过快照复位，无需反复 `LoadScene`。

### 管理器（单例）

| 类 | 职责 |
|----|------|
| `UiManager` | UI 面板加载、层级（Top/Middle/Bottom/System）、Canvas 适配 |
| `ResManager` | `Resources` 异步 / 同步加载 |
| `MusicManager` | BGM、音效播放与 `PlayerPrefs` 音量持久化 |
| `GameSceneController` | 场景加载、状态复位、菜单/游玩模式切换 |
| `GameplayPauseManager` | 游玩中监听 `ESC` 打开暂停菜单 |
| `MonoMgr` | 非 MonoBehaviour 管理器的 Update 转发 |

### UI 系统

- 面板预制体位于 `Assets/Resources/UI/`，运行时由 `UiManager.ShowPanel<T>()` 加载  
- 所有面板继承 `BasePanel`，通过子物体 **GameObject 名称** 自动绑定 Button 点击事件  
- 主要面板：

| 预制体 | 脚本 | 说明 |
|--------|------|------|
| `StartPanel` | `StartMenu` | 主菜单 |
| `SettingPanel` | `SettingMenu` | 音量设置 |
| `PausePanel` | `PauseMenu` | 暂停菜单 |
| `WinPanel` | `EndingPanel` | 胜利结算 |
| `LostPanel` | `EndingPanel` | 失败结算 |

### 相机与 HUD

| 类 | 职责 |
|----|------|
| `OrthographicCameraFitter` | 按 Tilemap 边界调整正交相机，并用同色背景填满视口空白 |
| `TilemapHudAnchor` | 将 `heartbar` 血条锚定在主 Tilemap 内部左上角 |

---

## 核心脚本索引

| 脚本 | 路径 |
|------|------|
| 启动入口 | `Assets/Scripts/Manager/BootPanel.cs` |
| 场景控制 | `Assets/Scripts/Manager/GameSceneController.cs` |
| UI 管理 | `Assets/Scripts/Manager/UiManager.cs` |
| 暂停菜单 | `Assets/Scripts/Manager/PauseMenu.cs` |
| 玩家控制 | `Assets/Scripts/humanaction.cs` |
| 怪物逻辑 | `Assets/Scripts/MonsterAttack.cs` |

---

## 依赖包

主要 Package（见 `Packages/manifest.json`）：

- `com.unity.feature.2d` — 2D 功能集  
- `com.unity.textmeshpro` — UI 文字  
- `com.unity.ugui` — uGUI  
- `com.unity.tilemap` — Tilemap 关卡  

开发辅助（可选，不影响游玩构建）：

- `com.coplaydev.unity-mcp` — Unity MCP 编辑器集成  

---

## 音频资源路径约定

| 类型 | Resources 路径 | 示例 |
|------|----------------|------|
| BGM | `Music/Bk/{name}` | `strange`（菜单）、`bgm`（游戏） |
| 音效 | `Music/Sound/{name}` | `jump`、`PlayerAttack`、`beinghurt` |

---

## 常见问题

**Q：UI 显示过小或位置不对？**  
A：确认 `Resources/UI/Canvas.prefab` 使用 **Scale With Screen Size**，参考分辨率 960×540；运行时 `UiManager.EnsureCanvasLayout()` 会修正布局。

**Q：游玩时看到关卡外的空白区域？**  
A：`OrthographicCameraFitter` 会在 Tilemap 后方填充与关卡风格一致的背景色，保证宽屏下也不出现突兀的蓝色边距。

**Q：胜利 / 失败后如何重开？**  
A：结算面板的 **TRY AGAIN** 调用 `GameSceneController.StartNewRound()`；**BACK** 返回主菜单并复位关卡。

---

## 贡献与许可

欢迎提交 Issue 或 Pull Request。  
如需开源发布，请自行添加 `LICENSE` 文件并补充第三方素材（角色、音效等）的版权说明。

---

## 致谢

- 角色与部分素材来自项目内 `Resources/Layer Lab`、`912sucai` 等资源包  
- UI 框架参考常见 Unity 面板管理模式（`BasePanel` + `UiManager`）
