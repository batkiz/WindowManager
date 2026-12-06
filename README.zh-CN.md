# Window Manager for Command Palette

> [English](README.md) | [简体中文](README.zh-CN.md)

一款面向 Microsoft PowerToys Command Palette、风格类似 Raycast 的小型窗口管理工具。所有操作都作用于当前聚焦窗口所在的显示器，并按该显示器的工作区（已扣除任务栏等保留区域）计算布局。

## 命令

| 命令 | 说明 |
| --- | --- |
| Almost Max | 默认取工作区宽、高的 90% 并居中 |
| Reasonable Size | 默认取工作区宽、高的 60% 并居中，上限为 1025 × 900 个设备独立像素 |
| Center Window | 保持窗口大小不变，将其居中 |
| Size 80 / Size 60 | 缩放到工作区的 80% / 60% 并居中 |
| Left / Right / Top / Bottom Half | 吸附到工作区的左 / 右 / 上 / 下一半 |
| Top Left / Top Right / Bottom Left / Bottom Right | 吸附到工作区的四个四分之一区域 |
| Move to Next / Previous Display | 移动到相邻显示器，保持相对大小与位置 |
| Restore Previous Bounds | 在最近两次窗口位置之间切换 |

所有命令都以顶层形式暴露，因此可以在 Command Palette 中为它们分配别名或全局快捷键。

## 系统要求

- Windows 10/11，安装较新的 [PowerToys](https://github.com/microsoft/PowerToys)（需启用 Command Palette）
- 若采用侧载方式安装未签名的 MSIX，需要开启 Windows 开发人员模式（[签名与分发](#签名与分发)）

## 安装

### 1. 一键安装（推荐）

```powershell
powershell -ExecutionPolicy Bypass -Command "irm https://raw.githubusercontent.com/batkiz/WindowManager/main/scripts/install.ps1 | iex"
```

脚本会自动下载 `win-x64` 或 `win-arm64` 的最新 MSIX，在权限允许时开启开发人员模式，并安装扩展。也可以用 `-Version` 指定版本：

```powershell
git clone https://github.com/batkiz/WindowManager.git
.\WindowManager\scripts\install.ps1 -Version v0.1.0
```

### 2. 手动安装

1. 打开 GitHub Releases 页面，按 CPU 架构下载 MSIX：Intel/AMD 选择 `WindowManager-<版本>-win-x64.msix`，ARM64 选择 `WindowManager-<版本>-win-arm64.msix`。
2. 如果安装被拒绝，先开启 Windows 开发人员模式。
3. 双击 MSIX，或在 PowerShell 中执行 `Add-AppxPackage .\WindowManager-0.1.0-win-x64.msix`。

### 3. 从源码构建

```
dotnet build .\WindowManager\WindowManager.csproj -p:Platform=x64
```

开发调试：用 Visual Studio 2022+ 打开 `WindowManager.slnx`，选择 `x64`（或 `ARM64`），然后使用「生成 > 部署 WindowManager」。需要 .NET 10 SDK、Windows App SDK 工具链，并开启开发人员模式。

## 使用

打开 Command Palette，Window Manager 的命令会出现在扩展列表中。如果安装后没有出现，重启 Command Palette，或运行 **Reload Command Palette Extension**。别名与全局快捷键可在 Command Palette 设置的「扩展 > 已安装」中配置。

扩展设置页提供两个选项：

- **Almost Max size**：输入 `90%` 这样的百分比，或输入 0–500 的整数指定四边的物理像素边距。已有的像素边距设置继续生效。
- **Reasonable Size percentage**：设置宽、高占工作区的百分比（1–100）。尺寸上限随显示器 DPI 缩放。
- **Remember previous bounds**：开启「恢复之前位置」功能，并支持在两个位置之间来回切换。

注意：移动提权后的窗口时受 Windows 完整性级别限制。如果需要在提权状态下管理窗口，请以管理员身份运行 PowerToys。

## 开发

运行与平台无关的几何计算测试：

```powershell
dotnet run --project .\WindowManager.Core.Tests\WindowManager.Core.Tests.csproj
```

代码结构：

```
WindowManager/
  Commands/    Command Palette 命令层
  Interop/     Win32 P/Invoke
  Settings/    基于 JSON 的扩展设置
  Windowing/   窗口发现、显示器与规范化布局
```

推送 `v*` 标签会触发 Release 工作流：自动构建 x64 与 ARM64 的 MSIX，并上传到 GitHub Release。

## 签名与分发

目前 Release 中的 MSIX 未签名，侧载需要开启开发人员模式。若希望普通用户更简单地安装：

- 将应用发布到 Microsoft Store，或
- 用受信任证书为 MSIX 签名，再提交给 [winget](https://github.com/microsoft/winget-pkgs)。

包可通过 Store 或 winget 安装后，再向官方 [Command Palette 社区图库](https://github.com/microsoft/CmdPal-Extensions) 提交 PR，用户即可在 Command Palette 内直接发现并一键安装。

## 许可证

[MIT](LICENSE)
