using System;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

using Object = UnityEngine.Object;
using Random = System.Random;
using Type = System.Type;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
namespace DragonMapExpansion;

public static class MapExpansionPatches
{
	public static void PostInitBigMap(BigMapController __instance)
	{
		try
		{
			MapRuntime.OnBigMapInit(__instance);
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] InitBigMap postfix: " + ex);
		}
	}

	public static bool PrefixLimitMapPos(BigMapController __instance, Vector3 originPos, float scale, ref Vector3 __result)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!ExpansionGate.Active || (Object)(object)__instance == (Object)null || scale <= 0.0001f)
			{
				return true;
			}
			if (!MapRuntime.IsMainMap(__instance) || !MapRuntime.MainMapExpanded)
			{
				return true;
			}
			__result = MapRuntime.ClampRoot(originPos, scale, __instance);
			return false;
		}
		catch
		{
			return true;
		}
	}

	public static void PrefixWideHeight(BigMapController __instance)
	{
		MapRuntime.PushWideHeight(__instance);
	}

	public static void PostfixWideHeight(BigMapController __instance)
	{
		MapRuntime.PopWideHeight(__instance);
	}
}
