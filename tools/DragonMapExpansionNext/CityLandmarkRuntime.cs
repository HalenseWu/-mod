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

internal static class CityLandmarkRuntime
{
	internal sealed class LandmarkDef
	{
		public int Id;

		public int Area;

		public int Template;

		public string Name;

		public string Desc;
	}

	public static readonly LandmarkDef[] Defs = new LandmarkDef[9]
	{
		new LandmarkDef
		{
			Id = 32201,
			Area = 79,
			Template = 43,
			Name = "灵渠",
			Desc = "静江灵渠，凿于秦时，通湘漓二水。舟楫往来，商货辐辏，为南楚北出中原之咽喉。"
		},
		new LandmarkDef
		{
			Id = 32202,
			Area = 80,
			Template = 74,
			Name = "贺州书院",
			Desc = "贺州书院立于姑婆山下，藏南境诸家典籍，士子讲学不辍。"
		},
		new LandmarkDef
		{
			Id = 32203,
			Area = 81,
			Template = 43,
			Name = "苍梧运河",
			Desc = "苍梧运河连接西江与桂江，梧桐渡口商船云集，岭南货物由此集散。"
		},
		new LandmarkDef
		{
			Id = 32204,
			Area = 82,
			Template = 74,
			Name = "端溪书院",
			Desc = "端溪书院毗邻端砚旧坑，藏书颇丰，文人墨客常于此研墨论道。"
		},
		new LandmarkDef
		{
			Id = 32205,
			Area = 83,
			Template = 44,
			Name = "南海港",
			Desc = "南海港依珠江口而建，海舶远来，番货山积；市舶之利，甲于南境。"
		},
		new LandmarkDef
		{
			Id = 32206,
			Area = 84,
			Template = 44,
			Name = "夷洲港",
			Desc = "夷洲港跨海而立，为南楚东出东海之门户；渔盐与海外珍货于此交易。"
		},
		new LandmarkDef
		{
			Id = 32207,
			Area = 85,
			Template = 44,
			Name = "珠崖港",
			Desc = "珠崖港在琼州海峡之南，香药、珠贝、犀象由是登岸，商旅不绝。"
		},
		new LandmarkDef
		{
			Id = 32208,
			Area = 86,
			Template = 44,
			Name = "安南港",
			Desc = "安南港临交趾湾，西南诸国商舶汇聚，象牙香料与南货互通有无。"
		},
		new LandmarkDef
		{
			Id = 32209,
			Area = 118,
			Template = 44,
			Name = "雷州港",
			Desc = "雷州港扼雷州半岛，北接高凉，南通琼海；珍珠、盐铁与海货在此集散。"
		}
	};

	private static bool _baseTried;

	private static bool _baseFailed;

	private static readonly System.Collections.Generic.HashSet<int> _warned = new System.Collections.Generic.HashSet<int>();

	private static List<float> ZeroFloats(int n)
	{
		List<float> val = new List<float>();
		for (int i = 0; i < n; i++)
		{
			val.Add(0f);
		}
		return val;
	}

