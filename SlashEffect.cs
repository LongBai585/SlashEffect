using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Threading;
using Terraria;
using Terraria.ID;
using TerrariaApi.Server;
using TShockAPI;
using TShockAPI.Hooks;
using Microsoft.Xna.Framework;

namespace SlashEffect
{
    [ApiVersion(2, 1)]
    public class SlashEffect : TerrariaPlugin
    {
        public override string Name => "SlashEffect";
        public override string Author => "泷白";
        public override string Description => "为武器添加拔刀斩特效 - 分子一文字版本";
        public override Version Version => new Version(1, 0, 0);

        private static string ConfigPath => Path.Combine(TShock.SavePath, "slasheffect.json");
        private static SlashConfig Config = new SlashConfig();
        private static Random rand = new Random();

        public SlashEffect(Main game) : base(game)
        {
            Order = 1;
        }

        public override void Initialize()
        {
            LoadConfig();
            Commands.ChatCommands.Add(new Command("slasheffect.use", SlashCommand, "拔刀斩", "slash"));
            ServerApi.Hooks.GameUpdate.Register(this, OnGameUpdate);
            TShock.Log.ConsoleInfo("[SlashEffect] 分子一文字拔刀斩插件已加载! 作者: 泷白 版本: 1.0.0");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ServerApi.Hooks.GameUpdate.Deregister(this, OnGameUpdate);
            }
            base.Dispose(disposing);
        }

