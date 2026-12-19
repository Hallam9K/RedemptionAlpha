using Redemption.Globals;
using Redemption.Globals.NPCs;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Templar.Eymen
{
    [AutoloadBossHead]
    public class Eymen_Spirit : Eymen
    {
        public override string Texture => "Redemption/NPCs/Templar/Eymen/Eymen";
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;

            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;

            NPCID.Sets.DangerDetectRange[Type] = 200;
            NPCID.Sets.TrailCacheLength[NPC.type] = 6;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Hide = true
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            NPCSets.UsesGuardPoints[Type] = true;
            ElementID.NPCHoly[Type] = true;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.BossBar = GetInstance<EymenHealthBar>();
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossEymen");
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) { }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 30; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.GoldFlame, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f, Scale: 4);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.GoldFlame);
        }

        public override bool CheckDead() => true;

        public override Color? GetAlpha(Color drawColor)
        {
            return new Color(1, 1, 0.5f, 0) * NPC.Opacity;
        }
    }
}