using System;
using System.IO;
using System.Reflection;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

using Object = UnityEngine.Object;
using Random = System.Random;
using Type = System.Type;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
namespace DragonMapExpansion;

internal static class MapRuntime
{
	internal sealed class V2Area
	{
		public int SparseId;

		public int RuntimeId;

		public int Type;

		public int ForceId;

		public int StartLv;

		public int Skin;

		public int FlipX;

		public int X;

		public int Y;

		public string Name;

		public string Icon;

		public string Bg;

		public string Kind;

		public string Parent;

		public int[] Neighbors;
	}

	private sealed class HeroBoat
	{
		public GameObject Boat;

		public SpriteRenderer Renderer;

		public int Variant = -1;

		public GameObject HiddenSkeleton;

		public GameObject HiddenSimple;

		public bool OnSea;

		public float Facing = 1f;

		public float LastX;

		public float Scale = 0.24f;
	}

	private sealed class AmbientBoat
	{
		public GameObject Go;

		public SpriteRenderer Renderer;

		public float HomeX;

		public float HomeY;

		public float X;

		public float Y;

		public float TX;

		public float TY;

		public float Radius;

		public float Speed;

		public float Pause;

		public float Phase;

		public float Scale;

		public float Facing;

		public float Variant;

		public bool HasTarget;
	}

