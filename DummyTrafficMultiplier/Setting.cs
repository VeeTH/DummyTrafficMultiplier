using Colossal;
using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;
using Game.UI;
using Game.UI.Widgets;
using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;

namespace DummyTrafficMultiplier
{
    [FileLocation("ModsSettings/DummyTrafficMultiplier/DummyTrafficMultiplier")]
    [SettingsUIGroupOrder(kToggles, kChanceGroup, kMultSpawnGroup, kMisc)]
    [SettingsUIShowGroupName(kChanceGroup, kMultSpawnGroup)]
    public class Setting : ModSetting
    {
        public const string kToggles = "";
        public const string kChanceGroup = "Multiply chance of spawning (per tick)";
        public const string kMultSpawnGroup = "Multiply number of vehicles spawned (per dispatch)";
        public const string kMisc = "Miscellaneous";

        public Setting(IMod mod) : base(mod)
        {

        }

        [SettingsUISection(kToggles)]
        public bool ToggleCars { get; set; }

        [SettingsUISection(kToggles)]
        public bool ToggleBoats { get; set; }

        [SettingsUISection(kToggles)]
        public bool TogglePlanes { get; set; }

        [SettingsUIDisableByConditionAttribute(typeof(Setting), nameof(ToggleCars), true)]
        [SettingsUISection(kChanceGroup)]
        [SettingsUISlider(min = 1, max = 100, step = 1, scalarMultiplier = 1, unit = Unit.kInteger)]
        public int CarChanceSlider { get; set; }

        [SettingsUIDisableByConditionAttribute(typeof(Setting), nameof(ToggleBoats), true)]
        [SettingsUISection(kChanceGroup)]
        [SettingsUISlider(min = 1, max = 100, step = 1, scalarMultiplier = 1, unit = Unit.kInteger)]
        public int BoatChanceSlider { get; set; }

        [SettingsUIDisableByConditionAttribute(typeof(Setting), nameof(TogglePlanes), true)]
        [SettingsUISection(kChanceGroup)]
        [SettingsUISlider(min = 1, max = 100, step = 1, scalarMultiplier = 1, unit = Unit.kInteger)]
        public int PlaneChanceSlider { get; set; }

        [SettingsUIDisableByConditionAttribute(typeof(Setting), nameof(ToggleCars), true)]
        [SettingsUISection(kMultSpawnGroup)]
        [SettingsUISlider(min = 1, max = 5, step = 1, scalarMultiplier = 1, unit = Unit.kInteger)]
        public int CarMultSpawnSlider { get; set; }

        [SettingsUIDisableByConditionAttribute(typeof(Setting), nameof(ToggleBoats), true)]
        [SettingsUISection(kMultSpawnGroup)]
        [SettingsUISlider(min = 1, max = 5, step = 1, scalarMultiplier = 1, unit = Unit.kInteger)]
        public int BoatMultSpawnSlider { get; set; }

        [SettingsUIDisableByConditionAttribute(typeof(Setting), nameof(TogglePlanes), true)]
        [SettingsUISection(kMultSpawnGroup)]
        [SettingsUISlider(min = 1, max = 5, step = 1, scalarMultiplier = 1, unit = Unit.kInteger)]
        public int PlaneMultSpawnSlider { get; set; }

        [SettingsUISection(kMisc)]
        [SettingsUIButton]
        public bool ResetToDefaults
        {
            set
            {
                SetDefaults();
            }
        }

        public override void SetDefaults()
        {
            Mod.m_Setting.CarChanceSlider = 1;
            Mod.m_Setting.BoatChanceSlider = 1;
            Mod.m_Setting.PlaneChanceSlider = 1;
            Mod.m_Setting.CarMultSpawnSlider = 1;
            Mod.m_Setting.BoatMultSpawnSlider = 1;
            Mod.m_Setting.PlaneMultSpawnSlider = 1;
        }
    }

    public class LocaleEN : IDictionarySource
    {
        private readonly Setting m_Setting;
        public LocaleEN(Setting setting)
        {
            m_Setting = setting;
        }
        public IEnumerable<KeyValuePair<string, string>> ReadEntries(IList<IDictionaryEntryError> errors, Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Setting.GetSettingsLocaleID(), "DummyTrafficMultiplier" },

                { m_Setting.GetOptionGroupLocaleID(Setting.kChanceGroup), "Multiply chance of spawning (per tick)" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kMultSpawnGroup), "Multiply number of vehicles spawned (per dispatch)" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kMisc), "Miscellaneous" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ToggleCars)), "Multiply car spawns" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ToggleBoats)), "Multiply boat spawns" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.TogglePlanes)), "Multiply plane spawns" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ToggleCars)), "Enables the mod's effects" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ToggleBoats)), "Enables the mod's effects" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.TogglePlanes)), "Enables the mod's effects" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CarChanceSlider)), "Car spawning" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.BoatChanceSlider)), "Boat spawning" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.PlaneChanceSlider)), "Plane spawning" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CarChanceSlider)), "Multiply the chance of a car spawn being requested per tick" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.BoatChanceSlider)), "Multiply the chance of a boat spawn being requested per tick" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.PlaneChanceSlider)), "Multiply the chance of a plane spawn being requested per tick" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CarMultSpawnSlider)), "Car spawning" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.BoatMultSpawnSlider)), "Boat spawning" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.PlaneMultSpawnSlider)), "Plane spawning" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CarMultSpawnSlider)), "Multiply the number of cars spawned per dispatch" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.BoatMultSpawnSlider)), "Multiply the number of boats spawned per dispatch" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.PlaneMultSpawnSlider)), "Multiply the number of planes spawned per dispatch" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ResetToDefaults)), "Reset to Defaults" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ResetToDefaults)), string.Empty },
            };
        }

        public void Unload()
        {

        }
    }
}
