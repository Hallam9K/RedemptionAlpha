using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Placeable.Furniture.Kingdom;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Furniture.Kingdom
{
    [LegacyName("AncientSpearTrap")]
    public class AncientSpearTrapTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            TileID.Sets.DrawsWalls[Type] = true;

            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileFrameImportant[Type] = true;
            DustType = DustType<SlateDust>();
            RegisterItemDrop(ItemType<AncientSpearTrap>());
            MinPick = 350;
            MineResist = 18f;
            HitSound = SoundID.Tink;
            AddMapEntry(new Color(81, 71, 79));
        }
        public override bool IsTileDangerous(int i, int j, Player player) => true;
        public override void PlaceInWorld(int i, int j, Item item)
        {
            int style = Main.LocalPlayer.HeldItem.placeStyle;
            Tile tile = Main.tile[i, j];
            tile.TileFrameY = (short)(style * 18);
            if (Main.LocalPlayer.direction == 1)
                tile.TileFrameX += 18;
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendTileSquare(-1, Player.tileTargetX, Player.tileTargetY, 1, TileChangeType.None);
        }

        static readonly int[] frameXCycle = { 2, 3, 1, 0 };
        public override bool Slope(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            int nextFrameX = frameXCycle[tile.TileFrameX / 18];
            tile.TileFrameX = (short)(nextFrameX * 18);
            WorldGen.KillTile(i, j, true);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendTileSquare(-1, Player.tileTargetX, Player.tileTargetY, 1, TileChangeType.None);
            return false;
        }

        public override void HitWire(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            Vector2 spawnPosition;
            // This logic here corresponds to the orientation of the sprites in the spritesheet, change it if your tile is different in design.
            int horizontalDirection = (tile.TileFrameX == 0) ? -1 : ((tile.TileFrameX == 18) ? 1 : 0);
            int verticalDirection = (tile.TileFrameX < 36) ? 0 : ((tile.TileFrameX < 54) ? -1 : 1);
            // Wiring.CheckMech checks if the wiring cooldown has been reached. Put a longer number here for less frequent projectile spawns. 200 is the dart/flame cooldown. Spear is 90, spiky ball is 300
            if (Wiring.CheckMech(i, j, 60))
            {
                spawnPosition = new Vector2(i * 16 + 8 + 0 * horizontalDirection, j * 16 + 9 + 0 * verticalDirection); // The extra numbers here help center the projectile spawn position if you need to.

                // In reality you should be spawning projectiles that are both hostile and friendly to do damage to both players and NPC.
                // Make sure to change velocity, projectile, damage, and knockback.
                Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), spawnPosition, new Vector2(horizontalDirection, verticalDirection) * 16f, ProjectileType<AncientSpear_Tip>(), NPCHelper.HostileProjDamage(200), 4, Main.myPlayer);
            }
        }
    }
    public class AncientSpear_Tip : ModProjectile
    {
        private static Asset<Texture2D> chainTexture;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            chainTexture = Request<Texture2D>("Redemption/Tiles/Furniture/Kingdom/AncientSpear_Body");
        }
        public override void Unload()
        {
            chainTexture = null;
        }

        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Ancient Spear");
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 2400;
            ProjectileID.Sets.DontAttachHideToAlpha[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 300;
            Projectile.hide = true;
            Projectile.trap = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override void AI()
        {
            if (Projectile.localAI[1] == 0)
            {
                OriginCenter = Projectile.Center;
                Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
                Projectile.localAI[1] = 1;
            }
            if (Projectile.timeLeft < 200 && Projectile.localAI[0] == 0)
            {
                Projectile.velocity = -Projectile.velocity;
                Projectile.localAI[0]++;
            }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.localAI[0] == 0)
            {
                Projectile.velocity = -Projectile.oldVelocity;
                Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
                SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
                Projectile.localAI[0]++;
                return false;
            }
            return true;
        }
        private Vector2 OriginCenter;
        public override bool PreDrawExtras()
        {
            Vector2 handleCenter = OriginCenter;
            Vector2 center = Projectile.Center;
            Vector2 directionToHandle = handleCenter - Projectile.Center;
            float chainRotation = directionToHandle.ToRotation() - MathHelper.PiOver2;
            float distanceToHandle = directionToHandle.Length();

            while (distanceToHandle > 20f && !float.IsNaN(distanceToHandle))
            {
                directionToHandle /= distanceToHandle;
                directionToHandle *= chainTexture.Height();

                center += directionToHandle;
                directionToHandle = handleCenter - center;
                distanceToHandle = directionToHandle.Length();

                Color drawColor = Lighting.GetColor((int)center.X / 16, (int)(center.Y / 16));

                //Draw chain
                Main.EntitySpriteDraw(chainTexture.Value, center - Main.screenPosition,
                    chainTexture.Value.Bounds, drawColor, chainRotation,
                    chainTexture.Size() * 0.5f, 1f, SpriteEffects.None, 0);
            }
            return false;
        }
    }
}