	internal static readonly V2Area[] V2Areas = new V2Area[41]
	{
		new V2Area
		{
			SparseId = 31249,
			RuntimeId = 79,
			Type = 0,
			ForceId = 31291,
			StartLv = 3,
			Skin = 2,
			FlipX = 1,
			X = -4880,
			Y = -5645,
			Name = "静江",
			Icon = "成都",
			Bg = "1",
			Kind = "city",
			Parent = "",
			Neighbors = new int[4] { 32, 80, 82, 116 }
		},
		new V2Area
		{
			SparseId = 31250,
			RuntimeId = 80,
			Type = 0,
			ForceId = 31291,
			StartLv = 2,
			Skin = 0,
			FlipX = -1,
			X = -615,
			Y = -5587,
			Name = "贺州",
			Icon = "晋阳",
			Bg = "1",
			Kind = "city",
			Parent = "",
			Neighbors = new int[4] { 79, 81, 83, 116 }
		},
		new V2Area
		{
			SparseId = 31251,
			RuntimeId = 81,
			Type = 0,
			ForceId = 31291,
			StartLv = 2,
			Skin = 3,
			FlipX = 1,
			X = 4238,
			Y = -6021,
			Name = "梧桐",
			Icon = "杭州",
			Bg = "1",
			Kind = "city",
			Parent = "",
			Neighbors = new int[5] { 80, 83, 84, 115, 117 }
		},
		new V2Area
		{
			SparseId = 31252,
			RuntimeId = 82,
			Type = 0,
			ForceId = 31291,
			StartLv = 3,
			Skin = 1,
			FlipX = 1,
			X = -6450,
			Y = -7590,
			Name = "端州",
			Icon = "江陵",
			Bg = "1",
			Kind = "city",
			Parent = "",
			Neighbors = new int[4] { 78, 79, 83, 86 }
		},
		new V2Area
		{
			SparseId = 31253,
			RuntimeId = 83,
			Type = 0,
			ForceId = 31291,
			StartLv = 4,
			Skin = 0,
			FlipX = 1,
			X = -1445,
			Y = -8822,
			Name = "南海",
			Icon = "扬州",
			Bg = "1",
			Kind = "city",
			Parent = "",
			Neighbors = new int[7] { 78, 80, 81, 82, 84, 85, 115 }
		},
		new V2Area
		{
			SparseId = 31254,
			RuntimeId = 84,
			Type = 0,
			ForceId = 31291,
			StartLv = 2,
			Skin = 2,
			FlipX = -1,
			X = 6969,
			Y = -6177,
			Name = "夷洲",
			Icon = "福州",
			Bg = "1",
			Kind = "city",
			Parent = "",
			Neighbors = new int[4] { 2, 81, 83, 115 }
		},
		new V2Area
		{
			SparseId = 31255,
			RuntimeId = 85,
			Type = 0,
			ForceId = 31291,
			StartLv = 2,
			Skin = 1,
			FlipX = 1,
			X = -3756,
			Y = -11154,
			Name = "珠崖",
			Icon = "应天",
			Bg = "1",
			Kind = "city",
			Parent = "",
			Neighbors = new int[4] { 83, 86, 116, 118 }
		},
		new V2Area
		{
			SparseId = 31256,
			RuntimeId = 86,
			Type = 0,
			ForceId = 31291,
			StartLv = 3,
			Skin = 2,
			FlipX = 1,
			X = -6429,
			Y = -9352,
			Name = "安南",
			Icon = "大理",
			Bg = "1",
			Kind = "city",
			Parent = "",
			Neighbors = new int[3] { 82, 85, 116 }
		},
		new V2Area
		{
			SparseId = 31257,
			RuntimeId = 87,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 0,
			FlipX = 1,
			X = -2252,
			Y = -6047,
			Name = "临桂",
			Icon = "村镇_4",
			Bg = "4",
			Kind = "village",
			Parent = "静江",
			Neighbors = new int[1] { 79 }
		},
		new V2Area
		{
			SparseId = 31258,
			RuntimeId = 88,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 0,
			FlipX = 1,
			X = -5970,
			Y = -5920,
			Name = "灵川",
			Icon = "村镇_0",
			Bg = "0",
			Kind = "village",
			Parent = "静江",
			Neighbors = new int[1] { 79 }
		},
		new V2Area
		{
			SparseId = 31259,
			RuntimeId = 89,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 1,
			FlipX = 1,
			X = -6470,
			Y = -4972,
			Name = "阳朔",
			Icon = "村镇_3",
			Bg = "3",
			Kind = "village",
			Parent = "静江",
			Neighbors = new int[1] { 79 }
		},
		new V2Area
		{
			SparseId = 31260,
			RuntimeId = 90,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 0,
			FlipX = 1,
			X = -1820,
			Y = -5460,
			Name = "临贺",
			Icon = "村镇_4",
			Bg = "4",
			Kind = "village",
			Parent = "贺州",
			Neighbors = new int[1] { 80 }
		},
		new V2Area
		{
			SparseId = 31261,
			RuntimeId = 91,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 3,
			FlipX = 1,
			X = -673,
			Y = -6432,
			Name = "富川",
			Icon = "村镇_6",
			Bg = "6",
			Kind = "village",
			Parent = "贺州",
			Neighbors = new int[2] { 80, 117 }
		},
		new V2Area
		{
			SparseId = 31262,
			RuntimeId = 92,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 1,
			FlipX = 1,
			X = -1372,
			Y = -4645,
			Name = "桂岭",
			Icon = "村镇_2",
			Bg = "2",
			Kind = "village",
			Parent = "贺州",
			Neighbors = new int[1] { 80 }
		},
		new V2Area
		{
			SparseId = 31263,
			RuntimeId = 93,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 2,
			FlipX = 1,
			X = 4963,
			Y = -5435,
			Name = "苍梧",
			Icon = "村镇_4",
			Bg = "4",
			Kind = "village",
			Parent = "梧桐",
			Neighbors = new int[1] { 81 }
		},
		new V2Area
		{
			SparseId = 31264,
			RuntimeId = 94,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 2,
			FlipX = 1,
			X = 2906,
			Y = -7193,
			Name = "戎城",
			Icon = "村镇_0",
			Bg = "0",
			Kind = "village",
			Parent = "梧桐",
			Neighbors = new int[1] { 81 }
		},
		new V2Area
		{
			SparseId = 31265,
			RuntimeId = 95,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 2,
			FlipX = 1,
			X = 451,
			Y = -6626,
			Name = "孟陵",
			Icon = "村镇_2",
			Bg = "2",
			Kind = "village",
			Parent = "梧桐",
			Neighbors = new int[1] { 81 }
		},
		new V2Area
		{
			SparseId = 31266,
			RuntimeId = 96,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 3,
			FlipX = 1,
			X = -6888,
			Y = -5802,
			Name = "高要",
			Icon = "村镇_4",
			Bg = "4",
			Kind = "village",
			Parent = "端州",
			Neighbors = new int[1] { 82 }
		},
		new V2Area
		{
			SparseId = 31267,
			RuntimeId = 97,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 3,
			FlipX = 1,
			X = -3623,
			Y = -6904,
			Name = "四会",
			Icon = "村镇_3",
			Bg = "3",
			Kind = "village",
			Parent = "端州",
			Neighbors = new int[1] { 82 }
		},
		new V2Area
		{
			SparseId = 31268,
			RuntimeId = 98,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 2,
			FlipX = 1,
			X = -1805,
			Y = -7934,
			Name = "番禺",
			Icon = "村镇_1",
			Bg = "1",
			Kind = "village",
			Parent = "南海",
			Neighbors = new int[1] { 83 }
		},
		new V2Area
		{
			SparseId = 31269,
			RuntimeId = 99,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 2,
			FlipX = 1,
			X = -1040,
			Y = -7298,
			Name = "增城",
			Icon = "村镇_4",
			Bg = "4",
			Kind = "village",
			Parent = "南海",
			Neighbors = new int[1] { 83 }
		},
		new V2Area
		{
			SparseId = 31270,
			RuntimeId = 100,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 0,
			FlipX = -1,
			X = -1000,
			Y = -8295,
			Name = "怀集镇",
			Icon = "村镇_6",
			Bg = "6",
			Kind = "village",
			Parent = "南海",
			Neighbors = new int[1] { 83 }
		},
		new V2Area
		{
			SparseId = 31271,
			RuntimeId = 101,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 0,
			FlipX = 1,
			X = -6883,
			Y = -8292,
			Name = "宋平",
			Icon = "村镇_4",
			Bg = "4",
			Kind = "village",
			Parent = "安南",
			Neighbors = new int[1] { 86 }
		},
		new V2Area
		{
			SparseId = 31272,
			RuntimeId = 102,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 1,
			FlipX = 1,
			X = -4239,
			Y = -8937,
			Name = "龙编",
			Icon = "村镇_3",
			Bg = "3",
			Kind = "village",
			Parent = "安南",
			Neighbors = new int[1] { 86 }
		},
		new V2Area
		{
			SparseId = 31273,
			RuntimeId = 103,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 3,
			FlipX = 1,
			X = -7080,
			Y = -7240,
			Name = "南定",
			Icon = "村镇_0",
			Bg = "0",
			Kind = "village",
			Parent = "安南",
			Neighbors = new int[1] { 86 }
		},
		new V2Area
		{
			SparseId = 31274,
			RuntimeId = 104,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 3,
			FlipX = 1,
			X = -4910,
			Y = -4730,
			Name = "兴安",
			Icon = "村镇_1",
			Bg = "1",
			Kind = "village",
			Parent = "静江",
			Neighbors = new int[1] { 79 }
		},
		new V2Area
		{
			SparseId = 31275,
			RuntimeId = 105,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 1,
			FlipX = 1,
			X = -3911,
			Y = -5451,
			Name = "永福",
			Icon = "村镇_6",
			Bg = "6",
			Kind = "village",
			Parent = "静江",
			Neighbors = new int[1] { 79 }
		},
		new V2Area
		{
			SparseId = 31276,
			RuntimeId = 106,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 1,
			FlipX = 1,
			X = 1037,
			Y = -5265,
			Name = "冯乘",
			Icon = "村镇_0",
			Bg = "0",
			Kind = "village",
			Parent = "贺州",
			Neighbors = new int[1] { 80 }
		},
		new V2Area
		{
			SparseId = 31277,
			RuntimeId = 107,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 2,
			FlipX = 1,
			X = 2798,
			Y = -5565,
			Name = "封阳",
			Icon = "村镇_3",
			Bg = "3",
			Kind = "village",
			Parent = "梧桐",
			Neighbors = new int[1] { 81 }
		},
		new V2Area
		{
			SparseId = 31278,
			RuntimeId = 108,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 3,
			FlipX = 1,
			X = -6293,
			Y = -6527,
			Name = "端溪",
			Icon = "村镇_0",
			Bg = "0",
			Kind = "village",
			Parent = "端州",
			Neighbors = new int[1] { 82 }
		},
		new V2Area
		{
			SparseId = 31279,
			RuntimeId = 109,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 0,
			FlipX = 1,
			X = -2825,
			Y = -7958,
			Name = "乐城",
			Icon = "村镇_1",
			Bg = "1",
			Kind = "village",
			Parent = "端州",
			Neighbors = new int[1] { 82 }
		},
		new V2Area
		{
			SparseId = 31280,
			RuntimeId = 110,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 0,
			FlipX = 1,
			X = -5760,
			Y = -8240,
			Name = "新会",
			Icon = "村镇_6",
			Bg = "6",
			Kind = "village",
			Parent = "端州",
			Neighbors = new int[1] { 82 }
		},
		new V2Area
		{
			SparseId = 31281,
			RuntimeId = 111,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 0,
			FlipX = 1,
			X = -2690,
			Y = -6933,
			Name = "东莞",
			Icon = "村镇_0",
			Bg = "0",
			Kind = "village",
			Parent = "南海",
			Neighbors = new int[1] { 83 }
		},
		new V2Area
		{
			SparseId = 31282,
			RuntimeId = 112,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 3,
			FlipX = 1,
			X = -2943,
			Y = -8870,
			Name = "新安",
			Icon = "村镇_3",
			Bg = "3",
			Kind = "village",
			Parent = "南海",
			Neighbors = new int[1] { 83 }
		},
		new V2Area
		{
			SparseId = 31283,
			RuntimeId = 113,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 1,
			FlipX = 1,
			X = -7298,
			Y = -9906,
			Name = "武宁",
			Icon = "村镇_1",
			Bg = "1",
			Kind = "village",
			Parent = "安南",
			Neighbors = new int[1] { 86 }
		},
		new V2Area
		{
			SparseId = 31284,
			RuntimeId = 114,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 0,
			FlipX = 1,
			X = -7040,
			Y = -8972,
			Name = "平道",
			Icon = "村镇_2",
			Bg = "2",
			Kind = "village",
			Parent = "安南",
			Neighbors = new int[1] { 86 }
		},
		new V2Area
		{
			SparseId = 31285,
			RuntimeId = 115,
			Type = 2,
			ForceId = 31291,
			StartLv = 1,
			Skin = 3,
			FlipX = 1,
			X = 342,
			Y = -7701,
			Name = "十三行",
			Icon = "普通门派",
			Bg = "1",
			Kind = "base",
			Parent = "",
			Neighbors = new int[3] { 81, 83, 84 }
		},
		new V2Area
		{
			SparseId = 31286,
			RuntimeId = 116,
			Type = 2,
			ForceId = 31291,
			StartLv = 1,
			Skin = 0,
			FlipX = 2,
			X = -4040,
			Y = -6190,
			Name = "血影楼",
			Icon = "普通门派",
			Bg = "1",
			Kind = "base",
			Parent = "",
			Neighbors = new int[4] { 79, 80, 85, 86 }
		},
		new V2Area
		{
			SparseId = 31287,
			RuntimeId = 117,
			Type = 2,
			ForceId = 31291,
			StartLv = 5,
			Skin = 3,
			FlipX = 1,
			X = 1623,
			Y = -6330,
			Name = "郢都",
			Icon = "京城",
			Bg = "1",
			Kind = "capital",
			Parent = "",
			Neighbors = new int[2] { 81, 91 }
		},
		new V2Area
		{
			SparseId = 31288,
			RuntimeId = 118,
			Type = 0,
			ForceId = 31291,
			StartLv = 3,
			Skin = 1,
			FlipX = 1,
			X = -4107,
			Y = -9747,
			Name = "雷州",
			Icon = "福州",
			Bg = "1",
			Kind = "city",
			Parent = "",
			Neighbors = new int[2] { 85, 119 }
		},
		new V2Area
		{
			SparseId = 31289,
			RuntimeId = 119,
			Type = 1,
			ForceId = 31291,
			StartLv = 0,
			Skin = 6,
			FlipX = 1,
			X = -4380,
			Y = -8032,
			Name = "博白",
			Icon = "村镇_6",
			Bg = "6",
			Kind = "village",
			Parent = "雷州",
			Neighbors = new int[1] { 118 }
		}
	};

