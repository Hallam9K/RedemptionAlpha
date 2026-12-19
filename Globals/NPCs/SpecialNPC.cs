using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Globals.NPCs
{
    public class SpecialNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public bool Spirit;
        public bool InfernalSpirit;
        public int TombGuardID;
        public override bool PreAI(NPC npc)
        {
            if (InfernalSpirit || Spirit)
            {
                if (npc.DespawnHandler(1, 20) && Main.netMode != NetmodeID.MultiplayerClient)
                    npc.StrikeInstantKill();
                if (npc.noGravity)
                {
                    npc.noTileCollide = true;

                    float overlapVelocity = 0.1f;
                    for (int i = 0; i < Main.maxNPCs; i++)
                    {
                        NPC other = Main.npc[i];

                        if (i != npc.whoAmI && other.active && other.type == npc.type && Math.Abs(npc.position.X - other.position.X) + Math.Abs(npc.position.Y - other.position.Y) < npc.width)
                        {
                            if (npc.position.X < other.position.X)
                                npc.velocity.X -= overlapVelocity;
                            else
                                npc.velocity.X += overlapVelocity;

                            if (npc.position.Y < other.position.Y)
                                npc.velocity.Y -= overlapVelocity;
                            else
                                npc.velocity.Y += overlapVelocity;
                        }
                    }
                }
                return true;
            }
            return base.PreAI(npc);
        }
        public override void HitEffect(NPC npc, NPC.HitInfo hit)
        {
            if (npc.life <= 0)
            {
                if (Spirit)
                {
                    for (int v = 0; v < 20; v++)
                    {
                        int dust = Dust.NewDust(npc.position, npc.width, npc.height, DustID.DungeonSpirit, 0, 0, 0, default, 1.5f);
                        Main.dust[dust].noGravity = true;
                    }
                }
                if (InfernalSpirit)
                {
                    for (int v = 0; v < 20; v++)
                    {
                        int dust = Dust.NewDust(npc.position, npc.width, npc.height, DustID.InfernoFork, 0, 0, 0, default, 1.5f);
                        Main.dust[dust].noGravity = true;
                    }
                }
            }
        }
        public override bool PreKill(NPC npc)
        {
            return !InfernalSpirit && !Spirit;
        }
        public override Color? GetAlpha(NPC npc, Color drawColor)
        {
            if (InfernalSpirit || Spirit)
                return Color.White * npc.Opacity;
            return base.GetAlpha(npc, drawColor);
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (Spirit)
            {
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.WispDye);
                spriteBatch.End();
                spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }
            if (InfernalSpirit)
            {
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.InfernalWispDye);
                spriteBatch.End();
                spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (InfernalSpirit || Spirit)
            {
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
        }
    }
}