using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom.ChurchAutomaton
{
    public class GroundShockRenderer : ModSystem
    {
        private readonly HashSet<Action> queuedAction = new();
        public override void Load()
        {
            if (Main.dedServ)
                return;

            On_Main.DoDraw_Tiles_Solid += DrawBeforeSolidTiles;
        }
        public override void Unload()
        {
            if (Main.dedServ)
                return;

            On_Main.DoDraw_Tiles_Solid -= DrawBeforeSolidTiles;
        }
        public void QueueDrawAction(Action action)
        {
            if (Main.dedServ)
                return;

            queuedAction.Add(action);
        }

        private void DrawBeforeSolidTiles(On_Main.orig_DoDraw_Tiles_Solid orig, Main self)
        {
            if (queuedAction.Count > 0)
                DrawQueuedProjectiles();

            orig(self);
            queuedAction.Clear();
        }

        private void DrawQueuedProjectiles()
        {
            Main.spriteBatch.BeginDefault();
            foreach (Action action in queuedAction)
            {
                action.Invoke();
            }
            Main.spriteBatch.End();
        }
    }
}