	private const string V2LayoutMarker = "dragonmap_v2_layout_applied_v37";

	private const string ExtName = "DragonMapSouthExtension";

	internal const float OldW = 153.6f;

	private const float OldH = 86.4f;

	private const float HalfOldH = 43.2f;

	private const int ExtW = 10560;

	private const int ExtH = 11880;

	private const float ExtPpu = 68.75f;

	private const float ExtHWorld = 172.8f;

	private const float NewMapH = 172.8f;

	internal const float OldTopLocal = 43.2f;

	internal const float BottomLocal = -129.6f;

	private const float WideMapH = 259.2f;

	private const int MaskW = 1024;

	private const int MaskH = 609;

	private const float RefW = 2453f;

	private const float RefH = 1460f;

	private const float ExtMapPxH = 9144f;

	private static readonly int[] ModSparseBase = new int[1] { 31249 };

	private static readonly string[] NewNames = new string[25]
	{
		"静江", "贺州", "梧桐", "端州", "南海", "夷洲", "珠崖", "安南", "临桂", "灵川",
		"阳朔", "临贺", "富川", "桂岭", "苍梧", "戎城", "孟陵", "高要", "四会", "番禺",
		"增城", "怀集镇", "宋平", "龙编", "南定"
	};

	private static readonly string[][] OldEdges = new string[4][]
	{
		new string[2] { "静江", "32" },
		new string[2] { "端州", "78" },
		new string[2] { "南海", "78" },
		new string[2] { "夷洲", "2" }
	};

	private static Action<string> _info;

	private static Action<string> _error;

	private static byte[] _mask;

	private static byte[] _extPng;

	private static readonly System.Collections.Generic.Dictionary<string, byte[]> _boatPng = new System.Collections.Generic.Dictionary<string, byte[]>();

	private static Sprite _extSprite;

	private static readonly Sprite[] _boatSprites = (Sprite[])(object)new Sprite[4];

	private static Texture2D[] _boatTextures = (Texture2D[])(object)new Texture2D[4];

	private static Material _spriteMaterial;

	private static int _spriteLayerId;

	private static int _spriteLayer;

	private static int _spriteOrder;

	private static bool _resourcesReady;

	private static int _currentId;

	private static bool _expanded;

	private static bool _linksFixed;

	private static int _linksWaitLogs;

	private static int _tickErrors;

	private static int _wideDepth;

	private static float _wideSavedHeight;

	private static int _wideBmcId;

	private static readonly System.Collections.Generic.Dictionary<int, HeroBoat> _heroBoats = new System.Collections.Generic.Dictionary<int, HeroBoat>();

	private static readonly System.Collections.Generic.List<AmbientBoat> _ambient = new System.Collections.Generic.List<AmbientBoat>();

	private static readonly System.Collections.Generic.List<BigmapNpcController> _controllers = new System.Collections.Generic.List<BigmapNpcController>();

	private static readonly System.Collections.Generic.HashSet<int> _seen = new System.Collections.Generic.HashSet<int>();

	private static readonly Random _rng = new Random(775113);

	private static readonly float[][] AmbientHomes = new float[8][]
	{
		new float[2] { 1140f, 760f },
		new float[2] { 900f, 950f },
		new float[2] { 280f, 930f },
		new float[2] { 2000f, 520f },
		new float[2] { 1000f, 1200f },
		new float[2] { 1500f, 1000f },
		new float[2] { 2200f, 950f },
		new float[2] { 480f, 1000f }
	};

	public static bool ResourcesReady => _resourcesReady;

	public static bool MainMapExpanded => _expanded;

	internal static bool HasPlotFlag(WorldData wd, string key)
	{
		try
		{
			PlotEventLogData val = ((wd == null) ? null : wd.PlotEventLog);
			return val != null && val.HaveKey(key) && val.Get(key) == "1";
		}
		catch
		{
			return false;
		}
	}

	internal static void SetPlotFlag(WorldData wd, string key)
	{
		SetPlotValue(wd, key, "1");
	}

	internal static string GetPlotValue(WorldData wd, string key)
	{
		try
		{
			PlotEventLogData val = ((wd == null) ? null : wd.PlotEventLog);
			if (val != null && val.HaveKey(key))
			{
				return val.Get(key) ?? "";
			}
		}
		catch
		{
		}
		return null;
	}

	internal static void SetPlotValue(WorldData wd, string key, string value)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		try
		{
			if (wd != null && !string.IsNullOrEmpty(key))
			{
				if (wd.PlotEventLog == null)
				{
					wd.PlotEventLog = new PlotEventLogData();
				}
				PlotEventLogData plotEventLog = wd.PlotEventLog;
				if (plotEventLog.plotEventLogData == null)
				{
					plotEventLog.plotEventLogData = new Dictionary<string, string>();
				}
				PlotEventLogData val = plotEventLog.Set(key, value ?? "");
				if (val != null)
				{
					wd.PlotEventLog = val;
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] write plot flag " + key + " EX: " + ex.Message);
		}
	}

