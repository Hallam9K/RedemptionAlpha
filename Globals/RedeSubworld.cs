using Redemption.UI.LoadingScreens;
using SubworldLibrary;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Map;

namespace Redemption.Globals
{
    public enum MapColorType
    {
        SkyUpper,
        SkyLower,
        UndergroundUpper,
        UndergroundLower,
        CavernUpper,
        CavernLower,
        Underworld
    }
    public abstract partial class RedeSubworld : Subworld
    {
        private void ApplyMapTileBackgroundColor()
        {
            defaultColorLookup ??= MapHelper.colorLookup;

            if (MapColors is not null)
            {
                if (subworldMapTileColorLookup is null)
                {
                    subworldMapTileColorLookup = new Color[defaultColorLookup.Length];
                    Array.Copy(defaultColorLookup, subworldMapTileColorLookup, defaultColorLookup.Length);

                    ushort skyPosition = MapHelper.skyPosition;
                    ushort dirtPosition = MapHelper.dirtPosition;
                    ushort rockPosition = MapHelper.rockPosition;
                    ushort hellPosition = MapHelper.hellPosition;

                    for (int i = 0; i < 255; i++)
                    {
                        subworldMapTileColorLookup[skyPosition + i] = Color.Lerp(MapColors[MapColorType.SkyUpper], MapColors[MapColorType.SkyLower], i / 255f);
                        subworldMapTileColorLookup[dirtPosition + i] = Color.Lerp(MapColors[MapColorType.UndergroundUpper], MapColors[MapColorType.UndergroundLower], i / 255f);
                        subworldMapTileColorLookup[rockPosition + i] = Color.Lerp(MapColors[MapColorType.CavernUpper], MapColors[MapColorType.CavernLower], i / 255f);
                    }

                    subworldMapTileColorLookup[hellPosition] = MapColors[MapColorType.Underworld];
                }

                MapHelper.colorLookup = subworldMapTileColorLookup;
            }
        }

        private static void RestoreMapTileBackgroundColor()
        {
            if (defaultColorLookup is not null)
                MapHelper.colorLookup = defaultColorLookup;
        }

        public virtual void SetDefaults() { }

        /// <summary> Pre Update logic for this subworld. Not called on multiplayer clients </summary>
        public virtual void PreUpdateWorld() { }

        /// <summary> Post Update logic for this subworld. Not called on multiplayer clients </summary>
        public virtual void PostUpdateWorld() { }

        /// <summary> Modifiy color of the skies (applied to background, tiles, etc.) </summary>
        public virtual void ModifyColorOfTheSkies(ref Color colorOfTheSkies) { }

        /// <summary> Called when entering a subworld. </summary>
        public virtual void OnEnterWorld() { }

        /// <summary> Called when exiting a subworld. </summary>
        public virtual void OnExitWorld() { }

        /// <summary> The map background color for each depth layer (Surface, Underground, Cavern, Underworld) </summary>
        public virtual Dictionary<MapColorType, Color> MapColors { get; } = null;
        private Color[] subworldMapTileColorLookup = null;
        private static Color[] defaultColorLookup = null;

        /// <summary> The loading screen. Assign new instance in the constructor. </summary>
        protected LoadingScreen LoadingScreen;
        public override void OnEnter()
        {
            LoadingScreen?.Setup();
            OnEnterWorld();
            ApplyMapTileBackgroundColor();
        }

        public override void OnExit()
        {
            LoadingScreen?.Setup();
            OnExitWorld();
            RestoreMapTileBackgroundColor();
        }

        public override void DrawMenu(GameTime gameTime)
        {
            if (LoadingScreen is not null)
                LoadingScreen.Draw(Main.spriteBatch);
            else
                base.DrawMenu(gameTime);
        }
    }
    public partial class RedeSubworld
    {
        /// <summary> Get the current <c>MacrocosmSubworld</c> active instance. 
        /// Earth returns null! You should check for <see cref="AnyActive"/> before accessing this. </summary>
        public static RedeSubworld Current => SubworldSystem.AnyActive<Redemption>() ? SubworldSystem.Current as RedeSubworld : null;
    }
}
