using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using Il2CppSpine;
using Il2CppSpine.Unity;
using MelonLoader;
using UnityEngine;

using Object = UnityEngine.Object;
using Random = System.Random;
using Type = System.Type;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
namespace DragonMapExpansion;

internal static class XiongChuInk
{
	public const int HeroId = 32032;

	// v3.12.0: 熊雏专属水墨脸 9001 不再以文件形式放在 HeroSkin/1/skins/default（那会被
	// WuMing HeroPartInjector 当成全体女性共用脸 JIT 注入，画布/材质失败会让其他女性空白）。
	// 改为：9001 七张 PNG 内嵌在 DLL，运行时只在“熊雏自己的骨骼设置脸部件之前”把
	// 名字为 "9001" 的 attachment 加到 HeroSkin/1 的 default skin；其他角色的 faceID 不是
	// 9001，不会选中它们。没有 skins/default 文件，WuMing 也不会再把 9001 并入随机脸池。
	public const int FacePartId = 9001;

	public static readonly int[] FaceIds = new int[9] { 9001, 9001, 9001, 9001, 9001, 9001, 9001, -1, -1 };

	private static readonly string[] InkSlots = new string[7] { "face", "eye", "eyebrow", "hair", "hairback", "mouth", "nose" };

	private static readonly string[] InkTemplates = new string[7] { "3", "60", "48", "1", "1", "12", "53" };

	private static readonly string[] InkResourceNames = new string[7]
	{
		"DragonMapExpansion.Assets.xiongchu_ink.face.png",
		"DragonMapExpansion.Assets.xiongchu_ink.eye.png",
		"DragonMapExpansion.Assets.xiongchu_ink.eyebrow.png",
		"DragonMapExpansion.Assets.xiongchu_ink.hair.png",
		"DragonMapExpansion.Assets.xiongchu_ink.hairback.png",
		"DragonMapExpansion.Assets.xiongchu_ink.mouth.png",
		"DragonMapExpansion.Assets.xiongchu_ink.nose.png"
	};

	private static MethodInfo _buildFromPng;

	private static bool _builderResolved;

	private static bool _assetsExtracted;

	private static bool _inkInjectedLogged;

	private static bool _inkInjectWarned;

	private static string _inkDir;

	private static float _nextScanAt;

