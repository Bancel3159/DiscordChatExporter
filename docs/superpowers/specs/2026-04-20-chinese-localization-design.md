# 界面汉化设计方案

## 目标

为 Discord Chat Exporter 添加中文语言支持。

## 背景

该项目基于 Avalonia UI，已有英文、乌克兰语、德语、法语、西班牙语支持。需要添加简体中文。

## 实现方案

### 模块化扩展策略

不修改现有语言文件，通过增量添加的方式实现：

| 文件 | 操作 | 说明 |
|------|------|------|
| `Language.cs` | 添加 `Chinese` 枚举项 | 必须，UI 语言选择器需要 |
| `LocalizationManager.cs` | 添加 `case Language.Chinese` | 必须，工厂方法分发 |
| `LocalizationManager.Chinese.cs` | **新建** 完整翻译字典 | 不动现有文件 |

### 新建文件：`LocalizationManager.Chinese.cs`

路径：`DiscordChatExporter.Gui/Localization/LocalizationManager.Chinese.cs`

翻译 155+ 条字符串，参考现有语言文件格式：

```csharp
internal partial class LocalizationManager
{
    private static readonly Dictionary<string, string> _chinese = new()
    {
        // 按现有 EN/DE/FR 等文件的结构填充
        ["StringKey"] = "翻译文本",
        // ...
    };
}
```

### 翻译原则

- 术语统一（Export=导出，Channel=频道，Message=消息）
- 保持现有译文风格（简短、功能性）
- 覆盖所有 155+ 条字符串

## 受影响文件

- `DiscordChatExporter.Gui/Language.cs` — 增量添加
- `DiscordChatExporter.Gui/Localization/LocalizationManager.cs` — 增量添加 case
- `DiscordChatExporter.Gui/Localization/LocalizationManager.Chinese.cs` — 新建

## 验证方式

- 启动 GUI，在设置中选择"简体中文"
- 逐一检查各界面字符串显示正常
- 测试导出、设置等核心功能界面
