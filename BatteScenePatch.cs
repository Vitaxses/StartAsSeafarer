using HarmonyLib;

namespace StartAsSeafarer;

[HarmonyPatch(typeof(BattleScene), nameof(BattleScene.Awake))]
static class BattleScenePatch
{
    [HarmonyPostfix]
    static void Postfix(BattleScene __instance)
    {
        if (__instance is not { name: "Battle Scene", gameObject.scene.name: "Bay_Fort_08" } scene)
            return;

        scene.boxCollider2D.enabled = true;
    }
}