	public static void Install(HarmonyLib.Harmony harmony)
	{
		try
		{
			MethodInfo m1 = AccessTools.Method(typeof(HeroData), "SetSkeletonFaceSlot", new Type[2] { typeof(SkeletonAnimation), typeof(int) }, (Type[])null);
			MethodInfo m2 = AccessTools.Method(typeof(HeroData), "SetSkeletonGraphicFaceSlot", new Type[3] { typeof(SkeletonGraphic), typeof(int), typeof(int) }, (Type[])null);
			if (m1 != null)
			{
				harmony.Patch((MethodBase)m1, new HarmonyMethod(typeof(XiongChuInk), "PrefixSetSkeletonFaceSlot", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			if (m2 != null)
			{
				harmony.Patch((MethodBase)m2, new HarmonyMethod(typeof(XiongChuInk), "PrefixSetSkeletonGraphicFaceSlot", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MelonLogger.Msg("[DragonMapExpansion] v3.12.0 熊雏水墨脸隔离注入 hooks: anim=" + (m1 != null) + " graphic=" + (m2 != null));
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] v3.12.0 熊雏水墨脸隔离注入安装 EX: " + ex);
		}
	}

	public static void PrefixSetSkeletonFaceSlot(HeroData __instance, SkeletonAnimation targetSkeleton)
	{
		if (__instance != null && __instance.heroID == 32032 && targetSkeleton != null)
		{
			EnsureInkAttachments(targetSkeleton.skeletonDataAsset);
		}
	}

	public static void PrefixSetSkeletonGraphicFaceSlot(HeroData __instance, SkeletonGraphic targetSkeleton)
	{
		if (__instance != null && __instance.heroID == 32032 && targetSkeleton != null)
		{
			EnsureInkAttachments(targetSkeleton.skeletonDataAsset);
		}
	}

	private static bool _faceLogged;

	private static bool _poolsLogged;

	private static bool _skinNamePatchLogged;

	public static int[] FaceIdCopy()
	{
		return (int[])FaceIds.Clone();
	}

	public static bool PrefixSkinFullName(SkinDataBase __instance, int _skinLv, bool changeLine, bool changeColor, ref string __result)
	{
		try
		{
			if (__instance == null)
			{
				return true;
			}
			int skinID = __instance.skinID;
			if (skinID < 31349 || skinID > 31358)
			{
				return true;
			}
			string skinName = __instance.skinName;
			__result = (string.IsNullOrEmpty(skinName) ? ("自定外观 " + skinID) : skinName);
			if (!_skinNamePatchLogged)
			{
				_skinNamePatchLogged = true;
				MelonLogger.Msg("[DragonMapExpansion] v3.8.2 自定义皮肤名称回退生效: id=" + skinID + " name=" + __result + " (native GetSkinFullName would NRE)");
			}
			return false;
		}
		catch
		{
			return true;
		}
	}

	public static void ScrubRandomPools(GameDataController gc)
	{
		if ((Object)(object)gc == (Object)null)
		{
			gc = GameDataController.Instance;
		}
		if (!((Object)(object)gc == (Object)null))
		{
			int num = 0;
			try
			{
				num += RemoveFromPools(gc.FemaleFaceRandomID);
			}
			catch
			{
			}
			try
			{
				num += RemoveFromPools(gc.MaleFaceRandomID);
			}
			catch
			{
			}
			if (num > 0 && !_poolsLogged)
			{
				_poolsLogged = true;
				MelonLogger.Msg("[DragonMapExpansion] v3.12.0 熊雏专属脸部件 9001 已从随机脸池剔除（removed=" + num + "），其他女性不会随机到");
			}
		}
	}

	private static int RemoveFromPools(Il2CppSystem.Collections.Generic.List<Il2CppSystem.Collections.Generic.List<int>> pools)
	{
		int num = 0;
		if (pools == null)
		{
			return 0;
		}
		for (int i = 0; i < pools.Count; i++)
		{
			List<int> val = pools[i];
			if (val == null)
			{
				continue;
			}
			for (int num2 = val.Count - 1; num2 >= 0; num2--)
			{
				if (val[num2] == 9001)
				{
					val.RemoveAt(num2);
					num++;
				}
			}
		}
		return num;
	}

	public static bool ApplyFace(HeroData h, bool log = false)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (h == null || h.heroID != 32032)
		{
			return false;
		}
		try
		{
			if (h.faceData == null)
			{
				h.faceData = new HeroFaceData();
			}
			List<int> val = h.faceData.faceID;
			bool flag = false;
			if (val == null)
			{
				val = new List<int>();
				h.faceData.faceID = val;
				flag = true;
			}
			for (int i = 0; i < FaceIds.Length; i++)
			{
				if (i < val.Count)
				{
					if (val[i] != FaceIds[i])
					{
						val[i] = FaceIds[i];
						flag = true;
					}
				}
				else
				{
					val.Add(FaceIds[i]);
					flag = true;
				}
			}
			while (val.Count > FaceIds.Length)
			{
				val.RemoveAt(val.Count - 1);
				flag = true;
			}
			if (Math.Abs(h.skinColorDark) > 0.0001f)
			{
				h.skinColorDark = 0f;
				flag = true;
			}
			if (flag)
			{
				h.heroDetailDirty = true;
				int heroIconDirtyCount = h.heroIconDirtyCount;
				h.heroIconDirtyCount = heroIconDirtyCount + 1;
				if (log || !_faceLogged)
				{
					_faceLogged = true;
					MelonLogger.Msg("[DragonMapExpansion] v3.12.0 熊雏专属水墨脸 9001 已应用（运行时隔离注入 default:9001，不写 skins/default 目录，不影响其他女性）: faceID=" + string.Join(",", FaceIds) + " skin=" + h.skinID + " lv=" + h.skinLv + " age=" + h.age);
				}
			}
			return flag;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.12.0 熊雏水墨脸应用 EX: " + ex.Message);
			return false;
		}
	}

	public static void SyncDef(SpecialHeroRuntime.Def def)
	{
		if (def == null || def.Id != 32032)
		{
			return;
		}
		try
		{
			def.RandomLook = true;
			def.RolledFace = FaceIdCopy();
		}
		catch
		{
		}
	}

	private static void ResolveInkBuilder()
	{
		if (_buildFromPng != null)
		{
			return;
		}
		try
		{
			Type type = AccessTools.TypeByName("WuMingResourceManager.Spine.AttachmentBuilder");
			if (type != null)
			{
				_buildFromPng = type.GetMethod("BuildFromPng", BindingFlags.Public | BindingFlags.Static);
			}
			if (_buildFromPng != null)
			{
				if (!_builderResolved)
				{
					_builderResolved = true;
					MelonLogger.Msg("[DragonMapExpansion] v3.12.0 熊雏水墨脸构建器就绪: WuMing AttachmentBuilder.BuildFromPng");
				}
			}
			else if (!_builderResolved)
			{
				_builderResolved = true;
				MelonLogger.Warning("[DragonMapExpansion] v3.12.0 找不到 WuMing AttachmentBuilder.BuildFromPng；熊雏水墨脸暂无法注入（其他功能不受影响）。");
			}
		}
		catch (Exception ex)
		{
			if (!_builderResolved)
			{
				_builderResolved = true;
				MelonLogger.Warning("[DragonMapExpansion] v3.12.0 解析 AttachmentBuilder EX: " + ex.Message);
			}
		}
	}

	private static bool ExtractInkAssets()
	{
		if (_assetsExtracted)
		{
			return true;
		}
		try
		{
			string dir = Path.Combine(Path.Combine(Path.GetTempPath(), "LongYin_DragonMapExpansion"), "xiongchu_ink");
			Directory.CreateDirectory(dir);
			Assembly assembly = Assembly.GetExecutingAssembly();
			for (int i = 0; i < InkSlots.Length; i++)
			{
				using Stream stream = assembly.GetManifestResourceStream(InkResourceNames[i]);
				if (stream == null)
				{
					MelonLogger.Warning("[DragonMapExpansion] v3.12.0 内嵌水墨脸资源缺失: " + InkResourceNames[i]);
					return false;
				}
				string path = Path.Combine(dir, InkSlots[i] + ".png");
				using FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write);
				stream.CopyTo(fileStream);
			}
			_inkDir = dir;
			_assetsExtracted = true;
			return true;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.12.0 释放内嵌水墨脸资源 EX: " + ex.Message);
			return false;
		}
	}

	private static int FindSlotIndex(SkeletonData data, string slotName)
	{
		if (data == null || data.Slots == null)
		{
			return -1;
		}
		for (int i = 0; i < data.Slots.Count; i++)
		{
			SlotData val = data.Slots.Items[i];
			if (val != null && val.Name == slotName)
			{
				return i;
			}
		}
		return -1;
	}

	/// <summary>
	/// v3.12.0：给 HeroSkin/1 的 default skin 增加名为 "9001" 的 7 个 attachment。
	/// 只新增 "9001" 名字，不改动任何原版 attachment、不写 skins/default 文件、不并入随机脸池；
	/// 其他女性 faceID 不是 9001，不会选中这些 attachment。
	/// </summary>
	public static void EnsureInkAttachments(SkeletonDataAsset asset)
	{
		if ((Object)(object)asset == (Object)null)
		{
			return;
		}
		try
		{
			SkeletonData data = asset.GetSkeletonData(true);
			if (data == null)
			{
				return;
			}
			Skin def = data.DefaultSkin;
			if (def == null)
			{
				return;
			}
			bool allPresent = true;
			int[] slotIdx = new int[InkSlots.Length];
			for (int i = 0; i < InkSlots.Length; i++)
			{
				slotIdx[i] = FindSlotIndex(data, InkSlots[i]);
				if (slotIdx[i] < 0 || def.GetAttachment(slotIdx[i], "9001") == null)
				{
					allPresent = false;
				}
			}
			if (allPresent)
			{
				return;
			}
			ResolveInkBuilder();
			if (_buildFromPng == null || !ExtractInkAssets())
			{
				return;
			}
			int added = 0;
			int failed = 0;
			for (int j = 0; j < InkSlots.Length; j++)
			{
				if (slotIdx[j] < 0 || def.GetAttachment(slotIdx[j], "9001") != null)
				{
					continue;
				}
				Attachment template = def.GetAttachment(slotIdx[j], InkTemplates[j]);
				if (template == null)
				{
					try
					{
						List<Skin.SkinEntry> list = new List<Skin.SkinEntry>();
						def.GetAttachments(slotIdx[j], list);
						if (list.Count > 0)
						{
							template = list[0].Attachment;
						}
					}
					catch
					{
					}
				}
				if (template == null)
				{
					failed++;
					continue;
				}
				try
				{
					string path = Path.Combine(_inkDir, InkSlots[j] + ".png");
					object result = _buildFromPng.Invoke(null, new object[5] { path, "9001", template, null, null });
					Attachment attachment = result as Attachment;
					if (attachment != null)
					{
						def.SetAttachment(slotIdx[j], "9001", attachment);
						added++;
					}
					else
					{
						failed++;
					}
				}
				catch (Exception ex2)
				{
					failed++;
					if (failed <= 2)
					{
						MelonLogger.Warning("[DragonMapExpansion] v3.12.0 注入水墨脸槽 " + InkSlots[j] + " EX: " + ex2.Message);
					}
				}
			}
			if ((added > 0 || failed > 0) && !_inkInjectedLogged)
			{
				_inkInjectedLogged = true;
				MelonLogger.Msg("[DragonMapExpansion] v3.12.0 熊雏水墨脸已隔离注入 default:9001 slots added=" + added + " failed=" + failed + "（仅 9001 名字，不触碰原版脸部件）");
			}
		}
		catch (Exception ex)
		{
			if (!_inkInjectWarned)
			{
				_inkInjectWarned = true;
				MelonLogger.Warning("[DragonMapExpansion] v3.12.0 EnsureInkAttachments EX: " + ex.Message);
			}
		}
	}

	private static void ScanActiveAssets()
	{
		if (Time.realtimeSinceStartup < _nextScanAt)
		{
			return;
		}
		_nextScanAt = Time.realtimeSinceStartup + 10f;
		try
		{
			SkeletonGraphic[] array = Object.FindObjectsOfType<SkeletonGraphic>();
			for (int i = 0; i < array.Length; i++)
			{
				SkeletonGraphic val = array[i];
				if (val != null && val.skeletonDataAsset != null)
				{
					SkeletonData data = val.skeletonDataAsset.GetSkeletonData(true);
					if (data != null && data.FindSkin("skin1_5") != null)
					{
						EnsureInkAttachments(val.skeletonDataAsset);
					}
				}
			}
			SkeletonAnimation[] array2 = Object.FindObjectsOfType<SkeletonAnimation>();
			for (int j = 0; j < array2.Length; j++)
			{
				SkeletonAnimation val2 = array2[j];
				if (val2 != null && val2.skeletonDataAsset != null)
				{
					SkeletonData data2 = val2.skeletonDataAsset.GetSkeletonData(true);
					if (data2 != null && data2.FindSkin("skin1_5") != null)
					{
						EnsureInkAttachments(val2.skeletonDataAsset);
					}
				}
			}
		}
		catch
		{
		}
	}

	public static void Tick(GameDataController gc, WorldData wd, string reason)
	{
		try
		{
			ScrubRandomPools(gc);
			ScanActiveAssets();
			if (wd != null)
			{
				try
				{
					NewGameRuntime.FixNewGamePlayerLook(wd);
				}
				catch
				{
				}
				HeroData hero = wd.GetHero(32032);
				if (hero != null)
				{
					ApplyFace(hero, reason == "post-inject");
				}
			}
			HeroData val = default(HeroData);
			if ((Object)(object)gc != (Object)null && gc.SpeHeroDataBase != null && gc.SpeHeroDataBase.TryGetValue(32032, out val) && val != null)
			{
				ApplyFace(val);
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.12.0 熊雏水墨脸外观 tick EX: " + ex.Message);
		}
	}
}