        private void OnGameUpdate(EventArgs args)
        {
            if (Main.gamePaused)
                return;

            try
            {
                foreach (TSPlayer tsPlayer in TShock.Players)
                {
                    if (tsPlayer == null || !tsPlayer.Active || tsPlayer.TPlayer == null)
                        continue;

                    Player player = tsPlayer.TPlayer;
                    if (player.active && player.itemAnimation > 0 && player.HeldItem != null)
                    {
                        Item item = player.HeldItem;
                        if (!item.IsAir && IsMeleeWeapon(item))
                        {
                            TryTriggerSlashEffect(player, tsPlayer.Index);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TShock.Log.ConsoleError($"[SlashEffect] 更新时出错: {ex}");
            }
        }

        private bool IsMeleeWeapon(Item item)
        {
            if (item.useStyle == ItemUseStyleID.Swing || 
                item.useStyle == ItemUseStyleID.Thrust ||
                item.useStyle == ItemUseStyleID.Shoot)
            {
                if (item.maxStack == 1 && 
                    item.damage > 0 && 
                    item.pick == 0 && item.axe == 0 && item.hammer == 0)
                {
                    if (item.melee || 
                        item.UseSound == SoundID.Item1 || 
                        item.UseSound == SoundID.Item15 ||
                        item.UseSound == SoundID.Item65)
                    {
                        return true;
                    }
                    
                    if (item.useStyle == ItemUseStyleID.Swing && item.noMelee == false)
                    {
                        return true;
                    }
                }
            }
            
            if (Config.SlashWeapons.ContainsKey(item.netID))
            {
                return true;
            }
            
            return false;
        }

        private void TryTriggerSlashEffect(Player player, int playerIndex)
        {
            if (player.HeldItem == null)
                return;

            int itemId = player.HeldItem.netID;
            
            if (Config.SlashWeapons.ContainsKey(itemId))
            {
                WeaponConfig weaponConfig = Config.SlashWeapons[itemId];
                if (rand.NextDouble() * 100 <= weaponConfig.TriggerChance)
                {
                    PerformMolecularSlash(player, playerIndex, weaponConfig);
                }
            }
        }

        private void PerformMolecularSlash(Player player, int playerIndex, WeaponConfig weaponConfig)
        {
            try
            {
                int baseDamage = player.HeldItem.damage;
                int damage = (int)(baseDamage * weaponConfig.DamageMultiplier);
                Vector2 sourcePos = player.position; // 记录原始位置
                TSPlayer tsPlayer = TShock.Players[playerIndex];

                // 获取50格范围内最近的NPC
                NPC nearestNPC = FindNearestNPC(player.Center, 50 * 16);
                if (nearestNPC == null)
                {
                    // 如果没有找到NPC，使用默认的简单效果
                    PerformSimpleSlash(player, playerIndex, weaponConfig);
                    return;
                }

                // 在后台线程执行复杂的分子一文字效果
                Task.Run(async () =>
                {
                    try
                    {
                        Vector2 npcCenter = nearestNPC.Center;
                        int npcDirection = nearestNPC.direction;

                        // === 第一次传送：闪现到NPC背后 ===
                        Vector2 behindPos = new Vector2(
                            npcCenter.X - (npcDirection * 16 * 8),
                            npcCenter.Y
                        );
                        
                        if (tsPlayer != null && tsPlayer.Active)
                        {
                            tsPlayer.Teleport(behindPos.X, behindPos.Y);
                            tsPlayer.SendMessage("一闪!", GetColorFromString(weaponConfig.EffectColor));
                        }

                        // 第一次斩击：水平扇形斩
                        for (int i = 0; i < 9; i++)
                        {
                            float angle = (-180 + i * 75) * (float)(Math.PI / 180);
                            Vector2 slashVel = new Vector2(
                                (float)Math.Cos(angle) * 15,
                                (float)Math.Sin(angle) * 15
                            );
                            
                            CreateSlashProjectile(behindPos, slashVel, playerIndex, (int)(damage * 1.2), 40, weaponConfig);
                        }
                        
                        await Task.Delay(150); // 150毫秒延迟

                        // === 第二次传送：闪现到NPC前方 ===
                        Vector2 frontPos = new Vector2(
                            npcCenter.X + (npcDirection * 16 * 8),
                            npcCenter.Y - 16 * 2
                        );
                        
                        if (tsPlayer != null && tsPlayer.Active)
                        {
                            tsPlayer.Teleport(frontPos.X, frontPos.Y);
                            tsPlayer.SendMessage("二闪!", GetColorFromString(weaponConfig.EffectColor));
                        }

                        // 第二次斩击：垂直集中斩
                        for (int i = 0; i < 5; i++)
                        {
                            float angle = (-90 + i * 90) * (float)(Math.PI / 180);
                            Vector2 slashVel = new Vector2(
                                (float)Math.Cos(angle) * 20,
                                (float)Math.Sin(angle) * 20
                            );
                            
                            CreateSlashProjectile(frontPos, slashVel, playerIndex, (int)(damage * 1.5), 60, weaponConfig);
                        }

                        // === 五角星形爆发 ===
                        await Task.Delay(200);
                        if (tsPlayer != null && tsPlayer.Active)
                        {
                            tsPlayer.SendMessage("星爆!", GetColorFromString(weaponConfig.EffectColor));
                        }

                        for (int i = 0; i < 5; i++)
                        {
                            // 五角星的五个主方向（72°间隔）
                            float angle1 = (i * 72) * (float)(Math.PI / 180);
                            // 五角星的五个内凹方向（偏移36°）
                            float angle2 = (i * 72 + 36) * (float)(Math.PI / 180);
                            
                            // 主射线（15速度）
                            Vector2 vel1 = new Vector2(
                                (float)Math.Cos(angle1) * 15,
                                (float)Math.Sin(angle1) * 15
                            );
                            // 内凹射线（10速度）
                            Vector2 vel2 = new Vector2(
                                (float)Math.Cos(angle2) * 10,
                                (float)Math.Sin(angle2) * 10
                            );
                            
                            // 发射两组弹幕形成五角星
                            CreateSlashProjectile(frontPos, vel1, playerIndex, damage, 10, weaponConfig);
                            CreateSlashProjectile(frontPos, vel2, playerIndex, (int)(damage * 0.8), 10, weaponConfig);
                        }

                        // === 圆内随机弹幕（指向圆心+轻微偏移）===
                        _ = Task.Run(async () =>
                        {
                            float radius = 16 * 5; // 5格半径
                            for (int i = 0; i < 20; i++)
                            {
                                for (int j = 0; j < 2; j++)
                                {
                                    // 随机位置（圆内均匀分布）
                                    float angle = (float)(rand.NextDouble() * Math.PI * 2);
                                    float distance = (float)Math.Sqrt(rand.NextDouble()) * radius;
                                    
                                    Vector2 randomPos = new Vector2(
                                        frontPos.X + (float)Math.Cos(angle) * distance,
                                        frontPos.Y + (float)Math.Sin(angle) * distance
                                    );
                                    
                                    // 计算基本朝向（指向圆心）
                                    double baseAngle = Math.Atan2(frontPos.Y - randomPos.Y, frontPos.X - randomPos.X);
                                    // 添加±5°随机偏移（0.087弧度）
                                    double finalAngle = baseAngle + (rand.NextDouble() - 0.5) * 0.174;
                                    
                                    // 8-12随机速度
                                    float speed = 8 + (float)rand.NextDouble() * 4;
                                    Vector2 finalVel = new Vector2(
                                        (float)Math.Cos(finalAngle) * speed,
                                        (float)Math.Sin(finalAngle) * speed
                                    );
                                    
                                    // 生成弹幕
                                    CreateSlashProjectile(randomPos, finalVel, playerIndex, (int)(damage * 0.7), 30, weaponConfig);
                                }
                                await Task.Delay(200); // 0.2秒间隔
                            }
                        });

                        // 300毫秒后传回原点
                        await Task.Delay(300);
                        if (tsPlayer != null && tsPlayer.Active)
                        {
                            tsPlayer.Teleport(sourcePos.X, sourcePos.Y);
                            tsPlayer.SendMessage("收刀...", GetColorFromString(weaponConfig.EffectColor));
                        }
                    }
                    catch (Exception ex)
                    {
                        TShock.Log.ConsoleError($"[SlashEffect] 分子一文字效果执行出错: {ex}");
                    }
                });

            }
            catch (Exception ex)
            {
                TShock.Log.ConsoleError($"[SlashEffect] 执行分子一文字时出错: {ex}");
            }
        }

        private NPC FindNearestNPC(Vector2 center, float maxDistance)
        {
            NPC nearest = null;
            float nearestDistance = maxDistance;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (npc == null || !npc.active || npc.friendly || npc.life <= 0 || npc.dontTakeDamage)
                    continue;

                float distance = Vector2.Distance(center, npc.Center);
                if (distance < nearestDistance)
                {
                    nearest = npc;
                    nearestDistance = distance;
                }
            }

            return nearest;
        }

        private void CreateSlashProjectile(Vector2 position, Vector2 velocity, int playerIndex, int damage, int timeLeft, WeaponConfig config)
        {
            if (Main.netMode != 2)
                return;

            // 根据配置的颜色选择不同的弹幕类型
            int projectileId = GetProjectileIdByColor(config.EffectColor);

            int projIndex = Projectile.NewProjectile(
                Projectile.GetNoneSource(),
                position,
                velocity,
                projectileId,
                damage,
                config.Knockback,
                playerIndex
            );

            if (projIndex < Main.maxProjectiles)
            {
                Projectile proj = Main.projectile[projIndex];
                proj.hostile = false;
                proj.friendly = true;
                proj.timeLeft = timeLeft;
                proj.scale = 1.2f;
                
                // 注意：不能直接设置proj.color，因为Projectile类没有公开的color属性
                // 我们通过选择不同的弹幕ID来间接实现颜色效果
                
                NetMessage.SendData((int)PacketTypes.ProjectileNew, -1, -1, null, projIndex);
            }
        }

        // 根据颜色字符串选择对应的弹幕ID
        private int GetProjectileIdByColor(string colorString)
        {
            Color color = GetColorFromString(colorString);
            
            // 根据颜色选择不同的弹幕类型
            if (color.R > color.G && color.R > color.B)
            {
                // 红色系
                return ProjectileID.Fireball;
            }
            else if (color.G > color.R && color.G > color.B)
            {
                // 绿色系
                return ProjectileID.EmeraldBolt;
            }
            else if (color.B > color.R && color.B > color.G)
            {
                // 蓝色系
                return ProjectileID.AmethystBolt;
            }
            else if (color.R > 200 && color.G > 200)
            {
                // 黄色系
                return ProjectileID.HallowStar;
            }
            else if (color.R > 200 && color.B > 200)
            {
                // 紫色系
                return ProjectileID.ShadowBeamFriendly;
            }
            else
            {
                // 默认使用仙子女皇魔法弹幕
                return ProjectileID.FairyQueenMagicItemShot;
            }
        }

        private void PerformSimpleSlash(Player player, int playerIndex, WeaponConfig weaponConfig)
        {
            // 简单的备用效果，当没有找到NPC时使用
            try
            {
                int baseDamage = player.HeldItem.damage;
                int damage = (int)(baseDamage * weaponConfig.DamageMultiplier);
                Vector2 playerPosition = player.Center;
                int playerDirection = player.direction;

                // 创建简单的扇形斩击
                for (int i = 0; i < 5; i++)
                {
                    float angle = (-60 + i * 30) * (float)(Math.PI / 180);
                    Vector2 slashVel = new Vector2(
                        (float)Math.Cos(angle) * 12 * playerDirection,
                        (float)Math.Sin(angle) * 12
                    );
                    
                    CreateSlashProjectile(playerPosition, slashVel, playerIndex, damage, 45, weaponConfig);
                }

                TSPlayer tsPlayer = TShock.Players[playerIndex];
                if (tsPlayer != null && tsPlayer.Active)
                {
                    tsPlayer.SendMessage($"拔刀斩! 对前方敌人造成了 {damage} 点伤害!", GetColorFromString(weaponConfig.EffectColor));
                }
            }
            catch (Exception ex)
            {
                TShock.Log.ConsoleError($"[SlashEffect] 执行简单拔刀斩时出错: {ex}");
            }
        }

        private Color GetColorFromString(string colorString)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(colorString))
                    return Color.White;

                string[] parts = colorString.Split(',');
                if (parts.Length == 3)
                {
                    byte r = byte.Parse(parts[0].Trim());
                    byte g = byte.Parse(parts[1].Trim());
                    byte b = byte.Parse(parts[2].Trim());
                    return new Color(r, g, b);
                }
            }
            catch (Exception ex)
            {
                TShock.Log.ConsoleError($"[SlashEffect] 颜色解析失败: {ex}");
            }
            return Color.White;
        }

        private void SlashCommand(CommandArgs args)
        {
            if (args.Parameters.Count == 0)
            {
                ShowHelp(args.Player);
                return;
            }

            string subCommand = args.Parameters[0].ToLower();
            switch (subCommand)
            {
                case "列表":
                case "list":
                    ShowWeaponList(args.Player);
                    break;
                    
                case "触发概率":
                case "chance":
                    SetTriggerChance(args);
                    break;
                    
                case "伤害倍率":
                case "damage":
                    SetDamageMultiplier(args);
                    break;

                case "添加":
                case "add":
                    AddWeapon(args);
                    break;

                case "删除":
                case "remove":
                    RemoveWeapon(args);
                    break;
                    
                case "重载":
                case "reload":
                    LoadConfig();
                    args.Player.SendSuccessMessage("配置文件已重新加载");
                    break;
                    
                default:
                    args.Player.SendErrorMessage("未知命令，使用 /拔刀斩 查看可用命令");
                    break;
            }
        }

        private void ShowHelp(TSPlayer player)
        {
            player.SendInfoMessage("=== 分子一文字拔刀斩插件命令 ===");
            player.SendMessage("/拔刀斩 列表 - 显示所有支持拔刀斩的武器", Color.Yellow);
            player.SendMessage("/拔刀斩 触发概率 <武器ID> <概率> - 设置武器触发概率(0-100)", Color.Yellow);
            player.SendMessage("/拔刀斩 伤害倍率 <武器ID> <倍率> - 设置武器伤害倍率", Color.Yellow);
            player.SendMessage("/拔刀斩 添加 <武器ID> - 添加新武器到拔刀斩列表", Color.Yellow);
            player.SendMessage("/拔刀斩 删除 <武器ID> - 从拔刀斩列表移除武器", Color.Yellow);
            player.SendMessage("/拔刀斩 重载 - 重新加载配置文件", Color.Yellow);
        }

        private void ShowWeaponList(TSPlayer player)
        {
            player.SendInfoMessage("=== 拔刀斩武器列表 ===");
            if (Config.SlashWeapons.Count == 0)
            {
                player.SendInfoMessage("暂无配置武器");
                return;
            }

            foreach (var weapon in Config.SlashWeapons)
            {
                try
                {
                    string itemName = Terraria.Lang.GetItemNameValue(weapon.Key);
                    WeaponConfig config = weapon.Value;
                    player.SendMessage($"{itemName} (ID: {weapon.Key})", Color.LightBlue);
                    player.SendMessage($"  - 触发概率: {config.TriggerChance}%", Color.LightGray);
                    player.SendMessage($"  - 伤害倍率: {config.DamageMultiplier}x", Color.LightGray);
                    player.SendMessage($"  - 攻击范围: {config.Range}像素", Color.LightGray);
                    player.SendMessage($"  - 击退力: {config.Knockback}", Color.LightGray);
                    player.SendMessage($"  - 特效颜色: {config.EffectColor}", Color.LightGray);
                }
                catch
                {
                    player.SendMessage($"武器ID: {weapon.Key} (名称获取失败)", Color.Orange);
                }
            }
        }

        private void SetTriggerChance(CommandArgs args)
        {
            if (args.Parameters.Count < 3)
            {
                args.Player.SendErrorMessage("用法: /拔刀斩 触发概率 <武器ID> <概率>");
                return;
            }

            if (int.TryParse(args.Parameters[1], out int itemId) && float.TryParse(args.Parameters[2], out float chance))
            {
                if (chance < 0 || chance > 100)
                {
                    args.Player.SendErrorMessage("触发概率必须在 0-100 之间");
                    return;
                }
                
                if (!Config.SlashWeapons.ContainsKey(itemId))
                {
                    Config.SlashWeapons[itemId] = new WeaponConfig();
                }
                Config.SlashWeapons[itemId].TriggerChance = chance;
                SaveConfig();
                args.Player.SendSuccessMessage($"已设置武器 {itemId} 的拔刀斩触发概率为 {chance}%");
            }
            else
            {
                args.Player.SendErrorMessage("无效的参数! 武器ID和概率必须是数字");
            }
        }

        private void SetDamageMultiplier(CommandArgs args)
        {
            if (args.Parameters.Count < 3)
            {
                args.Player.SendErrorMessage("用法: /拔刀斩 伤害倍率 <武器ID> <倍率>");
                return;
            }

            if (int.TryParse(args.Parameters[1], out int itemId) && float.TryParse(args.Parameters[2], out float multiplier))
            {
                if (multiplier < 0.1f)
                {
                    args.Player.SendErrorMessage("伤害倍率必须大于 0.1");
                    return;
                }
                
                if (!Config.SlashWeapons.ContainsKey(itemId))
                {
                    Config.SlashWeapons[itemId] = new WeaponConfig();
                }
                Config.SlashWeapons[itemId].DamageMultiplier = multiplier;
                SaveConfig();
                args.Player.SendSuccessMessage($"已设置武器 {itemId} 的拔刀斩伤害倍率为 {multiplier}x");
            }
            else
            {
                args.Player.SendErrorMessage("无效的参数! 武器ID和倍率必须是数字");
            }
        }

        private void AddWeapon(CommandArgs args)
        {
            if (args.Parameters.Count < 2)
            {
                args.Player.SendErrorMessage("用法: /拔刀斩 添加 <武器ID>");
                return;
            }

            if (int.TryParse(args.Parameters[1], out int itemId))
            {
                if (itemId < 1)
                {
                    args.Player.SendErrorMessage("无效的武器ID");
                    return;
                }

                if (!Config.SlashWeapons.ContainsKey(itemId))
                {
                    Config.SlashWeapons[itemId] = new WeaponConfig();
                    SaveConfig();
                    args.Player.SendSuccessMessage($"已添加武器 {itemId} 到拔刀斩列表");
                }
                else
                {
                    args.Player.SendInfoMessage($"武器 {itemId} 已在拔刀斩列表中");
                }
            }
            else
            {
                args.Player.SendErrorMessage("无效的武器ID");
            }
        }

        private void RemoveWeapon(CommandArgs args)
        {
            if (args.Parameters.Count < 2)
            {
                args.Player.SendErrorMessage("用法: /拔刀斩 删除 <武器ID>");
                return;
            }

            if (int.TryParse(args.Parameters[1], out int itemId))
            {
                if (Config.SlashWeapons.Remove(itemId))
                {
                    SaveConfig();
                    args.Player.SendSuccessMessage($"已从拔刀斩列表移除武器 {itemId}");
                }
                else
                {
                    args.Player.SendInfoMessage($"武器 {itemId} 不在拔刀斩列表中");
                }
            }
            else
            {
                args.Player.SendErrorMessage("无效的武器ID");
            }
        }

        private void LoadConfig()
        {
            try
            {
                if (!File.Exists(ConfigPath))
                {
                    Config = new SlashConfig();
                    AddDefaultWeapons();
                    SaveConfig();
                    TShock.Log.ConsoleInfo("[SlashEffect] 已生成默认配置文件");
                    return;
                }

                string json = File.ReadAllText(ConfigPath);
                var loadedConfig = JsonSerializer.Deserialize<SlashConfig>(json);
                
                if (loadedConfig != null)
                {
                    Config = loadedConfig;
                    TShock.Log.ConsoleInfo($"[SlashEffect] 已加载配置文件，包含 {Config.SlashWeapons.Count} 个武器");
                }
                else
                {
                    throw new Exception("配置文件反序列化失败");
                }
            }
            catch (Exception ex)
            {
                TShock.Log.ConsoleError($"[SlashEffect] 加载配置文件失败: {ex}");
                TShock.Log.ConsoleInfo("[SlashEffect] 使用默认配置");
                Config = new SlashConfig();
                AddDefaultWeapons();
            }
        }

        private void AddDefaultWeapons()
        {
            // 添加适合分子一文字效果的武器
            Config.SlashWeapons[ItemID.TerraBlade] = new WeaponConfig 
            { 
                TriggerChance = 10f, // 降低触发概率，因为这个效果很强
                DamageMultiplier = 3.0f,
                Range = 500f,
                Knockback = 12f,
                EffectColor = "0,255,0"
            };
            
            Config.SlashWeapons[ItemID.Muramasa] = new WeaponConfig 
            { 
                TriggerChance = 15f,
                DamageMultiplier = 2.5f,
                Range = 400f,
                Knockback = 10f,
                EffectColor = "0,150,255"
            };
            
            Config.SlashWeapons[ItemID.StarWrath] = new WeaponConfig 
            { 
                TriggerChance = 8f,
                DamageMultiplier = 3.5f,
                Range = 600f,
                Knockback = 15f,
                EffectColor = "255,255,0"
            };

            // 添加武士刀
            Config.SlashWeapons[ItemID.Katana] = new WeaponConfig 
            { 
                TriggerChance = 20f,
                DamageMultiplier = 2.0f,
                Range = 300f,
                Knockback = 8f,
                EffectColor = "255,200,0"
            };
        }

        private void SaveConfig()
        {
            try
            {
                var options = new JsonSerializerOptions 
                { 
                    WriteIndented = true,
                    IgnoreReadOnlyProperties = true
                };
                
                string json = JsonSerializer.Serialize(Config, options);
                File.WriteAllText(ConfigPath, json);
                TShock.Log.ConsoleInfo("[SlashEffect] 配置文件已保存");
            }
            catch (Exception ex)
            {
                TShock.Log.ConsoleError($"[SlashEffect] 保存配置文件失败: {ex}");
            }
        }
    }

    public class SlashConfig
    {
        public Dictionary<int, WeaponConfig> SlashWeapons { get; set; } = new Dictionary<int, WeaponConfig>();
    }

    public class WeaponConfig
    {
        [Description("触发概率(百分比)")]
        public float TriggerChance { get; set; } = 15f;
        
        [Description("伤害倍率")]
        public float DamageMultiplier { get; set; } = 2.0f;
        
        [Description("攻击范围(像素)")]
        public float Range { get; set; } = 300f;
        
        [Description("击退力")]
        public float Knockback { get; set; } = 8f;
        
        [Description("特效颜色(R,G,B)")]
        public string EffectColor { get; set; } = "255,255,255";
    }
}