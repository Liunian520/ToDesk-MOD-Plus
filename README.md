# ToDesk 隐私防窥屏 (`ToDeskPrivacyScreen`)

融合开源项目 `Yunchuan898/remote-desktop-blackscreen`（远控自动检测 + 远控端可见控制面板）与 `HMawa/privacy-screen`（纯黑屏 / 自定义伪装图片 / 假锁屏切换），并针对 Windows 11 双屏混合 DPI 与 ToDesk 进程/窗口特征做了专门适配。

## 目录文件

- `ToDeskPrivacyScreen.cs`：完整 C# 源码（基于系统自带 .NET Framework 4.x 编译，零第三方依赖）
- `ToDeskPrivacyScreen.config.example`：默认配置文件模板（首次运行程序会自动生成 `ToDeskPrivacyScreen.config`，也可自行复制重命名使用）
- `build.ps1`：一键本地编译脚本（运行后生成单文件绿色可执行程序 `ToDeskPrivacyScreen.exe`）
- `selfcheck.ps1`：显示器枚举、抓屏豁免、热键注册与配置/图片加载一键自检脚本
- `LICENSE`：MIT 开源协议

## 快速使用

1. **先关闭 ToDesk 官方隐私屏**：避免官方黑屏与第三方遮罩叠加导致冲突；如需要防旁人误碰实体键鼠，可仅开启 ToDesk 免费自带的**「禁用被控端键鼠」**。
2. **编译并启动程序**：先运行 `.\build.ps1` 编译生成 `ToDeskPrivacyScreen.exe`，再双击运行即可（首次运行会自动在同目录生成 `ToDeskPrivacyScreen.config`）。
   - 启动后程序常驻系统托盘，并在主屏右上角显示一个**远控端可见的控制面板**。
   - 默认处于 `ToDeskAuto`（ToDesk 智能自动）模式：检测到 ToDesk 远控会话连接约 1 秒后自动开启本机遮罩，断开约 2 秒后自动恢复。
3. **随时切换显示效果**：
   - 在右上角控制面板或托盘右键菜单中，可一键切换：
     - **纯黑屏**：本地物理屏全黑，远控端完全透视操作。
     - **伪装图片**：点击「选择伪装图片…」挑选任意 PNG/JPG/BMP/GIF 图片（支持「填充裁剪 / 等比居中 / 拉伸铺满」），加载到内存且不锁磁盘原文件，可随时替换覆盖图片。
     - **假锁屏**：自动读取当前桌面壁纸加暗色蒙层，居中显示时间日期与自定义锁定提示文字（本地像锁屏，远控端照常操作）。
     - **息屏断电**：通过系统电源指令关闭物理显示器背光（适合特殊驱动绕过抓屏豁免的场景）。
   - **隐藏本机物理鼠标**（默认开启）：开启防窥时通过 Windows 原生 `MagShowSystemCursor` 隐藏本地物理屏幕上的鼠标指针，防止旁人看到光标移动，同时不影响 ToDesk 远控端正常显示光标（可在面板或托盘菜单随时开关）。

## 防锁死与快捷键

无论本地屏幕处于黑屏、伪装图还是假锁屏状态，都有四种方式随时开关或恢复：

1. **全局快捷键**：
   - **一键解开黑屏（单个按键）**：默认 `F9`，可在面板或托盘点击 **「设置快捷键…」** 自定义（也可在 `ToDeskPrivacyScreen.config` 中修改 `UnlockHotkey=`）。该单键**仅在黑屏/防窥开启期间注册生效**，平时完全释放，不会影响日常打字或游戏。
   - **一键再锁定黑屏（联合按键）**：默认 `Ctrl + Alt + L`（`LockHotkey=`），按下后立即再次锁定黑屏（若已黑屏则保持锁定，不会误切回正常显示）。
   - **总开关热键（开/关切换）**：默认 `Ctrl + Alt + B`（`Hotkey=`）。
   - 在面板点击 **「设置快捷键…」** 或右键托盘菜单选择 **「设置快捷键…」**，即可通过图形界面直接按下按键录制上述三组热键（含系统占用冲突即时检测）。
2. **远控端控制面板**：该面板**刻意不开启抓屏排除**，所以本机前面的人看不见它（被遮罩挡住），但 ToDesk 远控端清晰可见且可直接用鼠标点击切换。
3. **托盘双击 / 右键菜单**：双击托盘图标切换开关，右键可改模式、恢复自动接管、打开配置或查看日志。
4. **物理兜底**：点击任务管理器结束 `ToDeskPrivacyScreen.exe` 进程即可立即清除遮罩。

> 提示：手动开关后会进入「手动接管中」状态；点击面板「恢复自动」按钮，或者等当前远控会话状态发生真实变化（例如断开后下次重连）时会自动退出手动接管。

## 编译与自检

如需编译或修改源码后重新编译：

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

运行自检（验证物理屏识别、`WDA_EXCLUDEFROMCAPTURE` 实机抓屏豁免、ToDesk 检测、配置往返、图片加载、光标隐藏与热键注册）：

```powershell
powershell -ExecutionPolicy Bypass -File .\selfcheck.ps1
```

## 彻底卸载

1. 右键托盘图标 → 若勾选过「开机自启」，先取消勾选 → 点击「退出」。
2. 直接删除程序所在文件夹即可（程序不写入其他安装目录，自启项仅存放在 `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` 下的 `ToDeskPrivacyScreen`）。

## 开源协议

本项目基于 [MIT License](LICENSE) 开源。
