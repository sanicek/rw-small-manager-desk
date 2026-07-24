using UnityEngine;
using Verse;

namespace SmallManagerDesk
{
    /// <summary>
    /// Owns the settings lifecycle and the user-facing configuration window.
    /// </summary>
    public sealed class SmallManagerDeskMod : Mod
    {
        private readonly SmallManagerDeskSettings settings;

        public SmallManagerDeskMod(ModContentPack content) : base(content)
        {
            settings = GetSettings<SmallManagerDeskSettings>();
        }

        public override string SettingsCategory()
        {
            return "SmallManagerDesk_SettingsCategory".Translate();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.CheckboxLabeled("SmallManagerDesk_EnableDeskResize".Translate(), ref settings.enableDeskResize);
            listing.End();
        }
    }

    /// <summary>
    /// Persists settings under stable keys that must remain compatible with saves.
    /// </summary>
    public sealed class SmallManagerDeskSettings : ModSettings
    {
        public bool enableDeskResize = true;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref enableDeskResize, "enableDeskResize", true);
        }
    }
}
