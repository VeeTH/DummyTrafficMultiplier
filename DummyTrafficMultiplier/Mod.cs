using Colossal.IO.AssetDatabase;
using Colossal.Logging;
using DummyTrafficMultiplier.Systems;
using Game;
using Game.Modding;
using Game.SceneFlow;
using Unity.Entities;

namespace DummyTrafficMultiplier
{
    public class Mod : IMod
    {
        public static ILog log = LogManager.GetLogger($"{nameof(DummyTrafficMultiplier)}.{nameof(Mod)}").SetShowsErrorsInUI(false);
        public static Setting m_Setting { get; private set; }

        public void OnLoad(UpdateSystem updateSystem)
        {
            log.Info(nameof(OnLoad));

            if (GameManager.instance.modManager.TryGetExecutableAsset(this, out var asset))
                log.Info($"Current mod asset at {asset.path}");

            m_Setting = new Setting(this);
            m_Setting.RegisterInOptionsUI();
            GameManager.instance.localizationManager.AddSource("en-US", new LocaleEN(m_Setting));

            AssetDatabase.global.LoadSettings(nameof(DummyTrafficMultiplier), m_Setting, new Setting(this));

            ApplyCustomSystems(updateSystem);
        }

        private void ApplyCustomSystems(UpdateSystem updateSystem)
        {
            World.DefaultGameObjectInjectionWorld.GetOrCreateSystemManaged<Game.Simulation.TrafficSpawnerAISystem>().Enabled = false;
            updateSystem.UpdateAt<TrafficSpawnerAISystem>(SystemUpdatePhase.GameSimulation);
        }

        public void OnDispose()
        {
            log.Info(nameof(OnDispose));
            if (m_Setting != null)
            {
                m_Setting.UnregisterInOptionsUI();
                m_Setting = null;
            }
        }
    }
}
