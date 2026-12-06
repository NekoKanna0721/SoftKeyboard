# SoftKeyboard

Windows 桌面拼音软键盘，使用 C# 和 WPF（.NET Framework 4.7.2）编写。

## 说明

- 无焦点悬浮窗口（`WS_EX_NOACTIVATE`），点击按键时不抢占目标输入窗口焦点
- 内置离线拼音词库（`Assets/PinyinDict.txt`）与候选词栏，支持中英文切换
- 包含全局键盘钩子与多套界面配色主题

## 构建

需要 Windows 环境与 Visual Studio（安装 .NET 桌面开发组件，目标框架 `.NET Framework 4.7.2`），打开 `MyPinyinKeyboard.csproj` 编译即可。
