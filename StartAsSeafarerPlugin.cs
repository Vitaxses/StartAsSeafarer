using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace StartAsSeafarer;

// TODO - adjust the plugin guid as needed
[BepInAutoPlugin(id: "io.github.vitaxses.startasseafarer")]
public partial class StartAsSeafarerPlugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
    private void Awake()
    {
        Logger = base.Logger;
        new Harmony(Id).PatchAll();
        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
    }
}