	public static void EnsureBase(GameDataController gc)
	{
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected O, but got Unknown
		if (_baseTried || _baseFailed)
		{
			return;
		}
		_baseTried = true;
		try
		{
			if ((Object)(object)gc == (Object)null || gc.buildingDataBase == null || gc.buildingDataBaseTypeIDList == null)
			{
				return;
			}
			List<int> val = ((gc.buildingDataBaseTypeIDList.Count > 6) ? gc.buildingDataBaseTypeIDList[6] : null);
			int num = 0;
			for (int i = 0; i < Defs.Length; i++)
			{
				LandmarkDef landmarkDef = Defs[i];
				if (gc.buildingDataBase.ContainsKey(landmarkDef.Id))
				{
					continue;
				}
				AreaBuildingDataBase val2 = null;
				if (!gc.buildingDataBase.TryGetValue(landmarkDef.Template, out val2) || val2 == null)
				{
					MelonLogger.Warning("[DragonMapExpansion] v3.7.0 landmark template missing: " + landmarkDef.Template + " for " + landmarkDef.Name);
					continue;
				}
				AreaBuildingDataBase val3 = ((Il2CppObjectBase)val2.Clone()).Cast<AreaBuildingDataBase>();
				val3.id = landmarkDef.Id;
				val3.name = landmarkDef.Name;
				val3.spriteName = val2.spriteName;
				val3.areaTypeLimit = landmarkDef.Area;
				val3.buildingType = 6;
				val3.describe = landmarkDef.Desc;
				val3.forceCenter = false;
				val3.onlyOne = true;
				val3.randomPos = 4;
				try
				{
					val3.stealAble = false;
					val3.robAble = false;
				}
				catch
				{
				}
				List<AreaBuildingChoice> val4 = new List<AreaBuildingChoice>();
				if (val2.areaBuildingChoices != null)
				{
					for (int j = 0; j < val2.areaBuildingChoices.Count; j++)
					{
						AreaBuildingChoice val5 = val2.areaBuildingChoices[j];
						if (val5 != null)
						{
							val4.Add(((Il2CppObjectBase)val5.Clone()).Cast<AreaBuildingChoice>());
						}
					}
				}
				val3.areaBuildingChoices = val4;
				if (val2.areaBuildingShopData != null)
				{
					val3.areaBuildingShopData = ((Il2CppObjectBase)val2.areaBuildingShopData.Clone()).Cast<AreaBuildingShopData>();
				}
				// v3.10.0 玩家指定四港特产：南海港=装备(0)、夷洲港=饮食(2)、珠崖港=马匹(6)、雷州港=丹药(1)；
				// 其余港口/运河/书院保持原生模板。商店格式与甘棠港一致：银钱-数量-等级-类别。
				string customType = null;
				string customLabel = null;
				switch (landmarkDef.Id)
				{
				case 32205:
					customType = "0";
					customLabel = "装备";
					break;
				case 32206:
					customType = "2";
					customLabel = "饮食";
					break;
				case 32207:
					customType = "6";
					customLabel = "马匹";
					break;
				case 32209:
					customType = "1";
					customLabel = "丹药";
					break;
				}
				if (customType != null)
				{
					try
					{
						val3.areaBuildingShopData = new AreaBuildingShopData("2000-15-1-" + customType);
						if (val4.Count > 0 && val4[0] != null)
						{
							val4[0].text = customLabel;
						}
						MelonLogger.Msg("[DragonMapExpansion] v3.10.0 港口特产覆盖 " + landmarkDef.Id + " " + landmarkDef.Name + " -> " + customLabel + " (shop=2000-15-1-" + customType + ")");
					}
					catch (Exception ex2)
					{
						MelonLogger.Warning("[DragonMapExpansion] v3.10.0 港口特产覆盖失败 " + landmarkDef.Name + ": " + ex2.Message);
					}
				}
				gc.buildingDataBase[landmarkDef.Id] = val3;
				if (val != null && !val.Contains(landmarkDef.Id))
				{
					val.Add(landmarkDef.Id);
				}
				num++;
				MelonLogger.Msg("[DragonMapExpansion] v3.7.0 landmark base " + landmarkDef.Id + " " + landmarkDef.Name + " area=" + landmarkDef.Area + " <- native type6 " + landmarkDef.Template + "(" + val2.name + ") choices=" + val3.areaBuildingChoices.Count + " shop=" + ((val3.areaBuildingShopData != null) ? "Y" : "N"));
			}
			if (num > 0)
			{
				MelonLogger.Msg("[DragonMapExpansion] v3.7.0 city landmark rows installed: " + num + "/" + Defs.Length);
			}
		}
		catch (Exception ex)
		{
			_baseFailed = true;
			MelonLogger.Error("[DragonMapExpansion] CityLandmarkRuntime.EnsureBase EX: " + ex);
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

	public static int EnsureCityLandmarks(GameDataController gc, WorldData wd)
	{
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Expected O, but got Unknown
		if ((Object)(object)gc == (Object)null || wd == null)
		{
			return 0;
		}
		EnsureBase(gc);
		int num = 0;
		try
		{
			if (wd.Areas == null)
			{
				return 0;
			}
			for (int i = 0; i < Defs.Length; i++)
			{
				LandmarkDef landmarkDef = Defs[i];
				AreaData val = null;
				try
				{
					val = wd.GetArea(landmarkDef.Area);
				}
				catch
				{
				}
				if (val == null || val.areaTiles == null)
				{
					if (_warned.Add(landmarkDef.Area))
					{
						MelonLogger.Warning("[DragonMapExpansion] v3.7.0 landmark city area missing: " + landmarkDef.Area + " for " + landmarkDef.Name);
					}
					continue;
				}
				AreaBuildingDataBase val2 = null;
				if (!gc.buildingDataBase.TryGetValue(landmarkDef.Id, out val2) || val2 == null)
				{
					continue;
				}
				bool flag = false;
				for (int j = 0; j < val.areaTiles.Count; j++)
				{
					AreaBuildingData val3 = ((val.areaTiles[j] == null) ? null : val.areaTiles[j].building);
					if (val3 != null && val3.buildingID == landmarkDef.Id)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					continue;
				}
				int num2 = -1;
				int num3 = -1;
				for (int k = 0; k < val.areaTiles.Count; k++)
				{
					AreaTileData val4 = val.areaTiles[k];
					if (val4 != null && val4.building == null && (int)val4.tileType == 0)
					{
						if (HasRoadNeighbour(val, val4.column, val4.row))
						{
							num2 = k;
							break;
						}
						if (num2 < 0)
						{
							num2 = k;
						}
					}
				}
				int num4 = int.MaxValue;
				for (int l = 0; l < val.areaTiles.Count; l++)
				{
					AreaTileData val5 = val.areaTiles[l];
					AreaBuildingData val6 = ((val5 == null) ? null : val5.building);
					if (val6 != null && val6.buildingID >= 0)
					{
						AreaBuildingDataBase val7 = null;
						if (gc.buildingDataBase.TryGetValue(val6.buildingID, out val7) && val7 != null && val7.buildingType == 5 && val7.areaBuildingShopData == null && (val7.areaBuildingChoices == null || val7.areaBuildingChoices.Count == 0) && val6.lv < num4)
						{
							num4 = val6.lv;
							num3 = l;
						}
					}
				}
				if (num2 < 0)
				{
					if (num3 < 0)
					{
						if (_warned.Add(100000 + landmarkDef.Area))
						{
							MelonLogger.Warning("[DragonMapExpansion] v3.7.0 landmark " + landmarkDef.Name + " skipped: no empty or decorative tile in area " + landmarkDef.Area);
						}
						continue;
					}
					num2 = num3;
					MelonLogger.Msg("[DragonMapExpansion] v3.7.0 landmark " + landmarkDef.Name + " replaces decorative type5 building in area " + landmarkDef.Area);
				}
				AreaBuildingData val8 = new AreaBuildingData(val.areaID);
				val8.buildingID = landmarkDef.Id;
				val8.lv = Mathf.Max(1, val.areaStartLv);
				val8.buildTimeLeft = 0;
				val8.upgradeTimeLeft = 0;
				val8.destroyTimeLeft = 0;
				val.areaTiles[num2].building = val8;
				val.areaDetailDirty = true;
				val.areaInfoDirty = true;
				num++;
				MelonLogger.Msg("[DragonMapExpansion] v3.7.0 landmark added " + landmarkDef.Name + " id=" + landmarkDef.Id + " area=" + landmarkDef.Area + " tile=" + num2 + " lv=" + val8.lv + " of totalTiles=" + val.areaTiles.Count);
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] CityLandmarkRuntime.EnsureCityLandmarks EX: " + ex);
		}
		return num;
	}
}
