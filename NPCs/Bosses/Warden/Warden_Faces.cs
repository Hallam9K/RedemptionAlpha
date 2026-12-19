using Redemption.Globals;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Warden
{
    public class Warden_Faces : ModNPC
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Mask");
            Main.npcFrameCount[NPC.type] = 5;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 18;
            NPC.height = 24;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.aiStyle = -1;
            NPC.lifeMax = 1;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0;
            NPC.noTileCollide = true;
            NPC.alpha = 255;
            NPC.npcSlots = 0;
        }
        public override bool CheckActive() => false;
        public override void ModifyTypeName(ref string typeName)
        {
            typeName = NPC.ai[1] switch
            {
                1 => Language.GetTextValue("Mods.Redemption.NPCs.Warden_Faces.MaskName1"),
                2 => Language.GetTextValue("Mods.Redemption.NPCs.Warden_Faces.MaskName2"),
                3 => Language.GetTextValue("Mods.Redemption.NPCs.Warden_Faces.MaskName3"),
                4 => Language.GetTextValue("Mods.Redemption.NPCs.Warden_Faces.MaskName4"),
                _ => Lang.GetNPCNameValue(Type),
            };
        }
        public override void AI()
        {
            NPC host = Main.npc[(int)NPC.ai[0]];
            Vector2 MainFace = new(host.spriteDirection == 1 ? host.Center.X + 10 : host.Center.X - 10, host.Center.Y - 36);
            Vector2 MainFace2 = new(host.spriteDirection == 1 ? 10 : -10, -36);
            NPC.spriteDirection = host.spriteDirection;
            if (!host.active || (host.type != NPCType<Warden>() && host.type != NPCType<Warden_Echo>()) || (host.ai[0] is 4 && host.ai[1] >= 110))
            {
                for (int i = 0; i < 10; i++)
                {
                    Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.AncientLight, 0f, 0f, 100, default, 2);
                    dust.velocity = -NPC.DirectionTo(dust.position);
                }
                NPC.active = false;
                return;
            }
            switch (NPC.ai[1])
            {
                default:
                    NPC.frame.Y = 0;
                    if (host.ai[3] == 0)
                    {
                        NPC.Center = MainFace;
                        NPC.alpha = 255;
                    }
                    else
                    {
                        if (host.alpha >= 255)
                            NPC.Center = MainFace + new Vector2(-30, -20);
                        if (host.ai[0] is 3)
                        {
                            NPC.ShowNameOnHover = false;
                            NPC.alpha = 255;
                            return;
                        }
                        NPC.Move(Main.npc[(int)NPC.ai[0]].Center + MainFace2 + new Vector2(-30, -20), 8, 20);
                        NPC.alpha = host.alpha;
                    }
                    break;
                case 1:
                    NPC.frame.Y = 26;
                    if (host.ai[3] == 1)
                    {
                        NPC.Center = MainFace;
                        NPC.alpha = 255;
                    }
                    else
                    {
                        if (host.alpha >= 255)
                            NPC.Center = MainFace + new Vector2(30, 20);
                        if (host.ai[0] is 3)
                        {
                            NPC.ShowNameOnHover = false;
                            NPC.alpha = 255;
                            return;
                        }
                        NPC.Move(Main.npc[(int)NPC.ai[0]].Center + MainFace2 + new Vector2(30, 20), 8, 20);
                        NPC.alpha = host.alpha;
                    }
                    break;
                case 2:
                    NPC.frame.Y = 26 * 2;
                    if (host.ai[3] == 2)
                    {
                        NPC.Center = MainFace;
                        NPC.alpha = 255;
                    }
                    else
                    {
                        if (host.alpha >= 255)
                            NPC.Center = MainFace + new Vector2(-20, 30);
                        if (host.ai[0] is 3)
                        {
                            NPC.ShowNameOnHover = false;
                            NPC.alpha = 255;
                            return;
                        }
                        NPC.Move(Main.npc[(int)NPC.ai[0]].Center + MainFace2 + new Vector2(-20, 30), 8, 20);
                        NPC.alpha = host.alpha;
                    }
                    break;
                case 3:
                    NPC.frame.Y = 26 * 3;
                    if (host.ai[3] == 3)
                    {
                        NPC.Center = MainFace;
                        NPC.alpha = 255;
                    }
                    else
                    {
                        if (host.alpha >= 255)
                            NPC.Center = MainFace + new Vector2(30, -20);
                        if (host.ai[0] is 3)
                        {
                            NPC.ShowNameOnHover = false;
                            NPC.alpha = 255;
                            return;
                        }
                        NPC.Move(Main.npc[(int)NPC.ai[0]].Center + MainFace2 + new Vector2(30, -20), 8, 20);
                        NPC.alpha = host.alpha;
                    }
                    break;
                case 4:
                    NPC.frame.Y = 26 * 4;
                    if (host.ai[3] == 4)
                    {
                        NPC.Center = MainFace;
                        NPC.alpha = 255;
                    }
                    else
                    {
                        if (host.alpha >= 255)
                            NPC.Center = MainFace + new Vector2(10, -40);
                        if (host.ai[0] is 3)
                        {
                            NPC.ShowNameOnHover = false;
                            NPC.alpha = 255;
                            return;
                        }
                        NPC.Move(Main.npc[(int)NPC.ai[0]].Center + MainFace2 + new Vector2(10, -40), 8, 20);
                        NPC.alpha = host.alpha;
                    }
                    break;
            }
        }
    }
}