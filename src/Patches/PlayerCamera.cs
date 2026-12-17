using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using JetBrains.Annotations;

namespace NoSoundCannonWarning.Patches;

[HarmonyPatch(typeof(PlayerCamera), nameof(PlayerCamera.WarnSoundCannon))]
public class SetWarnTimeToZero
{
    [UsedImplicitly]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        return new CodeMatcher(instructions)
            // in vanilla player is given 5 seconds of warning
            .MatchForward(false, new CodeMatch(OpCodes.Ldc_R4, 5f))
            // give the player 0 seconds instead >:)
            .Set(OpCodes.Ldc_R4, 0f)
            .InstructionEnumeration();
    }
}