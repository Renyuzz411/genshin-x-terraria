# TeyvatEcho / 提瓦特回响

一个《泰拉瑞亚》×《原神》的联动 Mod，为 tModLoader 引入原神角色形态、专属武器、命之座与七天神像系统。

> **非官方同人作品。** 角色、世界观及相关设定版权归米哈游（miHoYo）所有。本项目不商用、不收费、不使用官方美术与音频资源。

---

## 特性

| 系统 | 说明 |
|---|---|
| **角色形态** | 装备时装后激活形态，获得该角色的专属技能组与外观 |
| **四角色** | 旅行者（魔法/近战）、胡桃（近战）、甘雨（远程）、芙宁娜（召唤） |
| **命之座** | 击败对应进度 Boss 获取命星，在派蒙处消耗提升，每级有机制变化 |
| **专属武器** | 每个角色一把专武，可在不同进度精炼至 R5 |
| **七天神像** | 七座可部署的传送节点，同时提供非战斗状态下的大幅生命回复 |
| **元素共鸣** | 旅行者与神像共鸣获得元素之力，七种元素对应七种地貌 |
| **派蒙** | 钓鱼解锁的内容入口 NPC，可购买时装、提升命座 |

不引入元素反应系统。所有伤害走原版 `DamageClass`，与原版装备配装逻辑完全兼容。

---

## 当前状态

**开发中 · 设计阶段已完成**

- [x] 整体设计与数值框架
- [x] 开发任务书（M0-M5）
- [ ] M0 项目骨架
- [ ] M1 状态中心与 UI
- [ ] M2 技能框架
- [ ] M3 形态系统
- [ ] M4 派蒙与商店
- [ ] M5 七天神像
- [ ] M6+ 角色实现

---

## 环境要求

| 项 | 版本 |
|---|---|
| 游戏 | Terraria 1.4.4 |
| Mod 加载器 | tModLoader **stable**（1.4.4 分支） |
| 目标框架 | .NET 6 / C# 10 |

> tModLoader 的 Terraria 1.4.5 分支仍在移植中，当前不可用。本项目基于 1.4.4 开发。

---

## 构建

1. 安装 tModLoader（Steam 免费下载，需拥有 Terraria）
2. 将本仓库克隆或放入 `%USERPROFILE%\Documents\My Games\Terraria\tModLoader\ModSources\`
3. 启动 tModLoader → 选择 **Workshop** → **Develop Mods** → 找到 `TeyvatEcho` → **Build & Reload**

首次构建会生成 `.csproj`，该文件由 tModLoader 自动维护。

---

## 目录结构

```
TeyvatEcho/
├── docs/                      设计文档与开发任务书
├── Localization/              本地化文本（hjson）
├── Core/                      框架层
│   ├── EchoPlayer.cs          玩家状态中心
│   ├── EchoWorld.cs           世界数据
│   ├── EchoSystem.cs          按键注册与 UI 绘制
│   └── API/                   公共基类与接口
├── Data/                      数据定义与注册表
├── Content/                   游戏内容
│   ├── Items/
│   ├── NPCs/
│   ├── Projectiles/
│   ├── Tiles/
│   ├── Buffs/
│   └── Skills/
├── Assets/Textures/           贴图资源
├── build.txt
└── description.txt
```

---

## 文档

| 文档 | 内容 |
|---|---|
| [初版设定总表](docs/初版设定总表_v1.0.md) | 完整设计基线：角色、数值、系统、美术规格 |
| [开发任务书 M0-M5](docs/开发任务书_M0-M5.md) | 逐文件实现规格、API 契约、易错点清单 |

---

## 参与贡献

1. Fork 本仓库
2. 新建分支：`git checkout -b feature/your-feature`
3. 提交改动：`git commit -m "feat: 简述改动"`
4. 推送：`git push origin feature/your-feature`
5. 提交 Pull Request

### 提交信息规范

采用 [Conventional Commits](https://www.conventionalcommits.org/)：

| 前缀 | 用途 |
|---|---|
| `feat:` | 新功能 |
| `fix:` | 修复 |
| `docs:` | 文档 |
| `refactor:` | 重构 |
| `balance:` | 数值调整 |
| `art:` | 美术资源 |

示例：
```
feat(furina): 实现芒性沙龙成员的自动索敌
balance(hutao): E 技能近战加成 55% -> 50%
docs: 补充七神像配方说明
```

### 代码约定

- 单个文件不超过 200 行
- 视觉/音效/粒子代码必须加 `if (Main.dedServ) return;` 守卫
- 所有面向玩家的文本走 `Localization/*.hjson`，不硬编码
- 不在 `Update` / `AI` 中分配对象或使用 LINQ

---

## 致谢

- [tModLoader](https://github.com/tModLoader/tModLoader) 团队与社区
- 所有参与设计的贡献者

---

## 许可

源代码以 [MIT License](LICENSE) 发布。

`《原神》`相关角色名称、世界观设定版权归米哈游所有，本项目仅在非商业同人创作范围内使用。
