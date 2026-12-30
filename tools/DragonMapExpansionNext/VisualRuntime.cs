using System;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSpine.Unity;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;

using Object = UnityEngine.Object;
using Random = System.Random;
using Type = System.Type;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
namespace DragonMapExpansion;

internal static class VisualRuntime
{
	public const int SkinNormal = 31349;

	public const int SkinKing = 31350;

	public const int SkinXiongDing = 31351;

	public const int SkinFeixia = 31352;

	public const int SkinXuansu = 31353;

	public const int SkinQinghe = 31354;

	public const int SkinThirteen = 31355;

	public const int SkinJianghu = 31356;

	public const int SkinBlood = 31357;

	public const int SkinInk = 31358;

	private static readonly int[] YoungFace = new int[9] { 15, 4, 21, 21, 54, 21, 21, -1, -1 };

	private const int YoungAge = 27;

	private static float _nextTick;

	private static bool _loggedOnce;

	private static int _lastLogKey = -1;

	private static bool _inCardNativeAvatar;

	private static bool _loggedCardFallback;

	public static void Tick()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup < _nextTick)
		{
			return;
		}
		_nextTick = realtimeSinceStartup + 1f;
		try
		{
			EnsureAll(null, null, "tick");
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] v3.4 南楚衣冠 tick EX: " + ex.Message);
		}
	}

	public static void EnsureAll(WorldData wd, GameDataController gc, string reason)
	{
		if ((Object)(object)gc == (Object)null)
		{
			gc = GameDataController.Instance;
		}
		if (wd == null)
		{
			GameController instance = GameController.Instance;
			wd = (((Object)(object)instance == (Object)null) ? null : instance.worldData);
		}
		if ((Object)(object)gc == (Object)null || wd == null)
		{
			return;
		}
		int num = 0;
		if (RegisterSkin(gc, 31349, "南楚·玄朱"))
		{
			num++;
		}
		if (RegisterSkin(gc, 31350, "南楚·王服"))
		{
			num++;
		}
		if (RegisterSkin(gc, 31351, "南楚·青衫"))
		{
			num++;
		}
		if (RegisterSkin(gc, 31352, "南境·绯霞"))
		{
			num++;
		}
		if (RegisterSkin(gc, 31353, "南境·玄素"))
		{
			num++;
		}
		if (RegisterSkin(gc, 31354, "南境·清荷"))
		{
			num++;
		}
		if (RegisterSkin(gc, 31355, "十三行·玄猫"))
		{
			num++;
		}
		if (RegisterSkin(gc, 31356, "江湖·夜豹"))
		{
			num++;
		}
		if (RegisterSkin(gc, 31357, "血影楼·玄蕾"))
		{
			num++;
		}
		if (RegisterSkin(gc, 31358, "熊雏·墨影"))
		{
			num++;
		}
		int num2 = num;
		try
		{
			XiongChuInk.Tick(gc, wd, reason);
		}
		catch
		{
		}
		ForceData val = FindForce(wd, 31291);
		if (val != null && val.defaultSkinID != 31349)
		{
			val.defaultSkinID = 31349;
			num2++;
		}
		try
		{
			ForceData val2 = default(ForceData);
			if (gc.forceDataBase != null && gc.forceDataBase.TryGetValue(31291, out val2) && val2 != null && val2.defaultSkinID != 31349)
			{
				val2.defaultSkinID = 31349;
				num2++;
			}
		}
		catch
		{
		}
		try
		{
			if (wd.Heros != null)
			{
				for (int i = 0; i < wd.Heros.Count; i++)
				{
					HeroData val3 = wd.Heros[i];
					if (val3 == null || val3.belongForceID != 31291)
					{
						continue;
					}
					if (val3.heroID == 32001)
					{
						ApplyYoungFace(val3);
						if (ApplyHero(val3, QuestRuntime.IsDisguisedHero(val3) ? 31351 : 31350, live: true))
						{
							num2++;
						}
					}
					else if (ApplyHero(val3, SpecialOutfit(val3.heroID), live: true))
					{
						num2++;
					}
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.4 ensure live heroes EX: " + ex.Message);
		}
		try
		{
			if (wd.Heros != null)
			{
				for (int j = 0; j < wd.Heros.Count; j++)
				{
					HeroData val4 = wd.Heros[j];
					if (val4 != null && val4.isFemale && val4.heroID != 0)
					{
						int num3 = 0;
						if (val4.belongForceID == 31289)
						{
							num3 = 31355;
						}
						else if (val4.belongForceID == 31290)
						{
							num3 = 31357;
						}
						else if (val4.belongForceID < 0 && val4.atAreaID >= 79 && val4.atAreaID <= 119)
						{
							num3 = 31356;
						}
						if (num3 != 0 && ApplyHero(val4, num3, live: true))
						{
							num2++;
						}
					}
				}
			}
			if (wd.TempHeros != null)
			{
				for (int k = 0; k < wd.TempHeros.Count; k++)
				{
					HeroData val5 = wd.TempHeros[k];
					if (val5 != null && val5.isFemale && val5.isTempHero && val5.isRandomEnemy && val5.heroID != 0 && val5.bigMapPos != null && !(val5.bigMapPos.y > -5000f) && ApplyHero(val5, 31356, live: true))
					{
						num2++;
					}
				}
			}
		}
		catch (Exception ex2)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.8 ensure faction outfits EX: " + ex2.Message);
		}
		try
		{
			if (gc.SpeHeroDataBase != null)
			{
				HeroData val6 = default(HeroData);
				for (int l = 32001; l <= 32042; l++)
				{
					if (!gc.SpeHeroDataBase.TryGetValue(l, out val6) || val6 == null || val6.belongForceID != 31291)
					{
						continue;
					}
					if (l == 32001)
					{
						ApplyYoungFace(val6);
						if (ApplyHero(val6, 31350, live: false))
						{
							num2++;
						}
					}
					else if (ApplyHero(val6, SpecialOutfit(l), live: false))
					{
						num2++;
					}
				}
			}
		}
		catch (Exception ex3)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.4 ensure templates EX: " + ex3.Message);
		}
		try
		{
			if (gc.SpeHeroDataBase != null)
			{
				HeroData val7 = default(HeroData);
				for (int m = 32016; m <= 32031; m++)
				{
					if (!gc.SpeHeroDataBase.TryGetValue(m, out val7) || val7 == null || !val7.isFemale)
					{
						continue;
					}
					if (val7.belongForceID == 31289)
					{
						if (ApplyHero(val7, 31355, live: false))
						{
							num2++;
						}
					}
					else if (val7.belongForceID == 31290 && ApplyHero(val7, 31357, live: false))
					{
						num2++;
					}
				}
			}
		}
		catch (Exception ex4)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.8 ensure faction templates EX: " + ex4.Message);
		}
		if (num2 > 0)
		{
			int num4 = num * 100 + Math.Min(num2, 99);
			if (!_loggedOnce || num4 != _lastLogKey)
			{
				_loggedOnce = true;
				_lastLogKey = num4;
				MelonLogger.Msg("[DragonMapExpansion] v3.8.0 衣冠 applied (" + reason + "): skinsAdded=" + num + " changes=" + num2 + " default=" + 31349 + " king=" + 31350 + " xiongding=" + 31351 + " feixia=" + 31352 + " xuansu=" + 31353 + " qinghe=" + 31354 + " thirteen=" + 31355 + " jianghu=" + 31356 + " blood=" + 31357 + " ink=" + 31358);
			}
		}
	}

	public static void EnsurePostInject()
	{
		EnsureAll(null, null, "post-inject");
	}

	public static void EnsurePreInject()
	{
		try
		{
			GameDataController instance = GameDataController.Instance;
			if ((Object)(object)instance == (Object)null)
			{
				return;
			}
			RegisterSkin(instance, 31349, "南楚·玄朱");
			RegisterSkin(instance, 31350, "南楚·王服");
			RegisterSkin(instance, 31351, "南楚·青衫");
			RegisterSkin(instance, 31352, "南境·绯霞");
			RegisterSkin(instance, 31353, "南境·玄素");
			RegisterSkin(instance, 31354, "南境·清荷");
			RegisterSkin(instance, 31355, "十三行·玄猫");
			RegisterSkin(instance, 31356, "江湖·夜豹");
			RegisterSkin(instance, 31357, "血影楼·玄蕾");
			RegisterSkin(instance, 31358, "熊雏·墨影");
			try
			{
				ForceData val = default(ForceData);
				if (instance.forceDataBase != null && instance.forceDataBase.TryGetValue(31291, out val) && val != null)
				{
					val.defaultSkinID = 31349;
				}
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.4 pre-inject skins EX: " + ex.Message);
		}
	}

	private static bool RegisterSkin(GameDataController gc, int id, string name)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		try
		{
			if (gc.skinDataBase == null)
			{
				return false;
			}
			if (gc.FindSkinDataBase(id) != null)
			{
				return false;
			}
			SkinDataBase val = new SkinDataBase();
			val.skinID = id;
			val.skinName = name;
			val.DLC = -1;
			val.skinSpeAdd = new HeroSpeAddData();
			try
			{
				if (val.skinSpeAdd.heroSpeAddData == null)
				{
					val.skinSpeAdd.heroSpeAddData = new Dictionary<int, float>();
				}
			}
			catch
			{
			}
			gc.skinDataBase.Add(val);
			MelonLogger.Msg("[DragonMapExpansion] v3.4 SkinDataBase + " + id + " " + name);
			return true;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.4 register skin " + id + " EX: " + ex.Message);
			return false;
		}
	}

	private static ForceData FindForce(WorldData wd, int id)
	{
		if (wd == null)
		{
			return null;
		}
		try
		{
			ForceData val = default(ForceData);
			if (wd.ForcesDict != null && wd.ForcesDict.TryGetValue(id, out val) && val != null)
			{
				return val;
			}
		}
		catch
		{
		}
		try
		{
			if (wd.Forces != null)
			{
				for (int i = 0; i < wd.Forces.Count; i++)
				{
					ForceData val2 = wd.Forces[i];
					if (val2 != null && val2.forceID == id)
					{
						return val2;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static void OnAlias(HeroData h, bool disguised)
	{
		try
		{
			if (h != null && h.heroID == 32001)
			{
				ApplyYoungFace(h);
				int num = (disguised ? 31351 : 31350);
				int skinID = h.skinID;
				if (ApplyHero(h, num, live: true) && skinID != num)
				{
					MelonLogger.Msg("[DragonMapExpansion] v3.4 南楚衣冠: 32001 -> " + (disguised ? "熊定/青衫 skin31351" : "楚庄王/王服 skin31350") + " (was " + skinID + ", lv=" + h.skinLv + ", default=" + h.defaultSkinID + ")");
					RefreshHeroCards(h);
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.4 alias attire EX: " + ex.Message);
		}
	}

	private static void RefreshHeroCards(HeroData h)
	{
		try
		{
			Il2CppArrayBase<HeroIconController> val = Object.FindObjectsOfType<HeroIconController>();
			for (int i = 0; i < val.Length; i++)
			{
				HeroIconController val2 = val[i];
				if (!((Object)(object)val2 == (Object)null) && val2.heroData != null && val2.heroData.heroID == h.heroID)
				{
					try
					{
						val2.RefreshHeroIcon();
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.4 refresh hero cards EX: " + ex.Message);
		}
	}

	public static void InitializeNewSpecialHero(HeroData h, int defId)
	{
		try
		{
			if (h == null)
			{
				return;
			}
			if (h.belongForceID == 31289 && h.isFemale)
			{
				ApplyHero(h, 31355, live: false);
			}
			else if (h.belongForceID == 31290 && h.isFemale)
			{
				ApplyHero(h, 31357, live: false);
			}
			else
			{
				if (h.belongForceID != 31291)
				{
					return;
				}
				switch (defId)
				{
				case 32001:
					ApplyYoungFace(h);
					ApplyHero(h, 31350, live: false);
					return;
				case 32002:
				case 32003:
				case 32004:
				case 32005:
				case 32006:
				case 32007:
				case 32008:
				case 32009:
				case 32010:
				case 32011:
				case 32012:
				case 32013:
				case 32014:
				case 32015:
					ApplyHero(h, 31349, live: false);
					return;
				}
				if (defId >= 32032 && defId <= 32042)
				{
					ApplyHero(h, SpecialOutfit(defId), live: false);
					if (defId == 32032)
					{
						XiongChuInk.ApplyFace(h, log: true);
					}
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.4 init special hero attire EX: " + ex.Message);
		}
	}

	private static int SpecialOutfit(int heroId)
	{
		if (heroId >= 32001 && heroId <= 32042)
		{
			int num = SpecialHeroRuntime.OutfitOf(heroId);
			if (num >= 31352 && num <= 31354)
			{
				return num;
			}
			if (num == 31358)
			{
				return num;
			}
		}
		return 31349;
	}

	private static void ApplyYoungFace(HeroData h)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (h == null || h.heroID != 32001)
		{
			return;
		}
		bool flag = h.age != 27;
		try
		{
			if (h.faceData == null)
			{
				h.faceData = new HeroFaceData();
			}
			List<int> val = h.faceData.faceID;
			if (val == null || val.Count != YoungFace.Length)
			{
				val = new List<int>();
				h.faceData.faceID = val;
				flag = true;
			}
			for (int i = 0; i < YoungFace.Length; i++)
			{
				if (val[i] != YoungFace[i])
				{
					if (val.Count > i)
					{
						val[i] = YoungFace[i];
					}
					else
					{
						val.Add(YoungFace[i]);
					}
					flag = true;
				}
			}
			h.age = 27;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.4 young face EX: " + ex.Message);
		}
		if (flag)
		{
			try
			{
				h.heroDetailDirty = true;
				int heroIconDirtyCount = h.heroIconDirtyCount;
				h.heroIconDirtyCount = heroIconDirtyCount + 1;
			}
			catch
			{
			}
			MelonLogger.Msg("[DragonMapExpansion] v3.4 楚庄王立绘年轻化: 32001 faceData -> 赵胤宗同款(27岁), age=" + h.age);
		}
	}

	private static bool ApplyHero(HeroData h, int skin, bool live)
	{
		if (h == null)
		{
			return false;
		}
		int num = h.skinLv;
		if (num < 0 || num > 5)
		{
			num = 4;
		}
		if (skin >= 31355 && skin <= 31358)
		{
			num = 5;
		}
		if (h.skinID == skin && h.defaultSkinID == skin && h.skinLv == num)
		{
			return false;
		}
		try
		{
			if (live && h.skinID != skin)
			{
				try
				{
					h.SetSkin(skin, num);
				}
				catch
				{
				}
			}
			h.skinID = skin;
			h.defaultSkinID = skin;
			h.skinLv = num;
			h.playerSetSkin = false;
			h.setSkinID = 0;
			h.setSkinLv = 0;
			h.heroDetailDirty = true;
			int heroIconDirtyCount = h.heroIconDirtyCount;
			h.heroIconDirtyCount = heroIconDirtyCount + 1;
			return true;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.4 apply skin " + skin + " to " + h.heroName + " EX: " + ex.Message);
			return false;
		}
	}

	public static void PaintForceIcon(HeroIconController card)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((Object)(object)card == (Object)null || !ExpansionGate.Active)
			{
				return;
			}
			HeroData heroData = card.heroData;
			if (heroData == null)
			{
				return;
			}
			TryNativeCardAvatar(card, heroData);
			int belongForceID = heroData.belongForceID;
			if (belongForceID != 31291 && belongForceID != 31289 && belongForceID != 31290)
			{
				return;
			}
			Sprite val = FactionIcons.ForForce(belongForceID);
			if ((Object)(object)val == (Object)null)
			{
				return;
			}
			Transform val2 = ((Component)card).transform.Find("HeroForceIcon");
			if ((Object)(object)val2 == (Object)null)
			{
				return;
			}
			Image component = ((Component)val2).GetComponent<Image>();
			if (!((Object)(object)component == (Object)null))
			{
				if ((Object)(object)component.sprite != (Object)(object)val)
				{
					component.sprite = val;
				}
				((Graphic)component).color = Color.white;
				if (!((Behaviour)component).enabled)
				{
					((Behaviour)component).enabled = true;
				}
				if (!((Component)val2).gameObject.activeSelf)
				{
					((Component)val2).gameObject.SetActive(true);
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.4 hero force icon EX: " + ex.Message);
		}
	}

	private static void TryNativeCardAvatar(HeroIconController card, HeroData h)
	{
		if (_inCardNativeAvatar || (Object)(object)card == (Object)null || h == null || (h.skinID != 31349 && h.skinID != 31350 && h.skinID != 31351 && h.skinID != 31352 && h.skinID != 31353 && h.skinID != 31354 && h.skinID != 31355 && h.skinID != 31356 && h.skinID != 31357 && h.skinID != 31358))
		{
			return;
		}
		int num = h.skinLv;
		if (num < 0 || num > 5)
		{
			num = 4;
		}
		int num2 = -101;
		if (h.skinID == 31352)
		{
			num2 = -100;
		}
		if (h.skinID >= 31355 && h.skinID <= 31358)
		{
			num = 5;
		}
		if (h.heroID == 32001)
		{
			num = 4;
			num2 = (QuestRuntime.IsDisguisedHero(h) ? (-101) : (-100));
		}
		string text = "skin" + num2 + "_" + num;
		try
		{
			Il2CppArrayBase<SkeletonGraphic> componentsInChildren = ((Component)card).GetComponentsInChildren<SkeletonGraphic>(false);
			if (componentsInChildren == null)
			{
				return;
			}
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				SkeletonGraphic val = componentsInChildren[i];
				if ((Object)(object)val == (Object)null || !((Component)val).gameObject.activeInHierarchy)
				{
					continue;
				}
				string text2 = "";
				try
				{
					text2 = ((val.Skeleton == null || val.Skeleton.Skin == null) ? "" : (val.Skeleton.Skin.Name ?? ""));
				}
				catch
				{
				}
				if (text2 == text)
				{
					continue;
				}
				Transform parent = ((Component)val).transform.parent;
				if ((Object)(object)parent == (Object)null)
				{
					continue;
				}
				_inCardNativeAvatar = true;
				int skinID = h.skinID;
				int defaultSkinID = h.defaultSkinID;
				int skinLv = h.skinLv;
				int setSkinID = h.setSkinID;
				int setSkinLv = h.setSkinLv;
				bool playerSetSkin = h.playerSetSkin;
				try
				{
					h.SetSkeletonGraphic(parent, num2, num);
					if (!_loggedCardFallback)
					{
						_loggedCardFallback = true;
						MelonLogger.Msg("[DragonMapExpansion] v3.4 卡牌头像使用原生图集页渲染（" + text + "），剧情/人物详情仍使用新绘 南楚衣冠；逻辑 skinID=" + skinID);
					}
				}
				finally
				{
					h.skinID = skinID;
					h.defaultSkinID = defaultSkinID;
					h.skinLv = skinLv;
					h.setSkinID = setSkinID;
					h.setSkinLv = setSkinLv;
					h.playerSetSkin = playerSetSkin;
					_inCardNativeAvatar = false;
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.4 native card avatar EX: " + ex.Message);
		}
	}

	internal static bool ApplyJianghuOutfit(HeroData h, bool live)
	{
		if (h == null || !h.isFemale)
		{
			return false;
		}
		return ApplyHero(h, 31356, live);
	}
}
