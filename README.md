SlashEffect - 拔刀斩特效插件

中文 | English

中文

简介

SlashEffect 是一个为 TShock 服务器设计的 Terraria 插件，它为近战武器添加了酷炫的拔刀斩特效。当玩家使用配置的武器时，有一定概率触发拔刀斩，对前方敌人造成额外伤害并显示华丽的视觉效果。

功能特点

· 🗡️ 拔刀斩特效：为近战武器添加随机触发的拔刀斩
· ⚔️ 可配置武器：支持自定义哪些武器可以触发特效
· 🎨 视觉效果：包含剑气效果和粒子特效
· ⚙️ 高度可配置：可调整触发概率、伤害倍率、攻击范围等参数
· 💬 玩家反馈：触发时向玩家发送提示消息
· 🎯 智能检测：自动检测近战武器，防止误触发

安装方法

1. 将编译好的 SlashEffect.dll 文件放入 TShock 服务器的 ServerPlugins 文件夹中
2. 重启 TShock 服务器
3. 插件会自动生成配置文件 slasheffect.json

命令列表

命令 权限 描述
/拔刀斩 列表 slasheffect.use 显示所有支持拔刀斩的武器
/拔刀斩 触发概率 <武器ID> <概率> slasheffect.use 设置武器触发概率(0-100)
/拔刀斩 伤害倍率 <武器ID> <倍率> slasheffect.use 设置武器伤害倍率
/拔刀斩 添加 <武器ID> slasheffect.use 添加新武器到拔刀斩列表
/拔刀斩 删除 <武器ID> slasheffect.use 从拔刀斩列表移除武器
/拔刀斩 重载 slasheffect.use 重新加载配置文件

配置文件说明

配置文件位于 TShock/slasheffect.json，结构如下：

```json
{
  "SlashWeapons": {
    "ID": {
      "TriggerChance": 15.0,
      "DamageMultiplier": 2.0,
      "Range": 200.0,
      "Knockback": 6.0,
      "EffectColor": "255,255,255"
    }
  }
}
```

配置项说明：

· TriggerChance: 触发概率（百分比）
· DamageMultiplier: 伤害倍率
· Range: 攻击范围（像素）
· Knockback: 击退力
· EffectColor: 特效颜色（RGB格式）

默认武器

插件默认包含以下武器的配置：

· 泰拉刃 (ID: 757) - 20%触发概率，2.5倍伤害
· 村正 (ID: 349) - 15%触发概率，2.0倍伤害
· 星怒 (ID: 495) - 25%触发概率，3.0倍伤害

权限节点

· slasheffect.use - 使用拔刀斩相关命令

兼容性

· TShock 4.5.0 及以上版本
· Terraria 1.4.4 及以上版本

故障排除

1. 插件无法加载
   · 检查 TShock 版本是否兼容
   · 确认 .NET 版本正确
2. 特效不显示
   · 检查武器是否已添加到配置
   · 确认触发概率设置合理
3. 命令无法使用
   · 检查玩家是否拥有 slasheffect.use 权限
   · 确认命令语法正确

更新日志

v1.0.2

· 修复近战武器检测问题
· 优化视觉效果
· 改进错误处理

v1.0.1

· 修复网络同步问题
· 改进配置系统

v1.0.0

· 初始版本发布

技术支持

如有问题或建议，请联系插件作者。

---

English

Introduction

SlashEffect is a Terraria plugin for TShock servers that adds cool slash effects to melee weapons. When players use configured weapons, there's a chance to trigger a slash attack that deals extra damage to enemies in front and displays stunning visual effects.

Features

· 🗡️ Slash Effects: Randomly triggered slash attacks for melee weapons
· ⚔️ Configurable Weapons: Support for customizing which weapons can trigger effects
· 🎨 Visual Effects: Includes sword energy effects and particle effects
· ⚙️ Highly Configurable: Adjustable trigger chance, damage multiplier, attack range, etc.
· 💬 Player Feedback: Sends notification messages when triggered
· 🎯 Smart Detection: Automatically detects melee weapons to prevent false triggers

Installation

1. Place the compiled SlashEffect.dll file into the ServerPlugins folder of your TShock server
2. Restart the TShock server
3. The plugin will automatically generate the configuration file slasheffect.json

Commands

Command Permission Description
/slash list slasheffect.use Show all weapons that support slash effects
/slash chance <WeaponID> <Chance> slasheffect.use Set weapon trigger chance (0-100)
/slash damage <WeaponID> <Multiplier> slasheffect.use Set weapon damage multiplier
/slash add <WeaponID> slasheffect.use Add new weapon to slash list
/slash remove <WeaponID> slasheffect.use Remove weapon from slash list
/slash reload slasheffect.use Reload configuration file

Configuration

Configuration file is located at TShock/slasheffect.json with the following structure:

```json
{
  "SlashWeapons": {
    "ID": {
      "TriggerChance": 15.0,
      "DamageMultiplier": 2.0,
      "Range": 200.0,
      "Knockback": 6.0,
      "EffectColor": "255,255,255"
    }
  }
}
```

Configuration Options:

· TriggerChance: Trigger chance (percentage)
· DamageMultiplier: Damage multiplier
· Range: Attack range (pixels)
· Knockback: Knockback force
· EffectColor: Effect color (RGB format)

Default Weapons

The plugin includes configurations for the following weapons by default:

· Terra Blade (ID: 757) - 20% trigger chance, 2.5x damage
· Muramasa (ID: 349) - 15% trigger chance, 2.0x damage
· Star Wrath (ID: 495) - 25% trigger chance, 3.0x damage

Permissions

· slasheffect.use - Use slash effect related commands

Compatibility

· TShock 4.5.0 and above
· Terraria 1.4.4 and above

Troubleshooting

1. Plugin won't load
   · Check TShock version compatibility
   · Verify correct .NET version
2. Effects not displaying
   · Check if weapon is added to configuration
   · Verify trigger chance settings are reasonable
3. Commands not working
   · Check if player has slasheffect.use permission
   · Verify command syntax is correct

Changelog

v1.0.2

· Fixed melee weapon detection issues
· Optimized visual effects
· Improved error handling

v1.0.1

· Fixed network synchronization issues
· Improved configuration system

v1.0.0

· Initial release

Support

For issues or suggestions, please contact the plugin author.