using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine.UI;

namespace AlwaysLegendary;

[BepInPlugin(GUID, NAME, VERSION)]
public class Plugin : BaseUnityPlugin
{
  internal const string GUID = "NoAnnoyingScrolling";
  internal const string NAME = "No Annoying Elastic Scrolling";
  internal const string VERSION = "1.0.0";

  internal static ManualLogSource Log;

  public void Awake()
  {
		Log = this.Logger;

		var assembly = Assembly.GetExecutingAssembly();
		Harmony harmony = new(GUID);
		harmony.PatchAll(assembly);
  }
}

[HarmonyPatch]
class Patch
{
  public static void Postfix(ScrollRect __instance)
  {
		__instance.m_MovementType = ScrollRect.MovementType.Clamped;
		__instance.elasticity = 0;
  }
}
