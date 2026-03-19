using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Saves;

namespace VanillaSaves;

[ModInitializer(nameof(Initialize))]
public partial class VanillaSaves : Node
{
    public static void Initialize()
    {
        Harmony harmony = new("VanillaSaves");
        harmony.PatchAll();
        GD.Print("VanillaSaves loaded - using vanilla save folder");
    }
}

[HarmonyPatch(typeof(UserDataPathProvider), "get_IsRunningModded")]
public class PatchIsRunningModded
{
    static bool Prefix(ref bool __result)
    {
        __result = false;
        return false;
    }
}
