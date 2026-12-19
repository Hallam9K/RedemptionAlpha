using BetterDialogue.UI;
using Redemption.UI.Dialect;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;

namespace Redemption.NPCs
{
    public abstract class HangingButtonBase : ChatButton
    {
        public abstract int YOffset { get; }
        public abstract int NPCType { get; }
        public virtual bool RightSide => false;
        public virtual bool ActiveRequirements(NPC npc) => true;
        public virtual bool RevealRequirements(NPC npc) => true;
        public virtual bool DisableText(NPC npc) => false;

        public override double Priority => 200.0;
        public override void ModifyPosition(NPC npc, Player player, ref Vector2 position)
        {
            RedeGlobalButton.HangingButtonPosition(this, npc, player, ref position, YOffset, RightSide);
        }
        public override bool IsActive(NPC npc, Player player) => npc.type == NPCType && ActiveRequirements(npc);

        public virtual string NewText(NPC npc, Player player) => "";
        public override string Text(NPC npc, Player player)
        {
            return RevealRequirements(npc) ? (DisableText(npc) ? "..." : NewText(npc, player)) : "???";
        }
        public virtual Color? NewColor(NPC npc, Player player) => null;
        public override Color? OverrideColor(NPC npc, Player player)
        {
            return !RevealRequirements(npc) || DisableText(npc) ? Color.Gray : NewColor(npc, player);
        }
        public virtual void NewOnClick(NPC npc, Player player) { }
        public override void OnClick(NPC npc, Player player)
        {
            if (!RevealRequirements(npc) || DisableText(npc))
                return;

            NewOnClick(npc, player);
        }
    }
    public abstract class TalkButtonBase : ChatButton
    {
        protected abstract int YOffset { get; }
        protected abstract bool LeftSide { get; }
        protected abstract string DialogueType(NPC npc);
        protected abstract bool VisibleRequirement(NPC npc);
        protected virtual bool ActiveRequirement(NPC npc) => true;
        protected abstract int NPCType { get; }

        public override double Priority => NotInHangingButton ? ChangePriority : 200.0;
        public override void ModifyPosition(NPC npc, Player player, ref Vector2 position)
        {
            if (NotInHangingButton)
                return;
            int textLength = (int)FontAssets.MouseText.Value.MeasureString(ChatButtonLoader.GetText(this, npc, player)).X;
            position.X = (Main.screenWidth / 2) - 150 - (textLength / 2) + (LeftSide ? 0 : 300);
            position.Y += 56 + (46 * YOffset);
        }
        public override string Text(NPC npc, Player player) => VisibleRequirement(npc) ? Language.GetTextValue("Mods.Redemption.DialogueBox." + DialogueType(npc)) : "???";
        public override bool IsActive(NPC npc, Player player) => npc.type == NPCType && (!TalkButtonActive || RedeGlobalButton.talkActive) && ActiveRequirement(npc);

        public override Color? OverrideColor(NPC npc, Player player) => VisibleRequirement(npc) ? SafeOverrideColor : Color.Gray;
        public override void OnClick(NPC npc, Player player)
        {
            if (!VisibleRequirement(npc) || DisableOnClick)
                return;
            OnSafeClick(npc, player);
            SoundEngine.PlaySound(SoundID.Chat);
            Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue." + DialogueType(npc));
            PostClick();
        }
        public virtual void OnSafeClick(NPC npc, Player player) { }
        public virtual void PostClick() { }
        public virtual Color? SafeOverrideColor => null;
        public virtual bool DisableOnClick => false;
        public virtual bool NotInHangingButton => false;
        public virtual double ChangePriority => 10.0;
        public virtual bool TalkButtonActive => true;
    }
}