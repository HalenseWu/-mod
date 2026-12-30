using System;
using System.IO;
using System.Reflection;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;

using Object = UnityEngine.Object;
using Random = System.Random;
using Type = System.Type;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
namespace DragonMapExpansion;

internal static class QuickTravelRuntime
{
	private sealed class InnSpec
	{
		public int Id;

		public int NearAreaId;

		public string Name;

		public float X;

		public float Y;

		public bool Academy;

		public string Describe;
	}

	private static readonly InnSpec[] NewInns = new InnSpec[11]
	{
		new InnSpec
		{
			Id = 31001,
			NearAreaId = 79,
			Name = "漓江客栈",
			X = -4895f,
			Y = -6339f,
			Describe = "漓江之畔的客栈。江水如带，竹筏往来；入夜可闻渔歌，晨起可望象鼻山色。"
		},
		new InnSpec
		{
			Id = 31002,
			NearAreaId = 80,
			Name = "临贺客栈",
			X = -2548f,
			Y = -5112f,
			Describe = "临贺古道上的客栈。商旅自湘南入岭南多在此歇脚，堂中常有人说书讲古。"
		},
		new InnSpec
		{
			Id = 31003,
			NearAreaId = 94,
			Name = "苍梧客栈",
			X = 3340f,
			Y = -6592f,
			Describe = "苍梧渡口的客栈。西江舟楫在此停泊，船工与行商把酒言欢，消息灵通。"
		},
		new InnSpec
		{
			Id = 31004,
			NearAreaId = 82,
			Name = "端溪客栈",
			X = -5078f,
			Y = -6943f,
			Describe = "端溪畔的客栈。以端砚闻名，文人墨客常在此品茶论砚，静候砚工开坑。"
		},
		new InnSpec
		{
			Id = 31005,
			NearAreaId = 83,
			Name = "珠江客栈",
			X = 78f,
			Y = -8529f,
			Describe = "珠江口北岸的客栈。斜阳帆影，潮声入梦；海风里带着咸湿的番货气息。"
		},
		new InnSpec
		{
			Id = 31006,
			NearAreaId = 84,
			Name = "夷洲客栈",
			X = 6736f,
			Y = -8011f,
			Describe = "夷洲渡口的客栈。跨海而来的商船在此补给，客栈后园可望东海日出。"
		},
		new InnSpec
		{
			Id = 31007,
			NearAreaId = 85,
			Name = "琼崖客栈",
			X = -3977f,
			Y = -12135f,
			Describe = "琼崖海峡边的客栈。椰影摇曳，海风送暖；往来的珠贝商人在此议价。"
		},
		new InnSpec
		{
			Id = 31008,
			NearAreaId = 86,
			Name = "交趾客栈",
			X = -5555f,
			Y = -9106f,
			Describe = "交趾城外的客栈。南国暑气氤氲，客栈以香草熏屋，款待往来西南商旅。"
		},
		new InnSpec
		{
			Id = 31009,
			NearAreaId = 117,
			Name = "郢都客栈",
			X = 1743f,
			Y = -7171f,
			Describe = "郢都城中的客栈。楚地繁华，车马辐辏；凭窗可见章华台灯火，听得到编钟余韵。"
		},
		new InnSpec
		{
			Id = 31010,
			NearAreaId = 118,
			Name = "雷州客栈",
			X = -3906f,
			Y = -10415f,
			Describe = "雷州半岛的客栈。南望琼海，北接高凉；雷雨过后，客栈天井里常能捡到被风刮来的珍珠贝。"
		},
		new InnSpec
		{
			Id = 31011,
			NearAreaId = 110,
			Name = "崖山书院",
			X = -4778f,
			Y = -11510f,
			Academy = true,
			Describe = "南楚官学，立于崖山脚下。藏书楼尽收南境新创武学，尤重奇门、拳掌与水火雷风之法；可在此以银两换取南楚秘籍。"
		}
	};

	public const int YashanInnId = 31011;

	internal const string InnDefaultDescribe = "南境新设的驿站客栈。落脚此处，可在总览舆图与城内驿站快速往来南境诸城。";

	private const float PaperScale = 0.0912047f;

	private const float HalfW = 700f;

	private const float HalfH = 394f;

	private const float SthTop = 394f;

	private const float SthBottom = -1228f;

	private const float ExtHeight = 1622f;

	private const float FocusCenterY = -735f;

	private static Sprite _extSprite;

	private static Texture2D _extTexture;

	private static byte[] _paperPng;

	private static bool _resTried;

	private static int _lastQid;

	private static bool _expanded;

