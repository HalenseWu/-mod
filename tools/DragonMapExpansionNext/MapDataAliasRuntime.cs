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

internal static class MapDataAliasRuntime
{
	private static readonly System.Collections.Generic.Dictionary<int, AreaData> _byRuntime = new System.Collections.Generic.Dictionary<int, AreaData>();

	private static bool _built;

	private static bool _logged;

	public static bool PrefixAreaDataBase(AreaData __instance, ref AreaData __result)
	{
		if (!ExpansionGate.Active || __instance == null)
		{
			return true;
		}
		try
		{
			GameDataController instance = GameDataController.Instance;
			if ((Object)(object)instance == (Object)null || instance.areaDataBase == null)
			{
				return true;
			}
			AreaData val = default(AreaData);
			if (instance.areaDataBase.TryGetValue(__instance.areaID, out val) && val != null)
			{
				return true;
			}
			if (!_built)
			{
				Build(instance);
			}
			if (_byRuntime.TryGetValue(__instance.areaID, out var value) && value != null)
			{
				if (!_logged)
				{
					_logged = true;
					MelonLogger.Msg("[DragonMapExpansion] v3.5.0 areaDataBase runtime aliases ready: " + _byRuntime.Count + " (e.g. runtime " + __instance.areaID + " " + __instance.areaName + " -> static " + value.areaID + ")");
				}
				__result = value;
				return false;
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] AreaData.DataBase alias EX: " + ex.Message);
		}
		return true;
	}

	private static void Build(GameDataController gd)
	{
		_built = true;
		_byRuntime.Clear();
		for (int i = 0; i < MapRuntime.V2Areas.Length; i++)
		{
			MapRuntime.V2Area v2Area = MapRuntime.V2Areas[i];
			AreaData val = null;
			if (!gd.areaDataBase.TryGetValue(v2Area.SparseId, out val) || val == null)
			{
				var enumerator = gd.areaDataBase.GetEnumerator();
				while (enumerator.MoveNext())
				{
					AreaData value = enumerator.Current.Value;
					if (value != null && value.areaName == v2Area.Name)
					{
						val = value;
						break;
					}
				}
			}
			if (val != null)
			{
				_byRuntime[v2Area.RuntimeId] = val;
			}
		}
	}
}