	private static bool ApplyV2Layout(WorldData wd, List<AreaData> areas, Dictionary<string, AreaData> byName, out string summary)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		bool flag = !HasPlotFlag(wd, "dragonmap_v2_layout_applied_v37");
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < V2Areas.Length; i++)
		{
			V2Area v2Area = V2Areas[i];
			if (!byName.TryGetValue(v2Area.Name, out var value))
			{
				num4++;
				continue;
			}
			if (value.bigMapPos == null)
			{
				value.bigMapPos = new BigMapPos();
			}
			float value2 = value.bigMapPos.x - (float)v2Area.X;
			float value3 = value.bigMapPos.y - (float)v2Area.Y;
			if (Math.Abs(value2) > 0.01f || Math.Abs(value3) > 0.01f || value.spriteName != v2Area.Icon || value.backgroundType != v2Area.Bg || value.backgroundSkinID != v2Area.Skin || value.xScale != (float)v2Area.FlipX)
			{
				if (Math.Abs(value2) > 0.01f || Math.Abs(value3) > 0.01f)
				{
					num++;
				}
				value.bigMapPos.x = v2Area.X;
				value.bigMapPos.y = v2Area.Y;
				value.spriteName = v2Area.Icon;
				value.backgroundType = v2Area.Bg;
				value.backgroundSkinID = v2Area.Skin;
				value.xScale = v2Area.FlipX;
				value.areaDetailDirty = true;
				value.areaInfoDirty = true;
			}
			if (flag)
			{
				if (value.belongForceID != v2Area.ForceId)
				{
					value.belongForceID = v2Area.ForceId;
					num2++;
					value.areaDetailDirty = true;
					value.areaInfoDirty = true;
				}
				if (value.areaStartLv != v2Area.StartLv)
				{
					value.areaStartLv = v2Area.StartLv;
					value.areaDetailDirty = true;
					value.areaInfoDirty = true;
				}
			}
			if (value.connectAreaID == null)
			{
				value.connectAreaID = new List<int>();
			}
			if (value.nearAreaID == null)
			{
				value.nearAreaID = new List<int>();
			}
			if (!flag)
			{
				continue;
			}
			bool flag2 = value.connectAreaID.Count == v2Area.Neighbors.Length;
			if (flag2)
			{
				for (int j = 0; j < v2Area.Neighbors.Length; j++)
				{
					if (value.connectAreaID[j] != v2Area.Neighbors[j])
					{
						flag2 = false;
						break;
					}
				}
			}
			if (!flag2)
			{
				value.connectAreaID.Clear();
				for (int k = 0; k < v2Area.Neighbors.Length; k++)
				{
					value.connectAreaID.Add(v2Area.Neighbors[k]);
				}
			}
		}
		if (num4 > 0)
		{
			summary = "waiting V2 areas missing=" + num4 + " total=" + (areas?.Count ?? (-1));
			return false;
		}
		if (flag)
		{
			System.Collections.Generic.HashSet<int> hashSet = new System.Collections.Generic.HashSet<int>();
			for (int l = 0; l < V2Areas.Length; l++)
			{
				hashSet.Add(V2Areas[l].RuntimeId);
			}
			if (wd.Forces != null)
			{
				for (int m = 0; m < wd.Forces.Count; m++)
				{
					ForceData val = wd.Forces[m];
					if (val == null || val.ownAreasID == null)
					{
						continue;
					}
					for (int num5 = val.ownAreasID.Count - 1; num5 >= 0; num5--)
					{
						if (hashSet.Contains(val.ownAreasID[num5]))
						{
							val.ownAreasID.RemoveAt(num5);
						}
					}
				}
			}
			for (int n = 0; n < V2Areas.Length; n++)
			{
				V2Area v2Area2 = V2Areas[n];
				if (byName.TryGetValue(v2Area2.Name, out var value4))
				{
					ForceData val2 = null;
					if (wd.ForcesDict != null)
					{
						wd.ForcesDict.TryGetValue(v2Area2.ForceId, out val2);
					}
					if (val2 == null)
					{
						summary = "waiting new force " + v2Area2.ForceId;
						return false;
					}
					if (val2.ownAreasID == null)
					{
						val2.ownAreasID = new List<int>();
					}
					if (!val2.ownAreasID.Contains(value4.areaID))
					{
						val2.ownAreasID.Add(value4.areaID);
					}
				}
			}
		}
		for (int num6 = 0; num6 < V2Areas.Length; num6++)
		{
			V2Area v2Area3 = V2Areas[num6];
			if (!byName.TryGetValue(v2Area3.Name, out var value5))
			{
				continue;
			}
			if (flag)
			{
				value5.nearAreaID.Clear();
			}
			for (int num7 = 0; num7 < v2Area3.Neighbors.Length; num7++)
			{
				AreaData val3 = FindAreaByRuntimeId(areas, v2Area3.Neighbors[num7]);
				if (val3 != null)
				{
					if (AddLink(value5, val3))
					{
						num3++;
					}
					if (!value5.nearAreaID.Contains(val3.areaID))
					{
						value5.nearAreaID.Add(val3.areaID);
					}
				}
			}
		}
		if (flag)
		{
			SetPlotFlag(wd, "dragonmap_v2_layout_applied_v37");
		}
		summary = "v2 layout applied: nodes=" + V2Areas.Length + " moved=" + num + " reassigned=" + num2 + " linkRefsAdded=" + num3 + (flag ? " initial=1" : " initial=0");
		return true;
	}

	private static AreaData FindAreaByRuntimeId(List<AreaData> areas, int id)
	{
		if (areas == null)
		{
			return null;
		}
		for (int i = 0; i < areas.Count; i++)
		{
			AreaData val = areas[i];
			if (val != null && val.areaID == id)
			{
				return val;
			}
		}
		return null;
	}

	internal static bool IsSouthernWater(float bigMapX, float bigMapY)
	{
		try
		{
			return IsSeaLocal(bigMapX / 100f, bigMapY / 100f);
		}
		catch
		{
			return false;
		}
	}

	public static void Init(MelonMod mod)
	{
		try
		{
			_info = delegate(string s)
			{
				MelonLogger.Msg("[DragonMapExpansion] " + s);
			};
		}
		catch
		{
			_info = delegate(string s)
			{
				MelonLogger.Msg(s);
			};
		}
		_error = delegate(string s)
		{
			MelonLogger.Error("[DragonMapExpansion] " + s);
		};
		try
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			_extPng = ReadRes(executingAssembly, "south_extension.png");
			_mask = ReadRes(executingAssembly, "sea_mask.bin");
			string[] array = new string[4] { "ship_player", "ship_junk", "ship_trader", "ship_sampan" };
			foreach (string text in array)
			{
				_boatPng[text] = ReadRes(executingAssembly, text + ".png");
			}
			_resourcesReady = _extPng != null && _mask != null && _mask.Length == 623616 && _boatPng.Count == 4;
			_info?.Invoke("resources: extPng=" + ((_extPng != null) ? _extPng.Length : 0) + " mask=" + ((_mask != null) ? _mask.Length : 0));
		}
		catch (Exception ex)
		{
			_error?.Invoke("Init resources EX: " + ex);
		}
	}

	private static byte[] ReadRes(Assembly asm, string suffix)
	{
		string[] manifestResourceNames = asm.GetManifestResourceNames();
		foreach (string text in manifestResourceNames)
		{
			if (!text.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			using Stream stream = asm.GetManifestResourceStream(text);
			using MemoryStream memoryStream = new MemoryStream();
			stream.CopyTo(memoryStream);
			return memoryStream.ToArray();
		}
		return null;
	}

	public static void ReportTickError(Exception ex)
	{
		_tickErrors++;
		if (_tickErrors <= 12)
		{
			_error?.Invoke("Tick EX #" + _tickErrors + ": " + ex);
		}
	}

	private static Sprite MakeSprite(byte[] png, float ppu, bool clamp, out Texture2D texture, float pivotY = 0.5f)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(2, 2, (TextureFormat)4, false);
		bool flag = false;
		try
		{
			flag = ImageConversion.LoadImage(val, png, false);
		}
		catch (Exception ex)
		{
			_error?.Invoke("LoadImage EX: " + ex.Message);
		}
		if (!flag)
		{
			_error?.Invoke("ImageConversion.LoadImage false for png len=" + png.Length);
			texture = null;
			return null;
		}
		((Object)val).name = "DragonMapExpansion_" + png.Length;
		((Texture)val).wrapMode = (TextureWrapMode)(clamp ? 1 : 1);
		((Texture)val).filterMode = (FilterMode)1;
		texture = val;
		Sprite obj = Sprite.Create(val, new Rect(0f, 0f, (float)((Texture)val).width, (float)((Texture)val).height), new Vector2(0.5f, pivotY), ppu);
		((Object)obj).name = ((Object)val).name + "_Sprite";
		return obj;
	}

	internal static void DeactivateForGate()
	{
		try
		{
			DestroyAmbient();
		}
		catch
		{
		}
		try
		{
			_heroBoats.Clear();
		}
		catch
		{
		}
		_expanded = false;
		_linksFixed = false;
		_linksWaitLogs = 0;
		_currentId = 0;
		_wideDepth = 0;
		_wideSavedHeight = 0f;
		_wideBmcId = 0;
		try
		{
			InnIconRepair.Reset();
		}
		catch
		{
		}
		try
		{
			MapClickRuntime.Reset();
		}
		catch
		{
		}
	}

	public static void OnBigMapInit(BigMapController bmc)
	{
		if ((Object)(object)bmc == (Object)null || !ExpansionGate.Active)
		{
			return;
		}
		try
		{
			int instanceID = ((Object)bmc).GetInstanceID();
			if (instanceID != _currentId)
			{
				_currentId = instanceID;
				_expanded = false;
				_linksFixed = false;
				_linksWaitLogs = 0;
				DestroyAmbient();
				_heroBoats.Clear();
				_wideDepth = 0;
				_wideSavedHeight = 0f;
				_wideBmcId = 0;
				try
				{
					InnIconRepair.Reset();
				}
				catch
				{
				}
				try
				{
					MapClickRuntime.Reset();
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		try
		{
			EnsureExpanded(bmc);
		}
		catch (Exception ex)
		{
			_error?.Invoke("EnsureExpanded EX: " + ex);
		}
	}

	internal static bool IsMainMap(BigMapController bmc)
	{
		try
		{
			return (Object)(object)bmc != (Object)null && ((Object)bmc).GetInstanceID() == _currentId;
		}
		catch
		{
			return false;
		}
	}

	public static void PushWideHeight(BigMapController bmc)
	{
		if (!ExpansionGate.Active || !_expanded || (Object)(object)bmc == (Object)null)
		{
			return;
		}
		try
		{
			if (((Object)bmc).GetInstanceID() == _currentId)
			{
				if (_wideDepth == 0)
				{
					_wideSavedHeight = bmc.bigMapHeight;
					_wideBmcId = _currentId;
					bmc.bigMapHeight = 259.2f;
				}
				_wideDepth++;
			}
		}
		catch
		{
		}
	}

	public static void PopWideHeight(BigMapController bmc)
	{
		if (_wideDepth <= 0)
		{
			return;
		}
		_wideDepth--;
		if (_wideDepth != 0)
		{
			return;
		}
		try
		{
			if ((Object)(object)bmc != (Object)null && ((Object)bmc).GetInstanceID() == _wideBmcId)
			{
				bmc.bigMapHeight = _wideSavedHeight;
			}
		}
		catch
		{
		}
	}

	internal static Vector3 ClampRoot(Vector3 origin, float scale, BigMapController bmc)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)bmc == (Object)null || scale <= 0.0001f)
		{
			return origin;
		}
		float num = bmc.rootHeight * 0.5f / scale;
		float num2 = bmc.bigMapWidth * 0.5f - bmc.rootWidth * 0.5f / scale;
		float num3 = -43.2f + num;
		float num4 = 129.6f - num;
		if (num3 > num4)
		{
			num3 = (num4 = (num3 + num4) * 0.5f);
		}
		return new Vector3((num2 > 0f) ? Mathf.Clamp(origin.x, 0f - num2, num2) : 0f, Mathf.Clamp(origin.y, num3, num4), origin.z);
	}

	private static void LateClamp(BigMapController bmc)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (_expanded && !((Object)(object)bmc == (Object)null) && !((Object)(object)bmc.bigmapRoot == (Object)null) && !bmc.bigMapControlAniming)
			{
				float scale = ((bmc.nowScale > 0.0001f) ? bmc.nowScale : 1f);
				Transform transform = bmc.bigmapRoot.transform;
				Vector3 localPosition = transform.localPosition;
				Vector3 val = ClampRoot(localPosition, scale, bmc);
				if (Mathf.Abs(localPosition.x - val.x) > 0.0005f || Mathf.Abs(localPosition.y - val.y) > 0.0005f)
				{
					val.z = localPosition.z;
					transform.localPosition = val;
				}
			}
		}
		catch
		{
		}
	}

	public static void Tick(int ambientCount, float boatScale)
	{
		if (!_resourcesReady || !ExpansionGate.Active)
		{
			return;
		}
		try
		{
			// v3.13.2 兜底：新游戏注入后若地图仍只建了原版图标，补一次完整重建。
			MapIconRepairRuntime.Tick();
		}
		catch
		{
		}
		BigMapController val = null;
		try
		{
			val = BigMapController.Instance;
		}
		catch
		{
		}
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		int num = 0;
		try
		{
			num = ((Object)val).GetInstanceID();
		}
		catch
		{
			return;
		}
		if (num != _currentId)
		{
			_currentId = num;
			_expanded = false;
			_linksFixed = false;
			_linksWaitLogs = 0;
			DestroyAmbient();
			_heroBoats.Clear();
			_wideDepth = 0;
			_wideSavedHeight = 0f;
			_wideBmcId = 0;
			try
			{
				InnIconRepair.Reset();
			}
			catch
			{
			}
			try
			{
				MapClickRuntime.Reset();
			}
			catch
			{
			}
			_error = delegate(string s)
			{
				MelonLogger.Error("[DragonMapExpansion] " + s);
			};
		}
		if (!_expanded)
		{
			EnsureExpanded(val);
		}
		if (_expanded && !_linksFixed)
		{
			EnsureLinks(val);
		}
		if (_expanded)
		{
			UpdateHeroBoats(val, boatScale);
		}
		if (_expanded)
		{
			UpdateAmbient(val, ambientCount, boatScale);
		}
		if (_expanded)
		{
			LateClamp(val);
		}
		if (_expanded)
		{
			InnIconRepair.Ensure(val);
		}
		if (_expanded)
		{
			MapClickRuntime.Tick(val);
		}
	}

	private static void EnforceSouthernCameraFollow(BigMapController bmc)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((Object)(object)bmc.playerArmy == (Object)null || (Object)(object)bmc.bigmapRoot == (Object)null)
			{
				return;
			}
			Vector3 localPosition = bmc.playerArmy.transform.localPosition;
			if (!(localPosition.y >= -80f))
			{
				float num = Mathf.Clamp(0f - localPosition.y, 0f, 129.6f);
				float num2 = Mathf.Clamp(0f - localPosition.x, -76.8f, 76.8f);
				Transform transform = bmc.bigmapRoot.transform;
				Vector3 localPosition2 = transform.localPosition;
				if (Math.Abs(localPosition2.y - num) > 0.005f || Math.Abs(localPosition2.x - num2) > 0.005f)
				{
					localPosition2.y = num;
					localPosition2.x = num2;
					transform.localPosition = localPosition2;
				}
			}
		}
		catch
		{
		}
	}

	private static void EnsureExpanded(BigMapController bmc)
	{
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)bmc == (Object)null || (Object)(object)bmc.bigmapRoot == (Object)null)
		{
			return;
		}
		if ((Object)(object)_extSprite == (Object)null)
		{
			float pivotY = 0.75f;
			_extSprite = MakeSprite(_extPng, 68.75f, clamp: true, out var _, pivotY);
			if ((Object)(object)_extSprite == (Object)null)
			{
				return;
			}
			_info?.Invoke("full-world v3 base sprite created " + 10560 + "x" + 11880 + " ppu=" + 68.75f + " pivotY=" + pivotY);
		}
		Transform transform = bmc.bigmapRoot.transform;
		if ((Object)(object)transform == (Object)null)
		{
			return;
		}
		try
		{
			Transform val = transform.Find("DragonMapSouthExtension");
			if ((Object)(object)val != (Object)null)
			{
				Object.Destroy((Object)(object)((Component)val).gameObject);
			}
		}
		catch
		{
		}
		GameObject bigmapSprite = bmc.bigmapSprite;
		SpriteRenderer val2 = (((Object)(object)bigmapSprite == (Object)null) ? null : bigmapSprite.GetComponent<SpriteRenderer>());
		if ((Object)(object)val2 != (Object)null)
		{
			_spriteMaterial = ((Renderer)val2).sharedMaterial;
			_spriteLayerId = ((Renderer)val2).sortingLayerID;
			_spriteLayer = bigmapSprite.layer;
			_spriteOrder = ((Renderer)val2).sortingOrder;
		}
		else
		{
			_spriteLayer = bmc.bigmapRoot.layer;
			_spriteOrder = 0;
		}
		if ((Object)(object)val2 == (Object)null)
		{
			_error?.Invoke("v3 full map: bigmapSprite SpriteRenderer missing");
			return;
		}
		val2.sprite = _extSprite;
		val2.color = Color.white;
		try
		{
			val2.drawMode = (SpriteDrawMode)0;
			val2.flipX = false;
			val2.flipY = false;
		}
		catch
		{
		}
		try
		{
			MapClickRuntime.EnsureHitArea(bmc, bigmapSprite, val2);
		}
		catch
		{
		}
		try
		{
			Transform val3 = transform.Find("BigMapWater2D");
			if ((Object)(object)val3 != (Object)null)
			{
				if (!((Component)val3).gameObject.activeSelf)
				{
					((Component)val3).gameObject.SetActive(true);
				}
				_info?.Invoke("v27 native water layer BigMapWater2D enabled");
			}
			else
			{
				_info?.Invoke("v27 WARNING BigMapWater2D missing");
			}
			Transform val4 = transform.Find("Water2D Surface");
			if ((Object)(object)val4 != (Object)null && !((Component)val4).gameObject.activeSelf)
			{
				((Component)val4).gameObject.SetActive(true);
			}
			Transform val5 = transform.Find("BigMapBorder");
			if ((Object)(object)val5 != (Object)null)
			{
				((Component)val5).gameObject.SetActive(false);
				_info?.Invoke("v27 old rectangle border BigMapBorder kept disabled");
			}
		}
		catch (Exception ex)
		{
			_info?.Invoke("v27 water layer setup: " + ex.Message);
		}
		try
		{
			bmc.bigMapHeight = 172.8f;
		}
		catch (Exception ex2)
		{
			_error?.Invoke("set bigMapHeight: " + ex2.Message);
		}
		_expanded = true;
		_ambient.Clear();
		_heroBoats.Clear();
		_linksFixed = false;
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		int num4 = -1;
		try
		{
			num = bmc.bigMapHeight;
			num2 = bmc.bigMapWidth;
			num3 = bmc.nowScale;
			num4 = ((bmc.areaIcons == null) ? (-1) : bmc.areaIcons.Count);
		}
		catch
		{
		}
		_info?.Invoke("v3 FULL base map replaced (no overlay layer): yRange=[" + -129.6f + "," + 43.2f + "], bigMapHeight=" + num + " (w=" + num2 + ", scale=" + num3 + ", areaIconsAtInit=" + num4 + ")");
		try
		{
			bmc.QuickFocusOnSelf();
		}
		catch (Exception ex3)
		{
			_info?.Invoke("QuickFocusOnSelf after expansion skipped: " + ex3.GetType().Name);
		}
	}

	private static void DestroyAmbient()
	{
		for (int i = 0; i < _ambient.Count; i++)
		{
			try
			{
				if (_ambient[i] != null && (Object)(object)_ambient[i].Go != (Object)null)
				{
					Object.Destroy((Object)(object)_ambient[i].Go);
				}
			}
			catch
			{
			}
		}
		_ambient.Clear();
	}

	private static bool IsSeaLocal(float localX, float localY)
	{
		if (_mask == null)
		{
			return false;
		}
		if (localY < -129.25f)
		{
			return false;
		}
		float num = localX * 100f;
		float num2 = localY * 100f;
		float num3 = (-4320f - num2) / 9144f;
		if (num3 < 0f || num3 >= 1f)
		{
			return false;
		}
		float num4 = (num + 7680f) / 15360f;
		if (num4 < 0f || num4 >= 1f)
		{
			return false;
		}
		int num5 = (int)(num4 * 1024f);
		int num6 = (int)(num3 * 609f);
		if (num5 < 0)
		{
			num5 = 0;
		}
		else if (num5 >= 1024)
		{
			num5 = 1023;
		}
		if (num6 < 0)
		{
			num6 = 0;
		}
		else if (num6 >= 609)
		{
			num6 = 608;
		}
		return _mask[num6 * 1024 + num5] != 0;
	}

	private static float RefXtoLocal(float rx)
	{
		return (rx / 2453f * 15360f - 7680f) / 100f;
	}

	private static float RefYtoLocal(float ry)
	{
		return (-4320f - ry / 1460f * 9144f) / 100f;
	}

	private static Sprite GetBoatSprite(int variant)
	{
		if (variant < 0 || variant > 3)
		{
			variant = 1;
		}
		if ((Object)(object)_boatSprites[variant] != (Object)null)
		{
			return _boatSprites[variant];
		}
		string text = variant switch
		{
			2 => "ship_trader", 
			1 => "ship_junk", 
			0 => "ship_player", 
			_ => "ship_sampan", 
		};
		if (!_boatPng.TryGetValue(text, out var value))
		{
			return null;
		}
		Texture2D texture;
		Sprite val = MakeSprite(value, 100f, clamp: true, out texture);
		_boatSprites[variant] = val;
		_boatTextures[variant] = texture;
		if ((Object)(object)val != (Object)null)
		{
			_info?.Invoke("boat sprite ready: " + text + " " + ((Texture)texture).width + "x" + ((Texture)texture).height);
		}
		return val;
	}

	private static SpriteRenderer AddBoat(string name, Transform parent, int layer, int variant, out GameObject go)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		go = new GameObject(name);
		go.layer = layer;
		Transform transform = go.transform;
		transform.SetParent(parent, false);
		transform.localPosition = new Vector3(0f, 0f, -0.05f);
		SpriteRenderer val = go.AddComponent<SpriteRenderer>();
		Sprite boatSprite = GetBoatSprite(variant);
		val.sprite = boatSprite;
		if ((Object)(object)_spriteMaterial != (Object)null)
		{
			((Renderer)val).sharedMaterial = _spriteMaterial;
		}
		((Renderer)val).sortingLayerID = _spriteLayerId;
		((Renderer)val).sortingOrder = _spriteOrder + 3;
		val.color = Color.white;
		return val;
	}

	private static void CollectControllers(BigMapController bmc)
	{
		_controllers.Clear();
		_seen.Clear();
		AddCtl(bmc.playerArmy);
		if (bmc.bigmapNormalNpcIcons != null)
		{
			for (int i = 0; i < bmc.bigmapNormalNpcIcons.Count; i++)
			{
				AddCtl(bmc.bigmapNormalNpcIcons[i]);
			}
		}
		if (bmc.bigmapTempNpcIcons != null)
		{
			for (int j = 0; j < bmc.bigmapTempNpcIcons.Count; j++)
			{
				AddCtl(bmc.bigmapTempNpcIcons[j]);
			}
		}
	}

	private static void AddCtl(GameObject go)
	{
		if ((Object)(object)go == (Object)null)
		{
			return;
		}
		BigmapNpcController component = go.GetComponent<BigmapNpcController>();
		if (!((Object)(object)component == (Object)null))
		{
			int instanceID;
			try
			{
				instanceID = ((Object)component).GetInstanceID();
			}
			catch
			{
				return;
			}
			if (_seen.Add(instanceID))
			{
				_controllers.Add(component);
			}
		}
	}

	private static void UpdateHeroBoats(BigMapController bmc, float boatScale)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		CollectControllers(bmc);
		for (int i = 0; i < _controllers.Count; i++)
		{
			BigmapNpcController val = _controllers[i];
			if ((Object)(object)val == (Object)null)
			{
				continue;
			}
			Transform transform = ((Component)val).transform;
			if ((Object)(object)transform == (Object)null)
			{
				continue;
			}
			Vector3 localPosition = transform.localPosition;
			bool num = IsSeaLocal(localPosition.x, localPosition.y);
			int instanceID = ((Object)val).GetInstanceID();
			_heroBoats.TryGetValue(instanceID, out var value);
			if (num)
			{
				if (value == null)
				{
					value = new HeroBoat();
					value.Scale = boatScale;
					HeroData heroData = val.heroData;
					int num2 = ((heroData == null) ? (-1) : heroData.heroID);
					value.Variant = ((num2 != 0) ? (1 + Math.Abs(num2) % 3) : 0);
					value.Renderer = AddBoat("DragonShip_" + ((num2 == 0) ? "Player" : num2.ToString()), transform, ((Component)val).gameObject.layer, value.Variant, out var go);
					value.Boat = go;
					value.LastX = localPosition.x;
					value.Facing = 1f;
					go.SetActive(false);
					_heroBoats[instanceID] = value;
				}
				if ((Object)(object)value.Boat != (Object)null && !value.Boat.activeSelf)
				{
					value.Boat.SetActive(true);
				}
				GameObject selfSkeleton = val.selfSkeleton;
				if ((Object)(object)selfSkeleton != (Object)null && selfSkeleton.activeSelf)
				{
					value.HiddenSkeleton = selfSkeleton;
					selfSkeleton.SetActive(false);
				}
				GameObject heroSimpleSprite = val.heroSimpleSprite;
				if ((Object)(object)heroSimpleSprite != (Object)null && heroSimpleSprite.activeSelf)
				{
					value.HiddenSimple = heroSimpleSprite;
					heroSimpleSprite.SetActive(false);
				}
				float num3 = localPosition.x - value.LastX;
				if (Math.Abs(num3) > 0.0003f)
				{
					value.Facing = ((num3 >= 0f) ? 1f : (-1f));
				}
				value.LastX = localPosition.x;
				if ((Object)(object)value.Boat != (Object)null)
				{
					float num4 = boatScale * ((value.Variant == 0) ? 1f : 0.92f);
					value.Boat.transform.localScale = new Vector3(num4 * value.Facing, num4, 1f);
					value.Boat.transform.localPosition = new Vector3(0f, 0f, -0.05f);
				}
				value.OnSea = true;
			}
			else
			{
				if (value == null || !value.OnSea)
				{
					continue;
				}
				if ((Object)(object)value.Boat != (Object)null && value.Boat.activeSelf)
				{
					value.Boat.SetActive(false);
				}
				if ((Object)(object)value.HiddenSkeleton != (Object)null)
				{
					try
					{
						if ((Object)(object)value.HiddenSkeleton != (Object)null)
						{
							value.HiddenSkeleton.SetActive(true);
						}
					}
					catch
					{
					}
					value.HiddenSkeleton = null;
				}
				if ((Object)(object)value.HiddenSimple != (Object)null)
				{
					try
					{
						if ((Object)(object)value.HiddenSimple != (Object)null)
						{
							value.HiddenSimple.SetActive(true);
						}
					}
					catch
					{
					}
					value.HiddenSimple = null;
				}
				value.OnSea = false;
			}
		}
	}

	private static void EnsureAmbient(BigMapController bmc, int count, float boatScale)
	{
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		if (_ambient.Count > 0 || (Object)(object)bmc.bigmapRoot == (Object)null)
		{
			return;
		}
		int num = Math.Min(Math.Max(count, 0), AmbientHomes.Length);
		Transform transform = bmc.bigmapRoot.transform;
		for (int i = 0; i < num; i++)
		{
			AmbientBoat ambientBoat = new AmbientBoat();
			ambientBoat.HomeX = RefXtoLocal(AmbientHomes[i][0]);
			ambientBoat.HomeY = RefYtoLocal(AmbientHomes[i][1]);
			ambientBoat.X = ambientBoat.HomeX;
			ambientBoat.Y = ambientBoat.HomeY;
			ambientBoat.Radius = 5.5f + (float)_rng.NextDouble() * 7.5f;
			ambientBoat.Speed = 0.3f + (float)_rng.NextDouble() * 0.38f;
			ambientBoat.Phase = (float)_rng.NextDouble() * 6.283f;
			ambientBoat.Variant = 1 + i % 3;
			ambientBoat.Scale = boatScale * (0.9f + 0.1f * (float)(i % 3));
			ambientBoat.Facing = 1f;
			GameObject val = new GameObject("DragonSeaBoat_" + i);
			val.layer = _spriteLayer;
			ambientBoat.Go = val;
			Transform transform2 = val.transform;
			transform2.SetParent(transform, false);
			ambientBoat.Renderer = val.AddComponent<SpriteRenderer>();
			Sprite boatSprite = GetBoatSprite((int)ambientBoat.Variant);
			ambientBoat.Renderer.sprite = boatSprite;
			if ((Object)(object)_spriteMaterial != (Object)null)
			{
				((Renderer)ambientBoat.Renderer).sharedMaterial = _spriteMaterial;
			}
			((Renderer)ambientBoat.Renderer).sortingLayerID = _spriteLayerId;
			((Renderer)ambientBoat.Renderer).sortingOrder = _spriteOrder + 3;
			ambientBoat.Renderer.color = Color.white;
			transform2.localScale = new Vector3(ambientBoat.Scale * ambientBoat.Facing, ambientBoat.Scale, 1f);
			transform2.localPosition = new Vector3(ambientBoat.X, ambientBoat.Y, -0.02f);
			for (int j = 0; j < 40; j++)
			{
				if (ambientBoat.HasTarget)
				{
					break;
				}
				PickTarget(ambientBoat);
			}
			_ambient.Add(ambientBoat);
		}
		if (_ambient.Count > 0)
		{
			_info?.Invoke("ambient sea boats created: " + _ambient.Count);
		}
	}

	private static void PickTarget(AmbientBoat b)
	{
		double num = _rng.NextDouble() * Math.PI * 2.0;
		double num2 = Math.Sqrt(_rng.NextDouble()) * (double)b.Radius;
		float num3 = b.HomeX + (float)(Math.Cos(num) * num2);
		float num4 = b.HomeY + (float)(Math.Sin(num) * num2);
		if (IsSeaLocal(num3, num4))
		{
			float localX = (b.X + num3) * 0.5f;
			float localY = (b.Y + num4) * 0.5f;
			if (IsSeaLocal(localX, localY))
			{
				b.TX = num3;
				b.TY = num4;
				b.HasTarget = true;
			}
		}
	}

	private static void UpdateAmbient(BigMapController bmc, int wantedCount, float boatScale)
	{
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		if (_ambient.Count == 0)
		{
			if (wantedCount > 0)
			{
				EnsureAmbient(bmc, wantedCount, boatScale);
			}
			return;
		}
		float num = Time.deltaTime;
		if (num > 0.1f)
		{
			num = 0.1f;
		}
		float unscaledTime = Time.unscaledTime;
		for (int i = 0; i < _ambient.Count; i++)
		{
			AmbientBoat ambientBoat = _ambient[i];
			if (ambientBoat == null || (Object)(object)ambientBoat.Go == (Object)null)
			{
				continue;
			}
			if (wantedCount <= i)
			{
				if (ambientBoat.Go.activeSelf)
				{
					ambientBoat.Go.SetActive(false);
				}
				continue;
			}
			if (!ambientBoat.Go.activeSelf)
			{
				ambientBoat.Go.SetActive(true);
			}
			if (!ambientBoat.HasTarget)
			{
				for (int j = 0; j < 12; j++)
				{
					if (ambientBoat.HasTarget)
					{
						break;
					}
					PickTarget(ambientBoat);
				}
			}
			if (ambientBoat.HasTarget)
			{
				if (ambientBoat.Pause > 0f)
				{
					ambientBoat.Pause -= num;
				}
				else
				{
					float num2 = ambientBoat.TX - ambientBoat.X;
					float num3 = ambientBoat.TY - ambientBoat.Y;
					float num4 = (float)Math.Sqrt(num2 * num2 + num3 * num3);
					if (num4 < 0.06f)
					{
						ambientBoat.HasTarget = false;
						ambientBoat.Pause = 0.3f + (float)_rng.NextDouble() * 2.2f;
					}
					else
					{
						float num5 = Math.Min(num4, ambientBoat.Speed * num);
						float num6 = ambientBoat.X + num2 / num4 * num5;
						float num7 = ambientBoat.Y + num3 / num4 * num5;
						if (IsSeaLocal(num6, num7))
						{
							ambientBoat.X = num6;
							ambientBoat.Y = num7;
							ambientBoat.Facing = ((num2 >= 0f) ? 1f : (-1f));
						}
						else
						{
							ambientBoat.HasTarget = false;
						}
					}
				}
			}
			float num8 = (float)Math.Sin(unscaledTime * 1.55f + ambientBoat.Phase) * 0.035f;
			ambientBoat.Go.transform.localPosition = new Vector3(ambientBoat.X, ambientBoat.Y + num8, -0.02f);
			ambientBoat.Go.transform.localScale = new Vector3(ambientBoat.Scale * ambientBoat.Facing, ambientBoat.Scale, 1f);
		}
	}

	private static void EnsureLinks(BigMapController bmc)
	{
		WorldData val = null;
		try
		{
			GameController instance = GameController.Instance;
			if ((Object)(object)instance != (Object)null)
			{
				val = instance.worldData;
			}
		}
		catch
		{
		}
		if (val == null)
		{
			return;
		}
		List<AreaData> areas = val.Areas;
		if (areas == null || areas.Count < 79 + V2Areas.Length)
		{
			if (_linksWaitLogs < 3)
			{
				_linksWaitLogs++;
				_info?.Invoke("waiting for WuMing area injection... areas=" + (areas?.Count ?? (-1)));
			}
			return;
		}
		Dictionary<string, AreaData> dictionary = new Dictionary<string, AreaData>();
		for (int i = 0; i < areas.Count; i++)
		{
			AreaData val2 = areas[i];
			if (val2 != null && !string.IsNullOrEmpty(val2.areaName) && !dictionary.ContainsKey(val2.areaName))
			{
				dictionary[val2.areaName] = val2;
			}
		}
		if (!ApplyV2Layout(val, areas, dictionary, out var summary))
		{
			if (_linksWaitLogs < 6)
			{
				_linksWaitLogs++;
				_info?.Invoke(summary);
			}
			return;
		}
		_linksFixed = true;
		try
		{
			NanChuRuntime.ApplyWorld(val);
		}
		catch
		{
		}
		try
		{
			ResourceCopyRuntime.EnsureCopiedResources("map-init");
		}
		catch
		{
		}
		try
		{
			SpecialHeroRuntime.ApplyPostInject();
		}
		catch
		{
		}
		_info?.Invoke("area graph/ownership v2.8 reconciled; areas=" + areas.Count + " newNodes=" + V2Areas.Length + " " + summary.Replace("v2 layout applied: nodes=" + V2Areas.Length + " ", ""));
	}

	private static bool AddLink(AreaData a, AreaData b)
	{
		bool result = false;
		if (a == null || b == null || a == b)
		{
			return false;
		}
		if (a.connectAreaID == null)
		{
			a.connectAreaID = new List<int>();
		}
		if (b.connectAreaID == null)
		{
			b.connectAreaID = new List<int>();
		}
		if (a.nearAreaID == null)
		{
			a.nearAreaID = new List<int>();
		}
		if (b.nearAreaID == null)
		{
			b.nearAreaID = new List<int>();
		}
		if (!a.connectAreaID.Contains(b.areaID))
		{
			a.connectAreaID.Add(b.areaID);
			result = true;
		}
		if (!b.connectAreaID.Contains(a.areaID))
		{
			b.connectAreaID.Add(a.areaID);
			result = true;
		}
		if (!a.nearAreaID.Contains(b.areaID))
		{
			a.nearAreaID.Add(b.areaID);
		}
		if (!b.nearAreaID.Contains(a.areaID))
		{
			b.nearAreaID.Add(a.areaID);
		}
		return result;
	}
}
