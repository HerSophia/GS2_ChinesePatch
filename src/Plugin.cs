using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace GS2_ChinesePatch
{
    [BepInPlugin(GUID, NAME, VERSION)]
    [BepInDependency(GalacticScalePatch.GS2_GUID, BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string GUID = "hersophia.gs2-chinesepatch";
        public const string NAME = "GS2_ChinesePatch";
        public const string VERSION = "1.0.0";

        internal static ManualLogSource Log;
        private Harmony _harmony;

        private void Awake()
        {
            Log = Logger;
            try
            {
                _harmony = new Harmony(GUID);
                GalacticScalePatch.OnAwake(_harmony);
            }
            catch (Exception e)
            {
                Logger.LogError("GS2_ChinesePatch 初始化失败。\n" + e);
            }
        }

        private void OnDestroy()
        {
            try
            {
                _harmony?.UnpatchSelf();
            }
            catch (Exception e)
            {
                Logger.LogWarning("GS2_ChinesePatch 卸载补丁时出现异常。\n" + e);
            }
        }
    }
}
