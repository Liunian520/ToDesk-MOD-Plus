<div align="center">

# ToDesk MOD+

**Windows 远控双核增强工具：智能隐私防窥屏 + 远控鼠标滚轮防回跳**  
本机物理屏幕黑屏 / 伪装图片 / 假锁屏 / 息屏，远控端完全透视操作；独立线程过滤远控滚轮回跳毛刺，零干扰本机鼠标

![Windows 10 2004+ / 11](https://img.shields.io/badge/Windows-10%202004%2B%20%7C%2011-0078D4?logo=windows&logoColor=white)
![.NET Framework 4.x](https://img.shields.io/badge/.NET%20Framework-4.x%20(Zero%20Deps)-512BD4?logo=dotnet&logoColor=white)
![Single-File C#](https://img.shields.io/badge/Source-Single--File%20C%23-239120?logo=csharp&logoColor=white)
![MIT License](https://img.shields.io/badge/License-MIT-green.svg)

</div>

---

在办公室、宿舍或公共场合远程控制家里 / 工位电脑时，有两个最影响体验的痛点：一是怕屏幕前的人看到你的操作（而官方隐私屏需要订阅），二是平板 / 手机外接鼠标经远控滚屏时经常出现反向回跳。  
**ToDesk MOD+** 将**智能隐私防窥屏**与**远控鼠标滚轮防回跳**整合进单个零第三方依赖的 C# 程序中，一键编译成约 **80 KB** 的绿色单文件 `.exe`，开箱即用。

## 界面预览

| 远控端可见控制面板（含防窥 + 滚轮防回跳） | 图形化快捷键录制 |
| :---: | :---: |
| ![远控端可见控制面板](assets/panel-preview.png) | ![图形化快捷键录制](assets/hotkey-dialog-preview.png) |

> 控制面板刻意不开启抓屏排除：本机前面的人被遮罩挡住看不到它，远控端却能清晰点击切换模式、调节滚轮防回跳强度与查看拦截计数。

## 核心功能一：智能隐私防窥屏

### 远控自动识别
- 默认开启 **`ToDeskAuto` 智能检测**：检测到 ToDesk 远控会话连接后约 **1 秒**自动开启本机遮罩，断开约 **2 秒**后自动恢复。
- 同时支持 **窗口关键字 / 类名**、**进程存在检测** 与 **仅手动开关** 模式，预置 `ToDesk.exe`、`SunloginClient.exe`、`RustDesk.exe`，可按需扩展到向日葵、RustDesk 等远控工具。

### 四种遮罩效果
| 模式 | 效果说明 |
| --- | --- |
| **纯黑屏**（`Black`） | 本地物理屏全黑，远控端完全透视正常操作 |
| **伪装图片**（`Image`） | 支持任意 `PNG / JPG / BMP / GIF` 图片，内存加载**不锁磁盘原文件**，支持「填充裁剪 / 等比居中 / 拉伸铺满」 |
| **假锁屏**（`LockScreen`） | 自动读取当前桌面壁纸加暗色蒙层，居中显示时间日期与自定义锁定提示文字 |
| **息屏断电**（`MonitorOff`） | 通过系统电源指令关闭物理显示器背光，适合彻底灭屏或绕过特殊显卡驱动场景 |

### 顺手快捷键与四重防锁死
- **一键单键解开黑屏**（默认 `F9`）：**仅在黑屏/防窥开启期间启用独立 `WH_KEYBOARD_LL` 低级钩子**，默认开启 `UnlockPhysicalOnly=1` **仅响应本机物理键盘**（平板 / 手机远控注入按键直接放行，打字绝不误解锁）；恢复显示后立即释放钩子，平时打字、玩游戏完全零干扰。
- **一键组合键再锁定黑屏**（默认 `Ctrl + Alt + L`）：幂等锁定，按下后立刻盖上遮罩（若已黑屏则保持锁定，不会误切回正常显示）。
- **总开关热键**（默认 `Ctrl + Alt + B`）：随时在开启与恢复之间切换。
- **四重防锁死兜底**：全局快捷键（图形化录键 + 系统占用冲突实时检测）+ 远控端可见控制面板 + 系统托盘双击/右键菜单 + 任务管理器结束 `ToDesk MOD+.exe` 进程。

### 防窥细节打磨
- **隐藏本机物理鼠标**（默认开启）：防窥期间通过 Windows 原生 `MagShowSystemCursor` 隐藏本地物理屏幕上的光标，旁人看不到鼠标乱动，远控端指针照常显示。
- **多屏混合 DPI 精准覆盖**：启用 `Per-Monitor Aware V2`，按每块物理显示器的真实像素坐标铺满遮罩，避免高分屏 / 副屏留白或偏移。
- **三层 Z 序抢占压制**：结合 `WM_WINDOWPOSCHANGED`、`SetWinEventHook`（监听前台切换与窗口显示/重排）及 `120ms` 轻量兜底巡检，防止其他普通 `TopMost` 悬浮提示条压到黑屏上方；自动跳过系统高层窗口（`Band > myBand`）与多屏兄弟遮罩，不闪烁、不争抢焦点。

## 核心功能二：远控鼠标滚轮防回跳（默认开启）

### 解决痛点
使用 iPad / 平板 / 手机外接鼠标经 ToDesk 远控 Windows 时，滚轮信号经常混入瞬时反向 `+120` 毛刺，导致向下翻页突然往回弹。本模块在底层直接识别并过滤这些抖动脉冲，同时保持正常的反向滚动响应。

### 架构亮点
- **独立高优先级钩子线程**：`WH_MOUSE_LL` 低级鼠标钩子运行在独立的 `AboveNormal` 专用消息线程，与防窥窗口 / 进程轮询彻底隔离，避免周期扫描引发指针顿挫或滚轮延迟。
- **零干扰本机物理鼠标**：默认开启「仅过滤远控注入滚轮」（仅处理携带 `LLMHF_INJECTED` 标志的注入事件），本机物理鼠标与触控板 100% 原样直通。
- **实时计数与一键控制**：面板和托盘右键菜单均支持开关防回跳、切换滤波档位、查看与重置已拦截次数。
- **零预热保护与防死锁反转**：内置固定长度 16 槽环形事件窗口（零 GC 分配、零锁竞争），首格滚动即生效防抖保护；反向簇合并不再重置计时间隔，避免快速连续反向滚动被「饿死」；反转途中混入单次旧方向毛刺会被忽略，杜绝“向上滑却一直向下滚”的误锁陷阱。
- **速度感知（Smart Momentum）**：持续跟踪同向滚动平均间隔，快速翻页时保持严格防抖，慢速微调定位（间隔 `>= 160ms`）时自动将反向确认放宽为 `2` 格，兼顾稳定与跟手。
- **垂直 / 水平双通道独立滤波**：`WM_MOUSEWHEEL`（垂直）与 `WM_MOUSEHWHEEL`（水平）各自使用独立的 `WheelAntiBounceFilter` 实例，横滑表格/时间轴同样防回跳且互不串状态。
- **零损耗诊断轨迹导出**：内存环形缓冲实时保留最近 **256 条**滚轮事件（平时零磁盘 I/O），右键托盘选择 **「导出最近滚轮轨迹（诊断）…」** 即可查看每条事件的间隔、`delta`、`flags`、`V/H` 通道、放行/拦截结果及动态窗口大小。

### 四档强度对比

| 档位 | 配置值（`WheelFixPreset`） | 反向确认 | 停顿解锁 / 短试探 | 突发屏蔽 | 反向簇合并 | 滑动投票窗 | 适用场景 |
| --- | --- | :---: | :---: | :---: | :---: | :---: | --- |
| **自适应** | `Auto`（兼容 `Adaptive`） | 3 格（慢速 2 格） | ≥520 ms / 340 ms | **P90 动态 50–280 ms** | 15 ms | 360 ms | 自动学习真实抖动耗时，推荐体验 |
| **均衡**（默认） | `Standard` | 3 格（慢速 2 格） | 520 ms / 360 ms | 60 ms | 15 ms | 360 ms | 日常远控通用，防抖与跟手平衡 |
| **极速** | `Fast`（兼容 `Mild`） | 2 格 | 450 ms / 320 ms | 55 ms | 15 ms | 300 ms | 需要频繁、超快切换上下方向 |
| **强力** | `Strong` | 3 格（慢速 2 格） | 650 ms / 380 ms | 80 ms | 20 ms | 420 ms | 重度滚轮抖动 / 高延迟远控链路 |

## 快速开始

### 环境要求
- Windows 10 **2004 (Build 19041)+** 或 Windows 11（支持 `WDA_EXCLUDEFROMCAPTURE`）
- 系统内置 .NET Framework 4.x（Windows 10/11 默认已自带，无需额外安装依赖）

### 编译与运行

1. **先关闭 ToDesk 官方隐私屏**，避免官方黑屏与本工具遮罩叠加冲突；如需防旁人误碰实体键鼠，可仅开启 ToDesk 自带的**「禁用被控端键鼠」**。
2. 克隆或下载仓库后，在项目目录运行一键编译脚本：

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

3. 双击生成的 `ToDesk MOD+.exe` 启动：
   - 启动后常驻系统托盘，并在主屏右上角显示远控端可见的控制面板。
   - 首次运行会自动生成 `ToDesk MOD+.config`（也可先将 `ToDesk MOD+.config.example` 复制改名为 `ToDesk MOD+.config` 后编辑）。

## 快捷键与完整配置项

### 默认快捷键

| 功能 | 默认快捷键 | 配置项 | 生效逻辑 |
| --- | --- | --- | --- |
| 一键解开黑屏（单个按键） | `F9` | `UnlockHotkey` | **仅遮罩开启期间挂钩**，默认仅响应本机物理键盘（`UnlockPhysicalOnly=1`），远控端打字不误触 |
| 一键再锁定黑屏（联合按键） | `Ctrl + Alt + L` | `LockHotkey` | 常驻监听；已黑屏时保持锁定不误切 |
| 总开关热键（开 / 关切换） | `Ctrl + Alt + B` | `Hotkey` | 常驻监听；需至少包含一个修饰键 |

> 点击面板或右键托盘菜单中的 **「设置快捷键…」** 即可直接按下键盘录键（兼容中文输入法环境），支持留空禁用、恢复默认及系统占用冲突实时检测。

### 常用配置项（见 [ToDesk MOD+.config.example](ToDesk%20MOD+.config.example)）

| 配置项 | 默认值 | 说明 |
| --- | --- | --- |
| `Mode` | `ToDeskAuto` | 检测模式：`ToDeskAuto` / `Window` / `Process` / `Manual` |
| `DisplayMode` | `Black` | 遮罩显示模式：`Black` / `Image` / `LockScreen` / `MonitorOff` |
| `ImagePath` | 空 | 自定义伪装图片路径（支持相对路径或完整路径） |
| `ImageFit` | `Fill` | 图片填充方式：`Fill`（填充裁剪）/ `Fit`（等比居中）/ `Stretch`（拉伸铺满） |
| `LockText` | `系统已锁定 · 请勿操作` | 假锁屏模式底部提示文字 |
| `DetectDelayMs` / `RestoreDelayMs` | `1000` / `2000` | 远控连接后延迟开启 / 断开后延迟恢复（毫秒） |
| `HideCursor` | `1` | 防窥开启时隐藏本机物理鼠标（`1` / `0`） |
| `ShowPanelOnStart` | `1` | 启动时显示远控端控制面板（`1` / `0`） |
| `AutoStart` | `0` | 开机自启（`1` / `0`，写入 `HKCU\...\Run` 下的 `ToDesk MOD+`） |
| `UnlockPhysicalOnly` | `1` | `1` = 单键解锁仅限本机物理键盘（过滤 `LLKHF_INJECTED` 远控注入按键）；`0` = 不区分来源 |
| `WheelFixEnabled` | `1` | 开启远控鼠标滚轮防回跳（`1` / `0`） |
| `WheelFixPreset` | `Standard` | 滚轮防回跳强度：`Auto` / `Standard` / `Fast` / `Strong` |
| `WheelFixOnlyInjected` | `1` | `1` = 仅过滤远控注入滚轮（不影响本机鼠标）；`0` = 过滤全部滚轮 |

### 目录结构

```text
ToDesk-MOD-Plus/
├── ToDesk MOD+.cs               # 完整单文件 C# 源码（零第三方依赖）
├── ToDesk MOD+.config.example   # 默认配置模板（首次运行自动生成 .config）
├── build.ps1                    # 一键编译脚本（输出 ToDesk MOD+.exe）
├── selfcheck.ps1                # 9 项实机自动化自检脚本
├── assets/                      # README 界面预览图
└── LICENSE                      # MIT 开源协议
```

## 9 项实机自检 (`selfcheck.ps1`)

编译后可运行自检脚本验证各项核心能力：

```powershell
powershell -ExecutionPolicy Bypass -File .\selfcheck.ps1
```

自检覆盖以下 **9 项实机测试**：
1. 物理显示器枚举（Per-Monitor V2 像素边界）
2. `WDA_EXCLUDEFROMCAPTURE` 抓屏豁免 DWM 实测
3. `ToDeskAuto` 会话检测逻辑执行校验
4. 配置项读写往返（含热键禁用、`UnlockPhysicalOnly` 与滚轮参数）与非锁盘图片加载
5. `MagShowSystemCursor` 本机鼠标隐藏与恢复
6. 单键解锁与组合键锁定 `RegisterHotKey` 注册探测
7. `WheelAntiBounce` 四档滤波（含自适应 P90、速度感知、零预热/防饿死/防陷阱回归、水平通道隔离与轨迹导出）及独立 `WH_MOUSE_LL` 钩子线程启停
8. `ZOrderGuard` 顶层 Z 序抢占压制与 `SetWinEventHook` 验证
9. `PhysicalUnlockGuard` 本机物理/远控注入键盘信号隔离判定与独立 `WH_KEYBOARD_LL` 钩子线程启停

## 常见问题（FAQ）

<details>
<summary><b>Q1：纯黑屏时笔记本屏幕还有轻微发灰的背光亮？</b></summary>

这是 IPS / LCD 屏幕的正常物理特性（显示纯黑像素时背光灯仍会微弱发光）。如果希望连背光也彻底熄灭，可在控制面板或托盘菜单切换为 **「息屏断电」** 模式（部分显卡驱动或防休眠软件可能会重新唤醒显示器，按实际环境选择即可）。
</details>

<details>
<summary><b>Q2：为什么远控端看得到控制面板，本机前面的人看不到？</b></summary>

全屏遮罩窗开启了 `WDA_EXCLUDEFROMCAPTURE` 且始终置顶，因此本机物理屏幕上只能看到遮罩；而远控端采集画面时 DWM 会自动过滤掉遮罩层，控制面板又刻意不开启抓屏排除，从而实现「本机被遮挡、远控可操作」的效果。
</details>

<details>
<summary><b>Q3：滚轮防回跳会影响我在本机直接用鼠标滚轮吗？</b></summary>

不会。默认开启了 `WheelFixOnlyInjected=1`，只拦截带 `LLMHF_INJECTED` 标记的软件/远控注入滚轮事件，本机物理鼠标和触控板事件直接原样放行。
</details>

<details>
<summary><b>Q4：手动按快捷键开关后，怎么切回自动检测？</b></summary>

手动开关后会进入「手动接管中」状态，防止下一秒又被自动检测改回去。点击面板上的 **「恢复自动」** 或托盘右键 **「恢复自动接管」** 即可立刻恢复；此外，当远控会话状态发生真实变化（例如断开后下次重新连接）时也会自动退出手动接管。
</details>

<details>
<summary><b>Q5：如何彻底卸载？</b></summary>

1. 右键系统托盘图标 → 若勾选过「开机自启」，先取消勾选 → 点击「退出」。
2. 直接删除程序所在文件夹即可（本工具不写入其他安装目录，自启项仅位于 `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` 下的 `ToDesk MOD+`）。
</details>

## 致谢与开源协议

- 防窥屏思路参考并融合自 [Yunchuan898/remote-desktop-blackscreen](https://github.com/Yunchuan898/remote-desktop-blackscreen)（远控自动检测 + 远控端可见控制面板）与 [HMawa/privacy-screen](https://github.com/HMawa/privacy-screen)（纯黑屏 / 自定义伪装图片 / 假锁屏切换），并在此基础上重构整合了单/组合热键、隐藏物理光标、Z 序防压盖以及独立线程远控滚轮防回跳滤波引擎。
- 本项目基于 [MIT License](LICENSE) 开源。
