# U3D_RMG100F

**一路向上跳：躲尖刺、踩风扇、爬满 100 层。**

2020 年 2 月做的竖版像素平台游戏。玩法很简单：从底部出发，一层层往上爬，平台会消失、会出现尖刺和风扇，目标是冲到第 100 层。

![游戏画面](docs/images/gameplay.gif)

## 开发时间与经验

| 项 | 内容 |
| --- | --- |
| 开发时间 | 2020 年 2 月（大二寒假） |
| 起点 | 用 Pixel Adventure 像素素材包练手 |
| 技术栈 | Unity 2019.1.0f2、C#、2D 物理、UGUI |
| 规模 | 1 个场景、7 个脚本、素材不到 1 MB |

**当时学到的东西**

- 竖版关卡怎么用「平台生成器」无限往上铺；
- 平台消失、风扇、尖刺、移动平台这些机关的实现方式；
- 用触发器做伤害判定和重生点；
- 层数计数和 UI 更新；
- 像素素材的导入设置（Point 过滤、压缩格式）。

**现在回看**

- 玩法框架完整，但难度曲线和美术统一性比较粗糙；
- 代码量不大，适合当 2D 平台跳跃的入门参考；
- 这个项目之后开始接触程序化地图（RoguelikeMap）。

## 这是什么

一个 2D 竖版跳跃游戏：玩家从最底层出发，踩着平台往上跳，躲避尖刺、利用风扇，尽可能爬到更高的层数。掉下去会从最近的平台重生，层数清零重来。

## 能干什么

- **直接玩**：Release 里是免安装包，解压运行 `RMG100F.exe`。
- **看竖版关卡怎么搭**：`Spawner.cs` 负责往上生成平台，`Platforms.cs` 管平台行为。
- **改机关**：`FanPlatform.cs`（风扇）、`Spiked_Line.cs`（尖刺）都是独立脚本，改参数就能调难度。
- **改角色**：`Player.cs` 管移动、跳跃、受伤和重生。
- **看像素素材组织**：`Pixel+Adventure+1` 目录是完整的 2D 像素素材包。

## Quick Start

**直接玩**

1. 从 [Release](https://github.com/1053278842/U3D_RMG100F/releases) 下载 `RMG100F-1.0.0.exe`
2. 解压后运行 `RMG100F.exe`

**用 Unity 打开**

1. 安装 Unity **2019.1.0f2**（2019.3 / 2020.3 也能打开）
2. Unity Hub → Add → 选本仓库目录
3. 打开 `Assets/Scenes/SampleScene.unity`，点 Play

**命令行构建**

```powershell
.\build.ps1 -Unity "C:\Program Files\Unity\Hub\Editor\2019.1.0f2\Editor\Unity.exe"
```

产物在 `Build\RMG100F.exe`。

## 怎么玩

| 操作 | 说明 |
| --- | --- |
| `A` / `D` 或 `←` / `→` | 左右移动 |
| `空格` | 跳跃 |
| 踩风扇 | 被吹起来，跳得更高 |
| 碰到尖刺 / 掉出屏幕 | 受伤或重来 |

- 平台会一层层往上出现，越往上机关越密。
- 目标是尽可能爬高，没有严格的通关条件（原工程是无限模式）。

## 工程结构

```
Assets/
├── Scenes/SampleScene.unity   # 唯一场景
├── Scripts/
│   ├── Player.cs              # 移动、跳跃、受伤、重生
│   ├── Spawner.cs             # 平台/机关生成
│   ├── Platforms.cs           # 平台行为
│   ├── FanPlatform.cs         # 风扇
│   ├── Spiked_Line.cs         # 尖刺
│   ├── GameManager.cs         # 层数/UI
│   └── AnimationBG.cs         # 背景滚动
├── Pixel+Adventure+1/         # 像素素材包
├── Prefabs/                   # 平台、机关预制体
└── Animation/                 # 角色动画
```

## 怎么实现的

```mermaid
flowchart LR
    A["Spawner<br/>定时生成平台"] --> B["Platforms<br/>消失/移动"]
    B --> C["Player<br/>A/D 移动 + 空格跳"]
    C --> D{"碰到机关?"}
    D -- 尖刺 --> E["受伤/重生"]
    D -- 风扇 --> F["向上加速"]
    C --> G["GameManager<br/>层数 + UI"]
```

- 平台生成器在玩家上方不断铺预制体，旧的平台出屏后回收。
- 玩家用 `Rigidbody2D` + 重力，空格给一个向上的速度。
- 风扇用触发器加持续向上的力，尖刺用触发器扣血/重生。
- 层数按玩家到达的高度换算，显示在 UI 上。

## 文档

- [怎么运行](docs/getting-started.md)：Unity 版本、打开、构建
- [实现原理](docs/architecture.md)：生成器、机关、角色
- [整理记录](docs/changes.md)：相对原工程的改动

## 说明

- 像素素材来自 Pixel Adventure 素材包，版权归原作者，仓库仅作学习记录。
- 工程是 2020 年的写法，没有做现代化重构。
- 构建产物未签名，Windows 可能提示未知发布者。