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

internal static class CapitalDualRuntime
{
	public const int YanduId = 117;

	private static int _lastLoggedCityCount = -1;

	private static int _teleportBuildingId = -1;

	private static bool _teleportLooked;

	public static void EnsureMembership(WorldData wd)
	{
		try
		{
			if (wd != null && wd.cityAreaID != null)
			{
				if (!wd.cityAreaID.Contains(117))
				{
					wd.cityAreaID.Add(117);
				}
				if (_lastLoggedCityCount != wd.cityAreaID.Count)
				{
					_lastLoggedCityCount = wd.cityAreaID.Count;
					MelonLogger.Msg("[DragonMapExpansion] v3.5.0 郢都 dual role: forceArea+cityArea, cityAreaID.Count=" + wd.cityAreaID.Count);
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] 郢都 city membership EX: " + ex.Message);
		}
	}

	private static int FindTeleportBuildingId(GameDataController gd)
	{
		if (_teleportLooked)
		{
			return _teleportBuildingId;
		}
		_teleportLooked = true;
		try
		{
			int num = -1;
			var enumerator = gd.buildingDataBase.GetEnumerator();
			while (enumerator.MoveNext())
			{
				AreaBuildingDataBase value = enumerator.Current.Value;
				if (value == null)
				{
					continue;
				}
				if (num < 0 && (value.name == "驿站" || value.name.Contains("驿站")))
				{
					num = value.id;
				}
				if (value.areaBuildingChoices == null)
				{
					continue;
				}
				for (int i = 0; i < value.areaBuildingChoices.Count; i++)
				{
					AreaBuildingChoice val = value.areaBuildingChoices[i];
					if (val != null)
					{
						string text = val.callFuc ?? "";
						if (text == "CityQuickTravel" || text.IndexOf("CityQuickTravel", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							_teleportBuildingId = value.id;
							MelonLogger.Msg("[DragonMapExpansion] v3.5.0 native 驿站 building resolved: " + value.id + " " + value.name + " choice=" + val.text + " func=" + text);
							return _teleportBuildingId;
						}
					}
				}
			}
			_teleportBuildingId = num;
			if (num >= 0)
			{
				AreaBuildingDataBase val2 = null;
				gd.buildingDataBase.TryGetValue(num, out val2);
				MelonLogger.Msg("[DragonMapExpansion] v3.5.0 驿站 building resolved by name fallback: " + num + " " + ((val2 == null) ? "?" : val2.name));
			}
			else
			{
				MelonLogger.Warning("[DragonMapExpansion] v3.5.0 could not identify the native 驿站 (CityQuickTravel) building row");
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] find 驿站 EX: " + ex.Message);
		}
		return _teleportBuildingId;
	}

	private static void AddUnique(List<int> dst, System.Collections.Generic.HashSet<int> seen, int id)
	{
		if (id >= 0 && seen.Add(id))
		{
			dst.Add(id);
		}
	}

	public static int EnsureCityBuildings(GameController gc, AreaData a)
	{
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Expected O, but got Unknown
		try
		{
			if ((Object)(object)gc == (Object)null || a == null || a.areaID != 117 || a.areaTiles == null)
			{
				return 0;
			}
			GameDataController instance = GameDataController.Instance;
			if ((Object)(object)instance == (Object)null || instance.buildingDataBase == null || instance.buildingDataBaseTypeIDList == null)
			{
				return 0;
			}
			System.Collections.Generic.HashSet<int> hashSet = new System.Collections.Generic.HashSet<int>();
			for (int i = 0; i < a.areaTiles.Count; i++)
			{
				AreaBuildingData val = ((a.areaTiles[i] == null) ? null : a.areaTiles[i].building);
				if (val != null && val.buildingID >= 0)
				{
					hashSet.Add(val.buildingID);
				}
			}
			List<int> list = new List<int>();
			System.Collections.Generic.HashSet<int> hashSet2 = new System.Collections.Generic.HashSet<int>();
			List<List<int>> buildingDataBaseTypeIDList = instance.buildingDataBaseTypeIDList;
			for (int j = 1; j <= 2; j++)
			{
				if (j < buildingDataBaseTypeIDList.Count && buildingDataBaseTypeIDList[j] != null)
				{
					for (int k = 0; k < buildingDataBaseTypeIDList[j].Count; k++)
					{
						AddUnique(list, hashSet2, buildingDataBaseTypeIDList[j][k]);
					}
				}
			}
			int num = FindTeleportBuildingId(instance);
			if (num >= 0)
			{
				AddUnique(list, hashSet2, num);
			}
			if (buildingDataBaseTypeIDList.Count > 4 && buildingDataBaseTypeIDList[4] != null && buildingDataBaseTypeIDList[4].Count > 0)
			{
				int count = buildingDataBaseTypeIDList[4].Count;
				int num2 = Math.Min(4, count);
				int num3 = (819 % count + count) % count;
				int num4 = 0;
				for (int l = 0; l < count; l++)
				{
					if (num4 >= num2)
					{
						break;
					}
					int num5 = buildingDataBaseTypeIDList[4][(num3 + l) % count];
					if (!hashSet2.Contains(num5))
					{
						AddUnique(list, hashSet2, num5);
						num4++;
					}
				}
			}
			List<int> list2 = new List<int>();
			List<int> list3 = new List<int>();
			for (int m = 0; m < a.areaTiles.Count; m++)
			{
				AreaTileData val2 = a.areaTiles[m];
				if (val2 != null && val2.building == null && (int)val2.tileType == 0)
				{
					if (HasRoadNeighbour(a, val2.column, val2.row))
					{
						list2.Add(m);
					}
					else
					{
						list3.Add(m);
					}
				}
			}
			System.Collections.Generic.List<int> list4 = new System.Collections.Generic.List<int>();
			for (int n = 0; n < a.areaTiles.Count; n++)
			{
				AreaTileData val3 = a.areaTiles[n];
				AreaBuildingData val4 = ((val3 == null) ? null : val3.building);
				if (val4 != null && val4.buildingID >= 0)
				{
					AreaBuildingDataBase val5 = null;
					if (instance.buildingDataBase.TryGetValue(val4.buildingID, out val5) && val5 != null && val5.buildingType == 5 && val5.areaBuildingShopData == null && (val5.areaBuildingChoices == null || val5.areaBuildingChoices.Count == 0))
					{
						list4.Add(n);
					}
				}
			}
			list4.Sort((int x, int y) => a.areaTiles[x].building.lv.CompareTo(a.areaTiles[y].building.lv));
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			for (int num9 = 0; num9 < list.Count; num9++)
			{
				if (!hashSet.Contains(list[num9]))
				{
					num7++;
				}
			}
			if (num7 == 0)
			{
				return 0;
			}
			int num10 = 0;
			int num11 = 0;
			int num12 = 0;
			for (int num13 = 0; num13 < list.Count; num13++)
			{
				int num14 = list[num13];
				if (hashSet.Contains(num14))
				{
					continue;
				}
				AreaBuildingDataBase val6 = null;
				if (!instance.buildingDataBase.TryGetValue(num14, out val6) || val6 == null)
				{
					continue;
				}
				int num15;
				if (num10 < list2.Count)
				{
					num15 = list2[num10++];
				}
				else if (num11 < list3.Count)
				{
					num15 = list3[num11++];
				}
				else
				{
					if (num12 >= list4.Count)
					{
						break;
					}
					num15 = list4[num12++];
					AreaBuildingDataBase val7 = a.areaTiles[num15].building.DataBase();
					MelonLogger.Msg("[DragonMapExpansion] v3.5.0 郢都 replaced decorative building " + a.areaTiles[num15].building.buildingID + "(" + ((val7 == null) ? "?" : val7.name) + ") with " + num14 + "(" + val6.name + ")");
					num8++;
				}
				AreaBuildingData val8 = new AreaBuildingData(a.areaID);
				val8.buildingID = num14;
				val8.lv = Mathf.Max(1, a.areaStartLv);
				val8.buildTimeLeft = 0;
				val8.upgradeTimeLeft = 0;
				val8.destroyTimeLeft = 0;
				a.areaTiles[num15].building = val8;
				hashSet.Add(num14);
				num6++;
			}
			if (num6 > 0)
			{
				a.areaDetailDirty = true;
				AreaBuildingDataBase val9 = null;
				if (num >= 0)
				{
					instance.buildingDataBase.TryGetValue(num, out val9);
				}
				MelonLogger.Msg("[DragonMapExpansion] v3.5.0 郢都 main-city building set added=" + num6 + " totalTiles=" + a.areaTiles.Count + " emptyPlotsBefore=" + (list2.Count + list3.Count) + " decorativeReplaced=" + num8 + " teleport=" + num + "(" + ((val9 == null) ? "?" : val9.name) + ")");
			}
			else if (num7 > 0)
			{
				MelonLogger.Warning("[DragonMapExpansion] v3.5.0 郢都 city buildings incomplete: need=" + num7 + " emptyPlots=" + (list2.Count + list3.Count));
			}
			return num6;
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] 郢都 EnsureCityBuildings EX: " + ex);
			return 0;
		}
	}

	private static bool HasRoadNeighbour(AreaData a, int col, int row)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		try
		{
			AreaTileData tile = a.GetTile(col - 1, row);
			if (tile != null && (int)tile.tileType == 1)
			{
				return true;
			}
			tile = a.GetTile(col + 1, row);
			if (tile != null && (int)tile.tileType == 1)
			{
				return true;
			}
			tile = a.GetTile(col, row - 1);
			if (tile != null && (int)tile.tileType == 1)
			{
				return true;
			}
			tile = a.GetTile(col, row + 1);
			if (tile != null && (int)tile.tileType == 1)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}
}
