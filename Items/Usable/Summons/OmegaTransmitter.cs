using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.NPCs.Bosses.Cleaver;
using Redemption.NPCs.Bosses.Gigapora;
using Redemption.NPCs.Bosses.Obliterator;
using Redemption.NPCs.Bosses.OmegaSlayer;
using Redemption.WorldGeneration.Soulless;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;


namespace Redemption.Items.Usable.Summons
{
    public class OmegaTransmitter : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SortingPriorityBossSpawns[Item.type] = 13;
            Item.ResearchUnlockCount = 1;
            RedeGlowmask.AddGlowMask(Type, Texture + "_Glow");
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) => GlowmaskPlayer.DrawItemGlowMaskWorld(spriteBatch, Item, Request<Texture2D>(Texture + "_Glow").Value, rotation, scale);

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 44;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(0, 25, 0, 0);
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Item44;
            Item.consumable = false;
        }
        public override void GrabRange(Player player, ref int grabRange)
        {
            grabRange += 100;
        }
        public override bool AltFunctionUse(Player player) => true;
        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
                Item.UseSound = CustomSounds.ShootChange;
            else
                Item.UseSound = SoundID.Item44;

            return player.altFunctionUse == 2 || (!SoullessSub.IsAnySoullessSubActive() && !Main.dayTime && !NPC.AnyNPCs(NPCType<OmegaCleaver>()) && !NPC.AnyNPCs(NPCType<Wielder>()) && !NPC.AnyNPCs(NPCType<Gigapora>()) && !NPC.AnyNPCs(NPCType<Porakone>()) && !NPC.AnyNPCs(NPCType<OO>()) && !NPC.AnyNPCs(NPCType<OS>()) && !NPC.AnyNPCs(NPCType<OS_Start>()) && !NPC.AnyNPCs(NPCType<OS_GirusTalk>()));
        }
        private int Choice;
        public int CallCount;
        public override bool? UseItem(Player player)
        {
            //RedeBossDowned.omega4Death = 1;
            //RedeBossDowned.downedOmega4 = false;

            int limit = -1;
            if (NPC.downedPlantBoss)
                limit = 0;
            if (NPC.downedGolemBoss)
                limit = 1;
            if (NPC.downedMoonlord && RedeWorld.keycardGiven)
                limit = 2;
            if (RedeBossDowned.downedNebuleus && RedeWorld.omegaTransmitReady[3])
                limit = 3;
            if (RedeBossDowned.downedOmega4)
                limit = 4;

            if (player.altFunctionUse == 2)
            {
                Choice++;
                if (Choice >= limit + 1)
                    Choice = 0;

                switch (Choice)
                {
                    case 0:
                        if (limit == -1)
                            CombatText.NewText(player.getRect(), Color.Red, Language.GetTextValue("Mods.Redemption.Items.OmegaTransmitter.Nothing"), true, false);
                        else if (limit == 0)
                            CombatText.NewText(player.getRect(), Color.Red, Language.GetTextValue("Mods.Redemption.Items.OmegaTransmitter.NoOther"), true, false);
                        else
                            CombatText.NewText(player.getRect(), Color.Red, Language.GetTextValue("Mods.Redemption.Items.OmegaTransmitter.First"), true, false);
                        break;
                    case 1:
                        CombatText.NewText(player.getRect(), Color.Red, Language.GetTextValue("Mods.Redemption.Items.OmegaTransmitter.Second"), true, false);
                        break;
                    case 2:
                        CombatText.NewText(player.getRect(), Color.Red, Language.GetTextValue("Mods.Redemption.Items.OmegaTransmitter.Third"), true, false);
                        break;
                    case 3:
                        CombatText.NewText(player.getRect(), Color.Red, Language.GetTextValue("Mods.Redemption.Items.OmegaTransmitter.Fourth"), true, false);
                        break;
                    case 4:
                        CombatText.NewText(player.getRect(), Color.Red, Language.GetTextValue("Mods.Redemption.Items.OmegaTransmitter.Fourth2"), true, false);
                        break;
                }
            }
            else
            {
                switch (Choice)
                {
                    case 0:
                        if (limit == -1)
                            CombatText.NewText(player.getRect(), Color.Red, Language.GetTextValue("Mods.Redemption.Items.OmegaTransmitter.Nothing"), true, false);
                        else
                        {
                            if (player.whoAmI == Main.myPlayer)
                            {
                                SoundEngine.PlaySound(SoundID.Roar, player.position);

                                int type2 = NPCType<Wielder>();

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                    NPC.NewNPC(new EntitySource_BossSpawn(player), (int)player.position.X + 200, (int)player.position.Y + 500, type2);
                                else
                                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type2);
                            }
                        }
                        break;
                    case 1:
                        if (player.whoAmI == Main.myPlayer)
                        {
                            SoundEngine.PlaySound(SoundID.Roar, player.position);

                            int type2 = NPCType<Porakone>();

                            if (Main.netMode != NetmodeID.MultiplayerClient)
                                NPC.NewNPC(new EntitySource_BossSpawn(player), (int)player.position.X + 200, (int)player.position.Y - 500, type2);
                            else
                                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type2);
                        }
                        break;
                    case 2:
                        SoundEngine.PlaySound(SoundID.Roar, player.position);

                        int type = NPCType<OO>();

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            NPC.NewNPC(new EntitySource_BossSpawn(player), (int)player.position.X + 350, (int)player.position.Y - 800, type);
                        else
                            NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
                        break;
                    case 3:
                        if (RedeBossDowned.omega4Death >= 4 && RedeBossDowned.omega4Checkpoint < 1)
                            RedeBossDowned.omega4Checkpoint = 1;

                        if (RedeBossDowned.omega4Death <= 0 || RedeBossDowned.omega4Death >= 4)
                            type = NPCType<OS_Start>();
                        else
                            type = NPCType<OS>();

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            NPC.NewNPC(new EntitySource_BossSpawn(player), (int)player.position.X - 200, (int)player.position.Y - 80, type);
                        else
                            NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
                        break;
                    case 4:
                        RedeBossDowned.omega4Checkpoint = 0;
                        if (RedeBossDowned.omega4Death <= 0 || RedeBossDowned.omega4Death >= 4)
                            type = NPCType<OS_Start>();
                        else
                            type = NPCType<OS>();

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            NPC.NewNPC(new EntitySource_BossSpawn(player), (int)player.position.X - 200, (int)player.position.Y - 80, type);
                        else
                            NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
                        break;
                }
            }
            return true;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            string omegaType = "";
            switch (Choice)
            {
                case 0:
                    if (!NPC.downedPlantBoss)
                        omegaType = Language.GetTextValue("Mods.Redemption.Items.OmegaTransmitter.TooltipNone");
                    else
                        omegaType = Language.GetTextValue("Mods.Redemption.Items.OmegaTransmitter.TooltipFirst");
                    break;
                case 1:
                    omegaType = Language.GetTextValue("Mods.Redemption.Items.OmegaTransmitter.TooltipSecond");
                    break;
                case 2:
                    omegaType = Language.GetTextValue("Mods.Redemption.Items.OmegaTransmitter.TooltipThird");
                    break;
                case 3:
                    omegaType = Language.GetTextValue("Mods.Redemption.Items.OmegaTransmitter.TooltipFourth");
                    break;
                case 4:
                    omegaType = Language.GetTextValue("Mods.Redemption.Items.OmegaTransmitter.TooltipFourth2");
                    break;
            }
            TooltipLine line = new(Mod, "OmegaName", omegaType)
            {
                OverrideColor = Color.Red,
            };
            tooltips.Add(line);
        }
        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            bool glowing = false;
            if (NPC.downedPlantBoss && !RedeBossDowned.downedOmega1)
                glowing = true;
            if (NPC.downedGolemBoss && !RedeBossDowned.downedOmega2)
                glowing = true;
            if (NPC.downedMoonlord && RedeWorld.keycardGiven && !RedeBossDowned.downedOmega3)
                glowing = true;
            if (RedeBossDowned.downedNebuleus && RedeWorld.omegaTransmitReady[3])
                glowing = true;
            if (glowing)
            {
                Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteGlow").Value;
                BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, scale, scale * 0.8f, scale);
                Color color = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.Red, Color.DarkRed, Color.Red);
                Vector2 origin2 = new(glow.Width / 2, glow.Height / 2);

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.UIScaleMatrix);

                spriteBatch.Draw(glow, position, new Rectangle(0, 0, glow.Width, glow.Height), color * 0.7f, 0, origin2, scale * 0.8f, SpriteEffects.None, 0f);

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.UIScaleMatrix);
            }
            return true;
        }
        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            bool glowing = false;
            if (NPC.downedPlantBoss && !RedeBossDowned.downedOmega1)
                glowing = true;
            if (NPC.downedGolemBoss && !RedeBossDowned.downedOmega2)
                glowing = true;
            if (NPC.downedMoonlord && RedeWorld.keycardGiven && !RedeBossDowned.downedOmega3)
                glowing = true;
            if (glowing)
            {
                Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteGlow").Value;
                BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, scale, scale * 0.8f, scale);
                Color color = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.Red, Color.DarkRed, Color.Red);
                Vector2 origin = new(glow.Width / 2, glow.Height / 2);

                spriteBatch.End();
                spriteBatch.BeginAdditive();

                spriteBatch.Draw(glow, Item.Center - Main.screenPosition, new Rectangle(0, 0, glow.Width, glow.Height), color * 0.7f, rotation, origin, scale * 0.8f, SpriteEffects.None, 0f);

                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            return true;
        }
    }
}