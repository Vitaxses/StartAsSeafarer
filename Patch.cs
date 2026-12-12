using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;

namespace StartAsSeafarer;

[HarmonyPatch(typeof(PlayerData), nameof(PlayerData.SetupNewPlayerData))]
static class GetRespawnInfoPatch
{
    [HarmonyPostfix]
    static void Postfix(PlayerData __instance)
    {
        __instance.CurrentCrestID = "Seafarer";
    }

    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> GetRespawnInfo(IEnumerable<CodeInstruction> instructions)
    {
        return ModifyInstructions(instructions);
    }

    public static IEnumerable<CodeInstruction> ModifyInstructions(IEnumerable<CodeInstruction> instructions)
    {
        foreach (var instruction in instructions)
        {
            if (instruction.opcode == OpCodes.Ldstr && instruction.OperandIs("Hunter"))
                yield return new CodeInstruction(OpCodes.Ldstr, "Seafarer");
            else
                yield return instruction;
        }
    }
}
