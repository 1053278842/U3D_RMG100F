# 实现原理

## 场景

只有一个 `SampleScene`：相机、玩家、生成器、UI、背景。

## 脚本

| 脚本 | 作用 |
| --- | --- |
| `Player.cs` | 左右移动、跳跃、受伤、重生 |
| `Spawner.cs` | 在玩家上方定时生成平台和机关 |
| `Platforms.cs` | 平台行为（可消失 / 移动） |
| `FanPlatform.cs` | 风扇：给玩家持续向上的力 |
| `Spiked_Line.cs` | 尖刺：触发器伤害 |
| `GameManager.cs` | 层数统计、UI 更新 |
| `AnimationBG.cs` | 背景缓慢滚动 |

## 生成器

`Spawner` 在玩家上方一定高度持续铺平台：

- 每次随机选一个平台预制体；
- 按固定间距往上叠；
- 记录已生成的高度，超出范围后回收旧平台。

## 玩家

- `Rigidbody2D` + `BoxCollider2D`，重力由物理引擎处理；
- `A/D` 改水平速度，`空格` 给一次向上的冲量；
- 撞到尖刺或掉出屏幕底部触发重生。

## 机关

| 机关 | 实现 |
| --- | --- |
| 风扇 | `OnTriggerStay2D` 给玩家加向上的力 |
| 尖刺 | `OnTriggerEnter2D` 扣血/重生 |
| 消失平台 | 踩上后延迟 `SetActive(false)` |
| 移动平台 | `Update` 里来回移动 |

## 层数

`GameManager` 按玩家的 `y` 坐标换算层数，实时显示在 UI 上。

## 版本

`ProjectSettings/ProjectVersion.txt`：`2019.1.0f2`。