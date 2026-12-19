using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Globals;
using Redemption.Tiles.Tiles;
using Redemption.UI;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bastion.Sewers
{
    public class DemonSeal : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 40;
            NPC.height = 48;
            NPC.lifeMax = 40000;
            NPC.knockBackResist = 0;
            NPC.aiStyle = -1;
            NPC.HitSound = CustomSounds.BrickHit;
            NPC.DeathSound = SoundID.NPCDeath43;
            NPC.ShowNameOnHover = false;
        }
        public override bool CheckActive() => false;
        public override void AI()
        {
            NPC.velocity *= 0;
            Lighting.AddLight(NPC.Center, 1f, .7f, .4f);

            if (NPC.ai[0] == 0 && NPC.life <= NPC.lifeMax * .5f)
            {
                SpawnWitness();
                NPC.ai[0] = 1;
                NPC.netUpdate = true;
            }
            if (NPC.AnyNPCs(NPCType<CinderWitness>()))
                NPC.immortal = true;
            else
                NPC.immortal = false;
        }
        void SpawnWitness()
        {
            RedeDraw.SpawnExplosion(NPC.Center - new Vector2(0, 150), Color.Orange, DustID.Torch, 0, dustAmount: 5, scale: 2, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());
            RedeDraw.SpawnExplosion(NPC.Center - new Vector2(0, 150), Color.Yellow, DustID.Torch, 0, dustAmount: 5, scale: 1, tex: "Redemption/Textures/WhiteGlow", rot: RedeHelper.RandomRotation());
            RedeDraw.SpawnExplosion(NPC.Center - new Vector2(0, 150), Color.Orange, DustID.Torch, 0, dustAmount: 5, scale: 2, tex: "Redemption/Textures/WhiteGlow", rot: RedeHelper.RandomRotation());

            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y - 150, NPCType<CinderWitness>());
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode != NetmodeID.Server)
                {
                    for (int i = 0; i < 4; i++)
                        Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/DemonSealGore" + (i + 1)).Type, 1);
                }

                for (int x = 0; x < 2; x++)
                {
                    for (int y = 0; y < 7; y++)
                    {
                        Point tilePoint = new(236 + 100 + x, 129 + 80 + y);
                        Tile tile = Framing.GetTileSafely(tilePoint);
                        if (tile.TileType == TileType<ShinkiteBrickTile>())
                        {
                            Vector2 tileWorld = tilePoint.ToWorldCoordinates();
                            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
                            {
                                PositionInWorld = tileWorld,
                                MovementVector = Vector2.Zero
                            });
                        }
                    }
                }
            }
        }

        Asset<Texture2D> barrier;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[NPC.type];
            barrier ??= Request<Texture2D>(Texture + "_Barrier");
            Vector2 origin = texture.Size() / 2;

            Main.EntitySpriteDraw(texture.Value, NPC.Center - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation, origin, NPC.scale, 0, 0);

            Main.EntitySpriteDraw(barrier.Value, new Vector2(235 + 100, 132 + 80).ToWorldCoordinates() - screenPos, null, NPC.GetAlpha(RedeColor.COLOR_WHITEFADE3.WithAlpha(0f)), NPC.rotation, barrier.Size() / 2, NPC.scale, 0, 0);
            return false;
        }
    }
}