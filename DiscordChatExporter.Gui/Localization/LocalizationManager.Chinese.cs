using System.Collections.Generic;

namespace DiscordChatExporter.Gui.Localization;

public partial class LocalizationManager
{
    private static readonly IReadOnlyDictionary<string, string> ChineseLocalization =
        new Dictionary<string, string>
        {
            // Dashboard
            [nameof(PullGuildsTooltip)] = "获取可用的服务器和频道 (Enter)",
            [nameof(SettingsTooltip)] = "设置",
            [nameof(LastMessageSentTooltip)] = "最后消息发送时间:",
            [nameof(TokenWatermark)] = "Token",
            // Token instructions (personal account)
            [nameof(TokenPersonalHeader)] = "获取个人账户的 Token:",
            [nameof(TokenPersonalTosWarning)] =
                "*  自动操作用户账户技术上违反 TOS — **风险自负**!",
            [nameof(TokenPersonalInstructions)] = """
                1. 在网页浏览器中打开 Discord 并登录
                2. 打开任意服务器或私信频道
                3. 按 **Ctrl+Shift+I** 打开开发者工具
                4. 切换到 **Network** (网络) 选项卡
                5. 按 **Ctrl+R** 刷新页面
                6. 切换不同频道以触发网络请求
                7. 搜索以 **messages** 开头的请求
                8. 在右侧选择 **Headers** 选项卡
                9. 向下滚动到 **Request Headers** 部分
                10. 复制 **authorization** header 的值
                """,
            // Token instructions (bot)
            [nameof(TokenBotHeader)] = "获取机器人的 Token:",
            [nameof(TokenBotInstructions)] = """
                Token 在机器人创建时生成。如果丢失了，重新生成一个:

                1. 打开 Discord [开发者 portal](https://discord.com/developers/applications)
                2. 打开你的应用设置
                3. 在左侧导航到 **Bot** 部分
                4. 在 **Token** 下点击 **Reset Token**
                5. 点击 **Yes, do it!** 并验证以确认
                *  使用旧 Token 的集成将停止工作直到更新
                *  你的机器人需要启用 **Message Content Intent** 才能读取消息
                """,
            [nameof(TokenHelpText)] =
                "如果你有问题或疑问，请参阅 [文档](https://github.com/Tyrrrz/DiscordChatExporter/tree/prime/.docs)",
            // Settings
            [nameof(SettingsTitle)] = "设置",
            [nameof(ThemeLabel)] = "主题",
            [nameof(ThemeTooltip)] = "首选用户界面主题",
            [nameof(LanguageLabel)] = "语言",
            [nameof(LanguageTooltip)] = "首选用户界面语言",
            [nameof(AutoUpdateLabel)] = "自动更新",
            [nameof(AutoUpdateTooltip)] = "每次启动时执行自动更新",
            [nameof(PersistTokenLabel)] = "保存 Token",
            [nameof(PersistTokenTooltip)] = """
                将上次使用的 Token 保存到文件，以便在会话之间保持。
                **警告**: 虽然 Token 是加密存储的，但攻击者仍可能通过访问你的系统来恢复它。
                """,
            [nameof(RateLimitPreferenceLabel)] = "速率限制偏好",
            [nameof(RateLimitPreferenceTooltip)] =
                "是否遵守建议的速率限制。如果禁用，仅会遵守硬性速率限制（即 429 响应）。",
            [nameof(ShowThreadsLabel)] = "显示线程",
            [nameof(ShowThreadsTooltip)] = "在频道列表中显示哪些类型的线程",
            [nameof(LocaleLabel)] = "区域设置",
            [nameof(LocaleTooltip)] = "格式化日期和数字时使用的区域设置",
            [nameof(NormalizeToUtcLabel)] = "标准化为 UTC",
            [nameof(NormalizeToUtcTooltip)] = "将所有时间戳标准化为 UTC+0",
            [nameof(ParallelLimitLabel)] = "并行限制",
            [nameof(ParallelLimitTooltip)] = "可同时导出的频道数量",
            // Export Setup
            [nameof(ChannelsSelectedText)] = "个频道已选择",
            [nameof(OutputPathLabel)] = "输出路径",
            [nameof(OutputPathTooltip)] = """
                输出文件或目录路径。

                如果指定了目录，文件名将根据频道名称和导出参数自动生成。

                目录路径必须以斜杠结尾以避免歧义。

                可用的模板标记:
                **%g** — 服务器 ID
                **%G** — 服务器名称
                **%t** — 分类 ID
                **%T** — 分类名称
                **%c** — 频道 ID
                **%C** — 频道名称
                **%p** — 频道位置
                **%P** — 分类位置
                **%a** — 开始日期
                **%b** — 结束日期
                **%d** — 当前日期
                """,
            [nameof(FormatLabel)] = "格式",
            [nameof(FormatTooltip)] = "导出格式",
            [nameof(AfterDateLabel)] = "开始日期",
            [nameof(AfterDateTooltip)] = "仅包含此日期之后发送的消息",
            [nameof(BeforeDateLabel)] = "结束日期",
            [nameof(BeforeDateTooltip)] = "仅包含此日期之前发送的消息",
            [nameof(AfterTimeLabel)] = "开始时间",
            [nameof(AfterTimeTooltip)] = "仅包含此时间之后发送的消息",
            [nameof(BeforeTimeLabel)] = "结束时间",
            [nameof(BeforeTimeTooltip)] = "仅包含此时间之前发送的消息",
            [nameof(PartitionLimitLabel)] = "分区限制",
            [nameof(PartitionLimitTooltip)] =
                "将输出分割为分区，每个分区限制在指定的消息数量（如 '100'）或文件大小（如 '10mb'）",
            [nameof(MessageFilterLabel)] = "消息过滤器",
            [nameof(MessageFilterTooltip)] =
                "仅包含满足此过滤器的消息（如 'from:foo#1234' 或 'has:image'）。参阅文档了解更多。",
            [nameof(ReverseMessageOrderLabel)] = "反转消息顺序",
            [nameof(ReverseMessageOrderTooltip)] =
                "以反向时间顺序导出消息（最新的在前）",
            [nameof(FormatMarkdownLabel)] = "格式化 Markdown",
            [nameof(FormatMarkdownTooltip)] =
                "处理 Markdown、提及和其他特殊标记",
            [nameof(DownloadAssetsLabel)] = "下载资源",
            [nameof(DownloadAssetsTooltip)] =
                "下载导出中引用的资源（用户头像、附件、嵌入式图片等）",
            [nameof(ReuseAssetsLabel)] = "复用资源",
            [nameof(ReuseAssetsTooltip)] =
                "复用之前下载的资源以避免冗余请求",
            [nameof(AssetsDirPathLabel)] = "资源目录路径",
            [nameof(AssetsDirPathTooltip)] =
                "将资源下载到此目录。如果未指定，资源目录路径将从输出路径派生。",
            [nameof(AdvancedOptionsTooltip)] = "切换高级选项",
            [nameof(ExportButton)] = "导出",
            // Common buttons
            [nameof(CloseButton)] = "关闭",
            [nameof(CancelButton)] = "取消",
            // Dialog messages
            [nameof(UkraineSupportTitle)] = "感谢你对乌克兰的支持!",
            [nameof(UkraineSupportMessage)] = """
                俄罗斯对我的国家发动种族灭绝战争，我感激每一个继续与乌克兰站在一起为我们争取自由的人。

                点击"了解更多"了解你可以如何提供帮助。
                """,
            [nameof(LearnMoreButton)] = "了解更多",
            [nameof(UnstableBuildTitle)] = "不稳定版本警告",
            [nameof(UnstableBuildMessage)] = """
                你正在使用 {0} 的开发版本。这些版本未经彻底测试，可能包含错误。

                开发版本禁用自动更新。

                如果你想下载稳定版本，点击"查看发布"。
                """,
            [nameof(SeeReleasesButton)] = "查看发布",
            [nameof(UpdateDownloadingMessage)] = "正在下载 {1} v{0} 的更新...",
            [nameof(UpdateReadyMessage)] =
                "更新已下载，将在退出时安装",
            [nameof(UpdateInstallNowButton)] = "立即安装",
            [nameof(UpdateFailedMessage)] = "执行应用程序更新失败",
            [nameof(ErrorPullingGuildsTitle)] = "获取服务器出错",
            [nameof(ErrorPullingChannelsTitle)] = "获取频道出错",
            [nameof(ErrorExportingTitle)] = "导出频道出错",
            [nameof(SuccessfulExportMessage)] = "成功导出 {0} 个频道",
        };
}