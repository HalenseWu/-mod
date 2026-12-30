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

internal static class ResourcePointFixRuntime
{
	private static int _lastPlotResourceId = int.MinValue;

	private static bool _normalizeLogged;

	public static void NormalizeNativeResourceOwners(WorldData wd)
	{
		try
		{
			if (wd == null || wd.ResourcePoints == null)
			{
				return;
			}
			System.Collections.Generic.HashSet<int> hashSet = new System.Collections.Generic.HashSet<int>();
			if (wd.Forces != null)
			{
				for (int i = 0; i < wd.Forces.Count; i++)
				{
					if (wd.Forces[i] != null)
					{
						hashSet.Add(wd.Forces[i].forceID);
					}
				}
			}
			try
			{
				if (wd.ForcesDict != null)
				{
					var enumerator = wd.ForcesDict.GetEnumerator();
					while (enumerator.MoveNext())
					{
						KeyValuePair<int, ForceData> current = enumerator.Current;
						hashSet.Add(current.Key);
					}
				}
			}
			catch
			{
			}
			int num = 0;
			for (int j = 0; j < wd.ResourcePoints.Count; j++)
			{
				ResourcePointData val = wd.ResourcePoints[j];
				if (val == null || val.resourcePointID >= 1000)
				{
					continue;
				}
				int belongForceID = val.belongForceID;
				if (belongForceID == -1 || belongForceID == -2 || hashSet.Contains(belongForceID))
				{
					continue;
				}
				val.belongForceID = -1;
				val.resourcePointDetailDirty = true;
				val.resourcePointIconDirty = true;
				num++;
				try
				{
					if (wd.Forces == null)
					{
						continue;
					}
					for (int k = 0; k < wd.Forces.Count; k++)
					{
						ForceData val2 = wd.Forces[k];
						if (val2 != null && val2.ownResourcePointsID != null)
						{
							val2.ownResourcePointsID.Remove(val.resourcePointID);
						}
					}
				}
				catch
				{
				}
			}
			if (num > 0 && !_normalizeLogged)
			{
				_normalizeLogged = true;
				MelonLogger.Msg("[DragonMapExpansion] v3.6.0 resource interaction repair: normalized unowned original resource points=" + num + " (invalid sentinel owner -> native no-force -1)");
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] normalize resource owners EX: " + ex.Message);
		}
	}

	public static bool PrefixWorldGetForce(WorldData __instance, int forceID, ref ForceData __result)
	{
		try
		{
			if (forceID == -1 || forceID == -2)
			{
				return true;
			}
			if (__instance != null && __instance.ForcesDict != null && __instance.ForcesDict.ContainsKey(forceID))
			{
				return true;
			}
			if (__instance == null || __instance.ForcesDict == null)
			{
				return true;
			}
			__result = null;
			return false;
		}
		catch
		{
			return true;
		}
	}

	public static bool PrefixAddPlot(SinglePlotData plotData)
	{
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
		if (!ExpansionGate.Active || plotData == null || plotData.choices == null)
		{
			return true;
		}
		try
		{
			GameController instance = GameController.Instance;
			WorldData val = (((Object)(object)instance == (Object)null) ? null : instance.worldData);
			BigMapController instance2 = BigMapController.Instance;
			if (val == null || (Object)(object)instance2 == (Object)null)
			{
				return true;
			}
			bool flag = false;
			bool flag2 = false;
			int num = -1;
			for (int i = 0; i < plotData.choices.Count; i++)
			{
				SinglePlotChoiceData val2 = plotData.choices[i];
				if (val2 != null)
				{
					string obj = val2.callFuc ?? "";
					if (obj == "HideInteractUI")
					{
						flag = true;
						num = i;
					}
					if (obj == "ExploreResourcePointPlot")
					{
						flag2 = true;
					}
				}
			}
			if (!flag || flag2)
			{
				return true;
			}
			ResourcePointData val3 = FindInteractingResource(instance2, val);
			if (val3 == null || val3.thisMonthExplored)
			{
				return true;
			}
			HeroData val4 = null;
			try
			{
				val4 = val.Player();
			}
			catch
			{
			}
			bool num2 = val4 == null || val4.belongForceID < 0;
			bool flag3 = val3.belongForceID == -1 || val3.belongForceID == -2 || val3.belongForceID == -99;
			bool flag4 = val4 != null && val3.belongForceID == val4.belongForceID;
			if (!(num2 || flag3 || flag4))
			{
				return true;
			}
			SinglePlotChoiceData val5 = new SinglePlotChoiceData("探索;ExploreResourcePointPlot;" + val3.resourcePointID + ";;收集资源\n每月一次");
			if (num < 0)
			{
				num = plotData.choices.Count;
			}
			plotData.choices.Insert(num, val5);
			if (_lastPlotResourceId != val3.resourcePointID)
			{
				_lastPlotResourceId = val3.resourcePointID;
				MelonLogger.Msg("[DragonMapExpansion] v3.6.0 resource exploration option restored: " + val3.resourcePointName + " id=" + val3.resourcePointID + " owner=" + val3.belongForceID + " playerForce=" + ((val.Player() == null) ? (-999) : val.Player().belongForceID));
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] resource AddPlot EX: " + ex.Message);
		}
		return true;
	}

	private static ResourcePointData FindInteractingResource(BigMapController bmc, WorldData wd)
	{
		try
		{
			if ((Object)(object)bmc == (Object)null || (Object)(object)bmc.playerTargetIcon == (Object)null)
			{
				return null;
			}
			ResourcePointController component = bmc.playerTargetIcon.GetComponent<ResourcePointController>();
			if ((Object)(object)component == (Object)null || component.resourcePointData == null)
			{
				return null;
			}
			return component.resourcePointData;
		}
		catch
		{
			return null;
		}
	}

	public static void Reset()
	{
		_lastPlotResourceId = int.MinValue;
	}
}
