using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.NPCs.Bosses.Neb;
using Redemption.NPCs.Bosses.Neb.Clone;
using Redemption.NPCs.Bosses.Neb.Phase2;
using Redemption.Rarities;
using Redemption.WorldGeneration.Soulless;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Usable.Summons
{
    [AutoloadEquip(EquipType.Neck)]
    public class CosmicLocket : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.NatureS, ElementID.CelestialS);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 13;
        }
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 32;
            Item.rare = RarityType<CosmicRarity>();
            Item.value = Item.buyPrice(1, 0, 0, 0);
            Item.accessory = true;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = false;
        }
        public override bool CanUseItem(Player player)
        {
            return !SoullessSub.IsAnySoullessSubActive() && !Main.dayTime && RedeBossDowned.nebDeath > 0 && !NPC.AnyNPCs(NPCType<Nebuleus>()) && !NPC.AnyNPCs(NPCType<Nebuleus2>()) && !NPC.AnyNPCs(NPCType<Nebuleus_Clone>()) && !NPC.AnyNPCs(NPCType<Nebuleus2_Clone>()) && !NPC.AnyNPCs(NPCType<Neb_Start>());
        }
        public override bool AltFunctionUse(Player player)
        {
            return RedeBossDowned.nebDeath > 5;
        }
        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                int type = NPCType<Neb_Start>();
                if (RedeBossDowned.nebDeath > 5)
                {
                    if (player.altFunctionUse == 2)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Teleport1, player.position);

                        if (RedeBossDowned.nebDeath < 7)
                        {
                            if (Main.netMode != NetmodeID.MultiplayerClient)
                                NPC.NewNPC(new EntitySource_BossSpawn(player), (int)player.position.X + 200, (int)player.position.Y - 200, type);
                            else
                                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
                        }
                        else
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Teleport1, player.position);

                            Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Other.NebGone"), Color.MediumPurple.R, Color.MediumPurple.G, Color.MediumPurple.B);
                            type = NPCType<Nebuleus_Clone>();

                            if (Main.netMode != NetmodeID.MultiplayerClient)
                                NPC.NewNPC(new EntitySource_BossSpawn(player), (int)player.position.X + 200, (int)player.position.Y - 200, type);
                            else
                                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
                        }
                    }
                    else
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Teleport2, player.position);

                        if (RedeBossDowned.nebDeath < 7)
                        {
                            type = NPCType<Nebuleus2>();

                            if (Main.netMode != NetmodeID.MultiplayerClient)
                                NPC.NewNPC(new EntitySource_BossSpawn(player), (int)player.position.X + 200, (int)player.position.Y - 200, type);
                            else
                                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
                        }
                        else
                        {
                            Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Other.NebGone"), Color.MediumPurple.R, Color.MediumPurple.G, Color.MediumPurple.B);
                            type = NPCType<Nebuleus2_Clone>();

                            if (Main.netMode != NetmodeID.MultiplayerClient)
                                NPC.NewNPC(new EntitySource_BossSpawn(player), (int)player.position.X + 200, (int)player.position.Y - 200, type);
                            else
                                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
                        }
                    }
                }
                else
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Teleport1, player.position);

                    if (RedeBossDowned.nebDeath < 7)
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            NPC.NewNPC(new EntitySource_BossSpawn(player), (int)player.position.X + 200, (int)player.position.Y - 200, type);
                        else
                            NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
                    }
                    else
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Teleport1, player.position);

                        Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Other.NebGone"), Color.MediumPurple.R, Color.MediumPurple.G, Color.MediumPurple.B);
                        type = NPCType<Nebuleus_Clone>();

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            NPC.NewNPC(new EntitySource_BossSpawn(player), (int)player.position.X + 200, (int)player.position.Y - 200, type);
                        else
                            NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
                    }
                }
            }
            return true;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            Player player = Main.LocalPlayer;
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip1"));
            if (tooltipLocation == -1)
                return;
            string text1 = Language.GetTextValue("Mods.Redemption.Items.CosmicLocket.SummonP1");
            string text2 = Language.GetTextValue("Mods.Redemption.Items.CosmicLocket.SummonP2");
            TooltipLine line = new(Mod, "text1", text1) { OverrideColor = Main.DiscoColor };
            TooltipLine line2 = new(Mod, "text2", text2) { OverrideColor = Main.DiscoColor };
            if (RedeBossDowned.nebDeath > 5)
                tooltips.Insert(tooltipLocation, line2);
            if (RedeBossDowned.nebDeath > 0)
                tooltips.Insert(tooltipLocation, line);
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            BuffPlayer modPlayer = player.RedemptionPlayerBuff();
            modPlayer.cosmicLocket = true;
            modPlayer.ElementalDamage[ElementID.Nature] += 0.12f;
            modPlayer.ElementalResistance[ElementID.Nature] += 0.12f;
            modPlayer.ElementalDamage[ElementID.Celestial] += 0.08f;
            modPlayer.ElementalResistance[ElementID.Celestial] += 0.08f;
        }
        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            Texture2D texture = TextureAssets.Item[Item.type].Value;
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            Texture2D flare = Request<Texture2D>("Redemption/Textures/PurpleEyeFlare").Value;
            Vector2 origin2 = new(flare.Width / 2, flare.Height / 2);
            float timer = (float)(ShrineArea.locketTimer / 600f);

            spriteBatch.Draw(texture, position, new Rectangle(0, 0, texture.Width, texture.Height), drawColor, 0, origin, scale, 0, 0f);
            spriteBatch.Draw(glow, position, new Rectangle(0, 0, texture.Width, texture.Height), new Color(255, 255, 255, 200) * timer, 0, origin, scale, 0, 0f);

            if (ShrineArea.locketTimer <= 0)
                return false;
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.UIScaleMatrix);

            spriteBatch.Draw(flare, position + new Vector2(6, 4), new Rectangle(0, 0, flare.Width, flare.Height), Color.White * Main.rand.NextFloat(.8f, 1f) * timer, 0, origin2, scale * Main.rand.NextFloat(.3f, .4f) * timer, SpriteEffects.None, 0f);
            spriteBatch.Draw(flare, position + new Vector2(6, 4), new Rectangle(0, 0, flare.Width, flare.Height), Color.White * Main.rand.NextFloat(.6f, 8f) * timer, 0, origin2, scale * Main.rand.NextFloat(.5f, .6f) * timer, SpriteEffects.None, 0f);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.UIScaleMatrix);
            return false;
        }
        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            Texture2D texture = TextureAssets.Item[Item.type].Value;
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            Texture2D flare = Request<Texture2D>("Redemption/Textures/PurpleEyeFlare").Value;
            Vector2 origin2 = new(flare.Width / 2, flare.Height / 2);
            Rectangle frame;
            float timer = (float)(ShrineArea.locketTimer / 600f);

            if (Main.itemAnimations[Item.type] != null)
                frame = Main.itemAnimations[Item.type].GetFrame(texture, Main.itemFrameCounter[whoAmI]);
            else
                frame = texture.Frame();
            Vector2 origin = frame.Size() / 2f;

            spriteBatch.Draw(texture, Item.Center - Main.screenPosition, frame, Color.White, rotation, origin, scale, SpriteEffects.None, 0f);
            spriteBatch.Draw(glow, Item.Center - Main.screenPosition, frame, new Color(255, 255, 255, 200) * timer, rotation, origin, scale, SpriteEffects.None, 0f);

            if (ShrineArea.locketTimer <= 0)
                return false;
            spriteBatch.End();
            spriteBatch.BeginAdditive();

            spriteBatch.Draw(flare, Item.Center + new Vector2(6, 4) - Main.screenPosition, new Rectangle(0, 0, flare.Width, flare.Height), Color.White * Main.rand.NextFloat(.8f, 1f) * timer, 0, origin2, scale * Main.rand.NextFloat(.3f, .4f) * timer, SpriteEffects.None, 0f);
            spriteBatch.Draw(flare, Item.Center + new Vector2(6, 4) - Main.screenPosition, new Rectangle(0, 0, flare.Width, flare.Height), Color.White * Main.rand.NextFloat(.6f, 8f) * timer, 0, origin2, scale * Main.rand.NextFloat(.5f, .6f) * timer, SpriteEffects.None, 0f);

            spriteBatch.End();
            spriteBatch.BeginDefault();
            return false;
        }
    }
}