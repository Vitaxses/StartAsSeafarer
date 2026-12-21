using System.Linq;
using HarmonyLib;
using HutongGames.PlayMaker.Actions;

namespace StartAsSeafarer;

[HarmonyPatch(typeof(PlayMakerFSM), nameof(PlayMakerFSM.Awake))]
static class FSMPatch
{
    [HarmonyPostfix]
    static void Postfix(PlayMakerFSM __instance)
    {
        if (__instance is not { name: "Crest Get Shrine", FsmName: "Control", gameObject.scene.name: "Bay_02" } fsm)
            return;

        fsm.Fsm.GetState("Check Unlocked").Actions.FirstOrDefault(a => a is GetIsCrestUnlocked)?.Enabled = false;
        PlayerData.instance.completedMemory_seafarer = true;
    }
}
