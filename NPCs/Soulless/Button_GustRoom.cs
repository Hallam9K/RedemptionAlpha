using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Globals;
using Redemption.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless
{
    public class Button_GustRoom : ModNPC
    {
        public override string Texture => "Redemption/NPCs/Soulless/ShadestoneLift_Button";
        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 12;
            NPC.lifeMax = 1000;
            NPC.immortal = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0;
            NPC.aiStyle = -1;
            NPC.ShowNameOnHover = false;
        }
        public override bool CheckActive() => false;
        public float buttonY = 4;
        public bool buttonPressed;
        public override void AI()
        {
            if (SoullessArea.soullessBools[6])
                NPC.active = false;
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (!player.active || player.dead || buttonPressed || buttonY < 4)
                    continue;

                if (!player.Hitbox.Intersects(NPC.Hitbox))
                    continue;

                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Switch1, NPC.position);
                buttonPressed = true;
                NPC.netUpdate = true;
                if (CheckButtons())
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        SoullessArea.soullessBools[6] = true;
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendData(MessageID.WorldData);
                    }
                }
            }
            if (buttonPressed)
            {
                buttonY -= 0.2f;
                if (NPC.ai[0] % 60 == 0)
                {
                    if (CheckButtons())
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            SoullessArea.soullessBools[6] = true;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.WorldData);
                        }
                    }
                }
            }
            else
            {
                RedeParticleManager.CreateGlowParticle(NPC.Center - new Vector2(0, 50), new Vector2(0, -1), .4f, Color.White, 30, fadeAdd: 0.05f);
                buttonY += 0.2f;
            }

            buttonY = MathHelper.Clamp(buttonY, -4, 4);
        }
        private bool CheckButtons()
        {
            bool allPressed = true;
            for (int p = 0; p < Main.maxNPCs; p++)
            {
                NPC npc = Main.npc[p];
                if (!npc.active || npc.whoAmI == NPC.whoAmI || npc.type != Type)
                    continue;

                if (npc.ModNPC is Button_GustRoom button && !button.buttonPressed)
                    allPressed = false;
            }
            return allPressed;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[NPC.type].Value;
            Texture2D button = Request<Texture2D>(Texture).Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Main.EntitySpriteDraw(button, NPC.Center - new Vector2(0, buttonY) - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation, drawOrigin, NPC.scale, 0, 0);
            return false;
        }
    }
}