	private static bool _roadsDone;

	private static int _roadAdds;

	private static bool _errorLogged;

	private static bool _diagLogged;

	public static void Init(MelonMod mod)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			byte[] array = null;
			using (Stream stream = executingAssembly.GetManifestResourceStream("DragonMapExpansion.Assets.quicktravel_south_extension.png"))
			{
				if (stream != null)
				{
					array = new byte[stream.Length];
					int num;
					for (int i = 0; i < array.Length; i += num)
					{
						num = stream.Read(array, i, array.Length - i);
						if (num <= 0)
						{
							break;
						}
					}
				}
			}
			if (array == null)
			{
				MelonLogger.Error("[DragonMapExpansion] missing embedded quick-travel parchment extension");
				return;
			}
			_paperPng = array;
			_extTexture = LoadPaperTexture();
			if ((Object)(object)_extTexture == (Object)null)
			{
				MelonLogger.Error("[DragonMapExpansion] quick-travel ext PNG load failed");
				return;
			}
			_extSprite = Sprite.Create(_extTexture, new Rect(0f, 0f, (float)((Texture)_extTexture).width, (float)((Texture)_extTexture).height), new Vector2(0.5f, 0.5f), 100f, 0u, (SpriteMeshType)0);
			((Object)_extSprite).name = "DragonQuickTravelSouthPaperSprite";
			_resTried = true;
			MelonLogger.Msg("[DragonMapExpansion] QuickTravel overview art ready texture=" + ((Object)(object)_extTexture != (Object)null) + " actual=" + ((Texture)_extTexture).width + "x" + ((Texture)_extTexture).height + " spriteNull=" + ((Object)(object)_extSprite == (Object)null));
		}
		catch (Exception ex)
		{
			_resTried = true;
			MelonLogger.Error("[DragonMapExpansion] QuickTravel.Init EX: " + ex);
		}
	}

	private static Texture2D LoadPaperTexture()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		if (_paperPng == null)
		{
			return null;
		}
		Texture2D val = new Texture2D(2, 2, (TextureFormat)4, false);
		((Object)val).name = "DragonQuickTravelSouthPaper";
		((Texture)val).wrapMode = (TextureWrapMode)1;
		((Texture)val).filterMode = (FilterMode)1;
			if (!ImageConversion.LoadImage(val, _paperPng, false))
		{
			return null;
		}
		val.Apply(false, false);
		return val;
	}

	public static void EnsureNewInns()
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Expected O, but got Unknown
		try
		{
			GameController instance = GameController.Instance;
			WorldData val = (((Object)(object)instance == (Object)null) ? null : instance.worldData);
			if (val == null || val.Inns == null || val.Inns.Count == 0)
			{
				return;
			}
			if (val.innDict == null)
			{
				val.innDict = new Dictionary<int, InnData>();
			}
			for (int i = 0; i < val.Inns.Count; i++)
			{
				InnData val2 = val.Inns[i];
				if (val2 != null && !val.innDict.ContainsKey(val2.id))
				{
					val.innDict[val2.id] = val2;
				}
			}
			int num = 0;
			int num2 = 0;
			InnData val3 = val.Inns[0];
			for (int j = 0; j < NewInns.Length; j++)
			{
				InnSpec innSpec = NewInns[j];
				InnData val4 = null;
				val.innDict.TryGetValue(innSpec.Id, out val4);
				if (val4 != null)
				{
					if (val4.bigMapPos == null)
					{
						val4.bigMapPos = new BigMapPos();
					}
					if (Math.Abs(val4.bigMapPos.x - innSpec.X) > 0.01f || Math.Abs(val4.bigMapPos.y - innSpec.Y) > 0.01f || val4.innName != innSpec.Name || val4.nearAreaID == null || val4.nearAreaID.Count == 0 || val4.nearAreaID[0] != innSpec.NearAreaId)
					{
						val4.bigMapPos.x = innSpec.X;
						val4.bigMapPos.y = innSpec.Y;
						val4.innName = innSpec.Name;
						if (val4.nearAreaID == null)
						{
							val4.nearAreaID = new List<int>();
						}
						val4.nearAreaID.Clear();
						val4.nearAreaID.Add(innSpec.NearAreaId);
						val4.innName = innSpec.Name;
						num2++;
					}
					string text = (string.IsNullOrEmpty(innSpec.Describe) ? "南境新设的驿站客栈。落脚此处，可在总览舆图与城内驿站快速往来南境诸城。" : innSpec.Describe);
					if (val4.describe != text)
					{
						val4.describe = text;
					}
				}
				else
				{
					InnData val5 = ((Il2CppObjectBase)val3.Clone()).Cast<InnData>();
					val5.id = innSpec.Id;
					val5.innName = innSpec.Name;
					val5.describe = (string.IsNullOrEmpty(innSpec.Describe) ? "南境新设的驿站客栈。落脚此处，可在总览舆图与城内驿站快速往来南境诸城。" : innSpec.Describe);
					if (val5.bigMapPos == null)
					{
						val5.bigMapPos = new BigMapPos();
					}
					val5.bigMapPos.x = innSpec.X;
					val5.bigMapPos.y = innSpec.Y;
					val5.nearAreaID = new List<int>();
					val5.nearAreaID.Add(innSpec.NearAreaId);
					val5.haveSpeEvent = false;
					val5.plotNumCount = 0;
					val5.missionNumCount = 0;
					val.Inns.Add(val5);
					val.innDict[innSpec.Id] = val5;
					num++;
				}
			}
			if (num > 0 || num2 > 0)
			{
				MelonLogger.Msg("[DragonMapExpansion] v2.8 southern inns added=" + num + " moved=" + num2 + " totalInns=" + val.Inns.Count);
			}
		}
		catch (Exception ex)
		{
			Err("EnsureNewInns EX: " + ex.Message);
		}
	}

	private static void Err(string s)
	{
		if (!_errorLogged)
		{
			_errorLogged = true;
			MelonLogger.Error("[DragonMapExpansion] " + s);
		}
	}

	public static void Tick()
	{
		if (!ExpansionGate.Active)
		{
			return;
		}
		try
		{
			QuickTravelUIController instance = QuickTravelUIController.Instance;
			if ((Object)(object)instance == (Object)null || (Object)(object)instance.bigmapRoot == (Object)null)
			{
				return;
			}
			int instanceID = ((Object)instance).GetInstanceID();
			if (instanceID != _lastQid)
			{
				_lastQid = instanceID;
				_expanded = false;
				_roadsDone = false;
				_roadAdds = 0;
				_errorLogged = false;
			}
			if (instance.areaObjs != null && instance.areaObjs.Count >= 104)
			{
				if (!_diagLogged)
				{
					_diagLogged = true;
					MelonLogger.Msg("[QuickDiag] count=" + instance.areaObjs.Count + " expanded=" + _expanded + " resTried=" + _resTried + " texNull=" + ((Object)(object)_extTexture == (Object)null) + " spriteNull=" + ((Object)(object)_extSprite == (Object)null) + " rootNull=" + ((Object)(object)instance.bigmapRoot == (Object)null));
				}
				if (!_expanded)
				{
					EnsureExpanded(instance);
				}
				if (_expanded && !_roadsDone)
				{
					EnsureRoads(instance);
				}
				EnsureYanduAsCityDestination(instance);
			}
		}
		catch (Exception ex)
		{
			Err("QuickTravel.Tick EX: " + ex.Message);
		}
	}

	private static void EnsureExpanded(QuickTravelUIController q)
	{
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (_expanded || !_resTried || (Object)(object)q.bigmapRoot == (Object)null)
		{
			return;
		}
		if ((Object)(object)_extTexture == (Object)null)
		{
			MelonLogger.Warning("[DragonMapExpansion] parchment texture wrapper went null; reloading from embedded PNG");
			_extTexture = LoadPaperTexture();
			_extSprite = null;
			if ((Object)(object)_extTexture == (Object)null)
			{
				Err("EnsureExpanded: texture reload failed");
				return;
			}
		}
		if ((Object)(object)_extSprite == (Object)null && (Object)(object)_extTexture != (Object)null)
		{
			_extSprite = Sprite.Create(_extTexture, new Rect(0f, 0f, (float)((Texture)_extTexture).width, (float)((Texture)_extTexture).height), new Vector2(0.5f, 0.5f), 100f, 0u, (SpriteMeshType)0);
			((Object)_extSprite).name = "DragonQuickTravelFullParchmentSprite";
		}
		try
		{
			Transform transform = q.bigmapRoot.transform;
			Transform val = transform.Find("DragonQuickTravelSouthExtension");
			if ((Object)(object)val != (Object)null)
			{
				try
				{
					Object.Destroy((Object)(object)((Component)val).gameObject);
				}
				catch
				{
				}
			}
			Transform val2 = transform.Find("BigMapBack");
			if ((Object)(object)val2 == (Object)null)
			{
				Err("QuickTravel BigMapBack not found");
				return;
			}
			RectTransform component = ((Component)val2).GetComponent<RectTransform>();
			if ((Object)(object)component == (Object)null)
			{
				Err("QuickTravel BigMapBack RectTransform missing");
				return;
			}
			Image component2 = ((Component)val2).GetComponent<Image>();
			if ((Object)(object)component2 == (Object)null || (Object)(object)_extSprite == (Object)null)
			{
				Err("QuickTravel BigMapBack Image/Sprite missing");
				return;
			}
			component2.sprite = _extSprite;
			((Behaviour)component2).enabled = true;
			((Graphic)component2).color = Color.white;
			((Graphic)component2).raycastTarget = true;
			component2.type = Image.Type.Simple;
			((MaskableGraphic)component2).maskable = true;
			component.anchorMin = new Vector2(0.5f, 0.5f);
			component.anchorMax = new Vector2(0.5f, 0.5f);
			component.pivot = new Vector2(0.5f, 0.5f);
			((Transform)component).localScale = Vector3.one;
			((Transform)component).localRotation = Quaternion.identity;
			component.sizeDelta = new Vector2(1400f, 1622f);
			((Transform)component).localPosition = new Vector3(0f, -417f, 0f);
			_expanded = true;
			q.bigMapHeight = 788f;
			MelonLogger.Msg("[DragonMapExpansion] QuickTravel v3: BigMapBack replaced by full long parchment, viewport stays 1400x788; scroll y range " + 394f + ".." + -1228f);
		}
		catch (Exception ex)
		{
			Err("EnsureExpanded EX: " + ex);
		}
	}

	public static void OnShown(QuickTravelUIController q)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (!ExpansionGate.Active)
		{
			return;
		}
		try
		{
			if (!((Object)(object)q == (Object)null) && !((Object)(object)q.bigmapRoot == (Object)null))
			{
				if (q.areaObjs != null && q.areaObjs.Count >= 104)
				{
					EnsureExpanded(q);
				}
				EnsureYanduAsCityDestination(q);
				float num = ((q.nowScale > 0.01f) ? q.nowScale : 1f);
				Transform transform = q.bigmapRoot.transform;
				transform.localPosition = Clamp(new Vector3(0f, 675f / num, transform.localPosition.z), num);
				MelonLogger.Msg("[DragonMapExpansion] QuickTravel opened at south focus y=" + transform.localPosition.y.ToString("0.0") + " scale=" + num);
			}
		}
		catch (Exception ex)
		{
			Err("OnShown EX: " + ex.Message);
		}
	}

	internal static void DeactivateForGate()
	{
		_expanded = false;
		_lastQid = 0;
		_roadsDone = false;
	}

	private static void EnsureYanduAsCityDestination(QuickTravelUIController q)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)q == (Object)null || q.areaObjs == null || (int)q.quickTravelUIType != 1)
			{
				return;
			}
			for (int i = 0; i < q.areaObjs.Count; i++)
			{
				GameObject val = q.areaObjs[i];
				if ((Object)(object)val == (Object)null)
				{
					continue;
				}
				QuickTravelAreaIconController component = val.GetComponent<QuickTravelAreaIconController>();
				if ((Object)(object)component == (Object)null || component.areaData == null || component.areaData.areaID != 117)
				{
					continue;
				}
				if ((int)component.quickTravelAreaIconType != 1)
				{
					component.quickTravelAreaIconType = (QuickTravelAreaIconType)1;
					try
					{
						component.RefreshState();
					}
					catch
					{
					}
					MelonLogger.Msg("[DragonMapExpansion] v3.5.0 郢都 quick-travel pin promoted to CityQuickTravel (areaType remains 2)");
				}
				break;
			}
		}
		catch (Exception ex)
		{
			Err("Yandu quick-travel pin EX: " + ex.Message);
		}
	}

	private static Vector3 Clamp(Vector3 origin, float scale)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (scale < 0.05f)
		{
			scale = 1f;
		}
		float num = 700f - 700f / scale;
		float num2 = Mathf.Clamp(origin.x, 0f - num, num);
		float num3 = 394f / scale - 394f;
		float num4 = -394f / scale - -1228f;
		if (num3 > num4)
		{
			num3 = (num4 = (num3 + num4) * 0.5f);
		}
		float num5 = Mathf.Clamp(origin.y, num3, num4);
		return new Vector3(num2, num5, origin.z);
	}

	public static bool PrefixLimitMapPos(QuickTravelUIController __instance, Vector3 originPos, float scale, ref Vector3 __result)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!ExpansionGate.Active || !_expanded || (Object)(object)__instance == (Object)null || ((Object)__instance).GetInstanceID() != _lastQid)
			{
				return true;
			}
			__result = Clamp(originPos, scale);
			return false;
		}
		catch
		{
			return true;
		}
	}

	private static void EnsureRoads(QuickTravelUIController q)
	{
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)q.roads == (Object)null || q.areaObjs == null || q.roads.transform.childCount == 0)
		{
			return;
		}
		try
		{
			Dictionary<int, QuickTravelAreaIconController> dictionary = new Dictionary<int, QuickTravelAreaIconController>();
			for (int i = 0; i < q.areaObjs.Count; i++)
			{
				GameObject val = q.areaObjs[i];
				if (!((Object)(object)val == (Object)null))
				{
					QuickTravelAreaIconController component = val.GetComponent<QuickTravelAreaIconController>();
					if (!((Object)(object)component == (Object)null) && component.areaData != null && !dictionary.ContainsKey(component.areaData.areaID))
					{
						dictionary[component.areaData.areaID] = component;
					}
				}
			}
			Transform transform = q.roads.transform;
			int num = 0;
			int num2 = 0;
			foreach (KeyValuePair<int, QuickTravelAreaIconController> item in dictionary)
			{
				int key = item.Key;
				if (key < 79)
				{
					continue;
				}
				AreaData areaData = item.Value.areaData;
				for (int j = 0; j < areaData.connectAreaID.Count; j++)
				{
					int num3 = areaData.connectAreaID[j];
					if (num3 != key && (num3 < 79 || num3 >= key) && dictionary.TryGetValue(num3, out var value))
					{
						Vector3 localPosition = ((Component)item.Value).transform.localPosition;
						Vector3 localPosition2 = ((Component)value).transform.localPosition;
						if (RoadExists(transform, localPosition, localPosition2))
						{
							num2++;
						}
						else if (AddRoad(q, transform, localPosition, localPosition2, key + "_" + num3))
						{
							num++;
						}
					}
				}
			}
			_roadAdds = num;
			_roadsDone = true;
			MelonLogger.Msg("[DragonMapExpansion] QuickTravel roads: added=" + num + " already=" + num2 + " children=" + transform.childCount);
		}
		catch (Exception ex)
		{
			Err("EnsureRoads EX: " + ex.Message);
			_roadsDone = true;
		}
	}

	private static float AngleTo(Vector3 a, Vector3 b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return Mathf.Atan2(b.y - a.y, b.x - a.x) * 57.29578f;
	}

	private static bool SameAngle(float a, float b)
	{
		return Mathf.Abs(Mathf.DeltaAngle(a, b)) < 1.2f;
	}

	private static bool RoadExists(Transform roads, Vector3 a, Vector3 b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		float num = Vector3.Distance(a, b);
		float b2 = AngleTo(a, b);
		float b3 = AngleTo(b, a);
		for (int i = 0; i < roads.childCount; i++)
		{
			Transform child = roads.GetChild(i);
			if ((Object)(object)child == (Object)null)
			{
				continue;
			}
			Vector3 localPosition = child.localPosition;
			bool flag = Mathf.Abs(localPosition.x - a.x) < 0.35f && Mathf.Abs(localPosition.y - a.y) < 0.35f;
			bool flag2 = Mathf.Abs(localPosition.x - b.x) < 0.35f && Mathf.Abs(localPosition.y - b.y) < 0.35f;
			if (!flag && !flag2)
			{
				continue;
			}
			RectTransform component = ((Component)child).GetComponent<RectTransform>();
			if (!((Object)(object)component == (Object)null) && !(Mathf.Abs(component.sizeDelta.x - num) > 1.2f))
			{
				float z = child.localEulerAngles.z;
				if ((flag && SameAngle(z, b2)) || (flag2 && SameAngle(z, b3)))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool AddRoad(QuickTravelUIController q, Transform roads, Vector3 a, Vector3 b, string tag)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Transform obj = ((Il2CppObjectBase)Object.Instantiate<Transform>(roads.GetChild(0), roads)).Cast<Transform>();
			((Object)obj).name = "DragonQuickRoad_" + tag;
			obj.localScale = Vector3.one;
			obj.localRotation = Quaternion.Euler(0f, 0f, AngleTo(a, b));
			obj.localPosition = a;
			RectTransform component = ((Component)obj).GetComponent<RectTransform>();
			if ((Object)(object)component != (Object)null)
			{
				component.sizeDelta = new Vector2(Vector3.Distance(a, b), component.sizeDelta.y);
			}
			((Component)obj).gameObject.SetActive(true);
			return true;
		}
		catch (Exception ex)
		{
			Err("AddRoad EX: " + ex.Message);
			return false;
		}
	}
}
