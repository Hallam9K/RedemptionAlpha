using Redemption.Globals.UI;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.UI.ChatUI
{
    // Server side dialogue updater
    public class ChatUISystem : ModSystem
    {
        public override void Load()
        {
            if (Main.dedServ)
                ChatUI.Dialogue = new();
        }
        public override void Unload()
        {
            ChatUI.Dialogue = null;
        }

        public override void PreUpdateEntities()
        {
            if (Main.dedServ && UISystem.IsActive<ChatUI>() && ChatUI.Dialogue.Count > 0)
            {
                for (int i = 0; i < ChatUI.Dialogue.Count; i++)
                {
                    IDialogue dialogue = ChatUI.Dialogue[i];
                    dialogue.Update(Main.gameTimeCache);
                }
            }
        }
    }
}
