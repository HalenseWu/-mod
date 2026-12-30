using System;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

using Object = UnityEngine.Object;
using Random = System.Random;
using Type = System.Type;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
namespace DragonMapExpansion;

internal static class CityInteriorRepair
{
	private static MethodInfo _generate;

	private static bool _looked;

	private static readonly System.Collections.Generic.HashSet<string> _names = new System.Collections.Generic.HashSet<string>();

	private static bool Resolve()
	{
		if (_looked)
		{
			return _generate != null;
		}
		_looked = true;
		for (int i = 0; i < MapRuntime.V2Areas.Length; i++)
		{
			_names.Add(MapRuntime.V2Areas[i].Name);
		}
		try
		{
			Type type = AccessTools.TypeByName("WuMingResourceManager.VanillaGenerationPort");
			if (type != null)
			{
				_generate = type.GetMethod("GenerateArea", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(AreaData) }, null);
			}
			MelonLogger.Msg("[DragonMapExpansion] city interior generator " + ((_generate == null) ? "NOT FOUND" : ("found: " + type.FullName + ".GenerateArea")));
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] city generator resolve: " + ex.Message);
		}
		return _generate != null;
	}

	public static void RepairAll(string why)
	{
		if (!ExpansionGate.Active || !Resolve())
		{
			return;
		}
		try
		{
			WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			if (val == null || val.Areas == null)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < val.Areas.Count; i++)
			{
				AreaData val2 = val.Areas[i];
				if (val2 == null || !_names.Contains(val2.areaName))
				{
					continue;
				}
				int num3 = 0;
				if (val2.areaTiles != null)
				{
					for (int j = 0; j < val2.areaTiles.Count; j++)
					{
						if (val2.areaTiles[j] != null && val2.areaTiles[j].building != null)
						{
							num3++;
						}
					}
				}
				if (val2.areaTiles == null || val2.areaTiles.Count == 0 || num3 == 0)
				{
					if (val2.areaTiles == null || val2.areaTiles.Count == 0)
					{
						MelonLogger.Warning("[DragonMapExpansion] " + val2.areaName + " has no tile grid; cannot run building generator");
						continue;
					}
					try
					{
						_generate.Invoke(null, new object[1] { val2 });
						int num4 = ((val2.areaTiles == null) ? (-1) : val2.areaTiles.Count);
						int num5 = 0;
						if (val2.areaTiles != null)
						{
							for (int k = 0; k < val2.areaTiles.Count; k++)
							{
								if (val2.areaTiles[k] != null && val2.areaTiles[k].building != null)
								{
									num5++;
								}
							}
						}
						num++;
						MelonLogger.Msg("[DragonMapExpansion] generated city interior " + val2.areaName + " id=" + val2.areaID + " tiles=" + num4 + " buildings=" + num5 + " (" + why + ")");
					}
					catch (Exception ex)
					{
						MelonLogger.Error("[DragonMapExpansion] generate city " + val2.areaName + ": " + (ex.InnerException ?? ex).Message);
						continue;
					}
				}
				int num6 = 0;
				try
				{
					num6 = CapitalDualRuntime.EnsureCityBuildings(GameController.Instance, val2);
				}
				catch (Exception ex2)
				{
					MelonLogger.Error("[DragonMapExpansion] 郢都 city building set EX: " + ex2.Message);
				}
				if (EnsureBuildingServices(GameController.Instance, val2, why, num6 > 0))
				{
					num2++;
				}
			}
			if (num > 0)
			{
				MelonLogger.Msg("[DragonMapExpansion] city interiors generated=" + num + " (" + why + ")");
			}
			if (num2 > 0)
			{
				MelonLogger.Msg("[DragonMapExpansion] city building services initialized=" + num2 + " (" + why + ")");
			}
		}
		catch (Exception ex3)
		{
			MelonLogger.Warning("[DragonMapExpansion] RepairAll: " + ex3.Message);
		}
	}

	private static bool EnsureBuildingServices(GameController gc, AreaData a, string why, bool force)
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		if ((Object)(object)gc == (Object)null || a == null || a.areaTiles == null)
		{
			return false;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < a.areaTiles.Count; i++)
		{
			AreaBuildingData val = ((a.areaTiles[i] == null) ? null : a.areaTiles[i].building);
			if (val == null || val.buildingID < 0)
			{
				continue;
			}
			AreaBuildingDataBase val2 = null;
			try
			{
				val2 = val.DataBase();
			}
			catch
			{
			}
			if (val2 != null && val2.areaBuildingShopData != null)
			{
				num++;
				if (val.shopItemList == null)
				{
					num2++;
				}
				else if ((val.shopItemList.allItem == null || val.shopItemList.allItem.Count == 0) && val.shopItemList.money <= 0)
				{
					num3++;
				}
			}
		}
		if (num == 0)
		{
			return false;
		}
		if (!force && num2 == 0 && num3 == 0)
		{
			return false;
		}
		try
		{
			for (int j = 0; j < a.areaTiles.Count; j++)
			{
				AreaBuildingData val3 = ((a.areaTiles[j] == null) ? null : a.areaTiles[j].building);
				if (val3 != null && val3.buildingID >= 0)
				{
					AreaBuildingDataBase val4 = null;
					try
					{
						val4 = val3.DataBase();
					}
					catch
					{
					}
					if (val4 != null && val4.areaBuildingShopData != null && val3.shopItemList == null)
					{
						val3.shopItemList = new ItemListData();
					}
				}
			}
			gc.RefreshOneAreaBuildings(a, true);
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			for (int k = 0; k < a.areaTiles.Count; k++)
			{
				AreaBuildingData val5 = ((a.areaTiles[k] == null) ? null : a.areaTiles[k].building);
				if (val5 == null || val5.buildingID < 0)
				{
					continue;
				}
				AreaBuildingDataBase val6 = null;
				try
				{
					val6 = val5.DataBase();
				}
				catch
				{
				}
				if (val6 != null && val6.areaBuildingShopData != null)
				{
					int num7 = ((val5.shopItemList != null && val5.shopItemList.allItem != null) ? val5.shopItemList.allItem.Count : 0);
					if (num7 > 0)
					{
						num4++;
					}
					num5 += num7;
				}
				try
				{
					if (val5.missionDatas != null)
					{
						num6 += val5.missionDatas.Count;
					}
				}
				catch
				{
				}
			}
			MelonLogger.Msg("[DragonMapExpansion] city services " + a.areaName + " id=" + a.areaID + " (" + why + "): shops=" + num + " emptyBefore=" + (num2 + num3) + " (null=" + num2 + ",zeroStockZeroMoney=" + num3 + ") filledShops=" + num4 + " stockItems=" + num5 + " buildingMissions=" + num6);
			return true;
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] initialize city services " + a.areaName + ": " + (ex.InnerException ?? ex).Message);
			return false;
		}
	}
}
