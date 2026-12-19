using Redemption.Buffs.Mounts;
using Redemption.Dusts;
using Redemption.Rarities;
using ReLogic.Utilities;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    public class GroundcherrySeeds : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 18;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = RarityType<KingdomRarity>();
            Item.UseSound = SoundID.Item79;
            Item.noMelee = true;
            Item.mountType = MountType<GroundcherrySeeds_Bird>();
        }
    }
    public class GroundcherrySeeds_Bird : ModMount
    {
        public override void SetStaticDefaults()
        {
            MountData.spawnDust = DustType<ChickenFeatherDust8>();
            MountData.buff = BuffType<BeetleBirdMountBuff>();
            MountData.heightBoost = 26;
            MountData.fallDamage = 0f;
            MountData.runSpeed = 20f;
            MountData.dashSpeed = 20f;
            MountData.flightTimeMax = 60;
            MountData.fatigueMax = 60;
            MountData.jumpHeight = 20;
            MountData.acceleration = 0.8f;
            MountData.jumpSpeed = 8f;
            MountData.blockExtraJumps = false;
            MountData.totalFrames = 16;
            MountData.usesHover = false;
            int[] array = new int[MountData.totalFrames];
            for (int l = 0; l < array.Length; l++)
            {
                array[l] = 26;
                if (l is 5 or 9)
                    array[l] += 2;
                if (l is 7 or 11)
                    array[l] -= 2;
            }
            MountData.playerYOffsets = array;
            MountData.xOffset = 8;
            MountData.bodyFrame = 3;
            MountData.yOffset = 2;
            MountData.playerHeadOffset = 28;
            MountData.standingFrameCount = 1;
            MountData.standingFrameDelay = 5;
            MountData.standingFrameStart = 0;
            MountData.runningFrameCount = 8;
            MountData.runningFrameDelay = 10;
            MountData.runningFrameStart = 4;
            MountData.flyingFrameCount = 4;
            MountData.flyingFrameDelay = 5;
            MountData.flyingFrameStart = 12;
            MountData.inAirFrameCount = 4;
            MountData.inAirFrameDelay = 5;
            MountData.inAirFrameStart = 12;
            MountData.idleFrameCount = 1;
            MountData.idleFrameDelay = 5;
            MountData.idleFrameStart = 0;
            MountData.idleFrameLoop = true;
            MountData.swimFrameCount = MountData.inAirFrameCount;
            MountData.swimFrameDelay = MountData.inAirFrameDelay;
            MountData.swimFrameStart = MountData.inAirFrameStart;
            if (Main.netMode != NetmodeID.Server)
            {
                MountData.textureWidth = MountData.backTexture.Width();
                MountData.textureHeight = MountData.backTexture.Height();
            }
        }
        private SlotId loop;
        private ActiveSound sound;
        public override void UpdateEffects(Player player)
        {
            if (player.velocity.X != 0 && player.velocity.Y == 0)
            {
                if (sound == null && !Main.dedServ)
                    loop = SoundEngine.PlaySound(CustomSounds.RunLoop.WithVolumeScale(0.5f), player.position);
            }
            else
            {
                if (sound != null)
                {
                    sound.Volume = 0;
                    sound.Stop();
                    loop = SlotId.Invalid;
                }
            }
            if (player.velocity.Y != 0)
            {
                MountData.abilityDuration++;
                if (MountData.abilityDuration % 20 == 0)
                    SoundEngine.PlaySound(SoundID.Item32, player.position);
            }

            SoundEngine.TryGetActiveSound(loop, out sound);
            if (sound != null)
            {
                sound.Volume = Math.Abs(player.velocity.X) / 24f;
                sound.Volume = MathHelper.Clamp(sound.Volume, 0, 1);
                sound.Pitch = (Math.Abs(player.velocity.X) / 24f) - 0.5f;
                sound.Pitch = MathHelper.Clamp(sound.Pitch, -0.5f, 1f);
                sound.Position = player.position;
            }

            if (player.velocity.Y > 0)
                player.gravity *= .6f;
        }
        public override void Dismount(Player player, ref bool skipDust)
        {
            if (sound != null)
            {
                sound.Stop();
                loop = SlotId.Invalid;
            }
        }
    }
}