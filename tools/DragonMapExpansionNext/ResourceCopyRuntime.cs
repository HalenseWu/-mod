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

internal static class ResourceCopyRuntime
{
	internal sealed class V2ResourceCopy
	{
		public int RuntimeId;

		public int SourceId;

		public int TypeId;

		public int AreaId;

		public int X;

		public int Y;

		public string Name;

		public string Sprite;
	}

	internal const int NewIdBase = 1000;

	internal const int OwnerForceId = 31291;

	internal static readonly V2ResourceCopy[] Resources = new V2ResourceCopy[130]
	{
		new V2ResourceCopy
		{
			RuntimeId = 1000,
			SourceId = 0,
			TypeId = 1,
			AreaId = 85,
			X = -4054,
			Y = -11125,
			Name = "瓷窑",
			Sprite = "瓷窑"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1001,
			SourceId = 1,
			TypeId = 6,
			AreaId = 112,
			X = -2890,
			Y = -9334,
			Name = "农田",
			Sprite = "农田"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1002,
			SourceId = 2,
			TypeId = 14,
			AreaId = 108,
			X = -6743,
			Y = -6422,
			Name = "玉矿",
			Sprite = "玉矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1003,
			SourceId = 3,
			TypeId = 15,
			AreaId = 84,
			X = 7400,
			Y = -6349,
			Name = "甘泉",
			Sprite = "甘泉"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1004,
			SourceId = 4,
			TypeId = 9,
			AreaId = 117,
			X = 1802,
			Y = -6518,
			Name = "湖泽",
			Sprite = "湖泽"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1005,
			SourceId = 5,
			TypeId = 2,
			AreaId = 93,
			X = 4637,
			Y = -4785,
			Name = "绸缎",
			Sprite = "绸缎"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1006,
			SourceId = 6,
			TypeId = 9,
			AreaId = 80,
			X = -186,
			Y = -5753,
			Name = "湖泽",
			Sprite = "湖泽"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1007,
			SourceId = 7,
			TypeId = 8,
			AreaId = 106,
			X = 568,
			Y = -5084,
			Name = "果园",
			Sprite = "果园"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1008,
			SourceId = 8,
			TypeId = 1,
			AreaId = 107,
			X = 2608,
			Y = -6043,
			Name = "瓷窑",
			Sprite = "瓷窑"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1009,
			SourceId = 9,
			TypeId = 4,
			AreaId = 119,
			X = -4760,
			Y = -7622,
			Name = "银矿",
			Sprite = "银矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1010,
			SourceId = 10,
			TypeId = 9,
			AreaId = 108,
			X = -5889,
			Y = -6614,
			Name = "湖泽",
			Sprite = "湖泽"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1011,
			SourceId = 11,
			TypeId = 0,
			AreaId = 96,
			X = -7109,
			Y = -6252,
			Name = "茶山",
			Sprite = "茶山"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1012,
			SourceId = 12,
			TypeId = 14,
			AreaId = 119,
			X = -4807,
			Y = -7127,
			Name = "玉矿",
			Sprite = "玉矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1013,
			SourceId = 13,
			TypeId = 16,
			AreaId = 109,
			X = -2567,
			Y = -8107,
			Name = "药圃",
			Sprite = "药圃"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1014,
			SourceId = 14,
			TypeId = 10,
			AreaId = 105,
			X = -3801,
			Y = -4960,
			Name = "森林",
			Sprite = "森林"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1015,
			SourceId = 15,
			TypeId = 7,
			AreaId = 117,
			X = 1753,
			Y = -5839,
			Name = "牧场",
			Sprite = "牧场"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1016,
			SourceId = 16,
			TypeId = 3,
			AreaId = 84,
			X = 6218,
			Y = -6986,
			Name = "铜矿",
			Sprite = "铜矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1017,
			SourceId = 17,
			TypeId = 13,
			AreaId = 85,
			X = -5146,
			Y = -11800,
			Name = "铁矿",
			Sprite = "铁矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1018,
			SourceId = 18,
			TypeId = 5,
			AreaId = 85,
			X = -3457,
			Y = -11235,
			Name = "金矿",
			Sprite = "金矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1019,
			SourceId = 19,
			TypeId = 2,
			AreaId = 110,
			X = -6133,
			Y = -8455,
			Name = "绸缎",
			Sprite = "绸缎"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1020,
			SourceId = 20,
			TypeId = 12,
			AreaId = 85,
			X = -3981,
			Y = -10521,
			Name = "盐矿",
			Sprite = "盐矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1021,
			SourceId = 21,
			TypeId = 7,
			AreaId = 94,
			X = 2318,
			Y = -7689,
			Name = "牧场",
			Sprite = "牧场"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1022,
			SourceId = 22,
			TypeId = 14,
			AreaId = 100,
			X = -1372,
			Y = -8199,
			Name = "玉矿",
			Sprite = "玉矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1023,
			SourceId = 23,
			TypeId = 12,
			AreaId = 84,
			X = 6516,
			Y = -7253,
			Name = "盐矿",
			Sprite = "盐矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1024,
			SourceId = 24,
			TypeId = 9,
			AreaId = 94,
			X = 2387,
			Y = -7269,
			Name = "湖泽",
			Sprite = "湖泽"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1025,
			SourceId = 25,
			TypeId = 0,
			AreaId = 118,
			X = -4349,
			Y = -9423,
			Name = "茶山",
			Sprite = "茶山"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1026,
			SourceId = 26,
			TypeId = 6,
			AreaId = 92,
			X = -1004,
			Y = -4821,
			Name = "农田",
			Sprite = "农田"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1027,
			SourceId = 27,
			TypeId = 2,
			AreaId = 81,
			X = 3693,
			Y = -6140,
			Name = "绸缎",
			Sprite = "绸缎"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1028,
			SourceId = 28,
			TypeId = 9,
			AreaId = 81,
			X = 3733,
			Y = -5426,
			Name = "湖泽",
			Sprite = "湖泽"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1029,
			SourceId = 29,
			TypeId = 8,
			AreaId = 95,
			X = 468,
			Y = -6944,
			Name = "果园",
			Sprite = "果园"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1030,
			SourceId = 30,
			TypeId = 12,
			AreaId = 112,
			X = -2582,
			Y = -9110,
			Name = "盐矿",
			Sprite = "盐矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1031,
			SourceId = 31,
			TypeId = 1,
			AreaId = 107,
			X = 2985,
			Y = -6082,
			Name = "瓷窑",
			Sprite = "瓷窑"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1032,
			SourceId = 32,
			TypeId = 4,
			AreaId = 92,
			X = -1871,
			Y = -4578,
			Name = "银矿",
			Sprite = "银矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1033,
			SourceId = 33,
			TypeId = 10,
			AreaId = 111,
			X = -2504,
			Y = -6609,
			Name = "森林",
			Sprite = "森林"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1034,
			SourceId = 34,
			TypeId = 0,
			AreaId = 84,
			X = 7105,
			Y = -6816,
			Name = "茶山",
			Sprite = "茶山"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1035,
			SourceId = 35,
			TypeId = 16,
			AreaId = 82,
			X = -6323,
			Y = -7866,
			Name = "药圃",
			Sprite = "药圃"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1036,
			SourceId = 36,
			TypeId = 15,
			AreaId = 109,
			X = -3108,
			Y = -8042,
			Name = "甘泉",
			Sprite = "甘泉"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1037,
			SourceId = 37,
			TypeId = 6,
			AreaId = 85,
			X = -3690,
			Y = -11445,
			Name = "农田",
			Sprite = "农田"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1038,
			SourceId = 38,
			TypeId = 15,
			AreaId = 85,
			X = -5079,
			Y = -12108,
			Name = "甘泉",
			Sprite = "甘泉"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1039,
			SourceId = 39,
			TypeId = 7,
			AreaId = 102,
			X = -3940,
			Y = -9040,
			Name = "牧场",
			Sprite = "牧场"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1040,
			SourceId = 40,
			TypeId = 0,
			AreaId = 108,
			X = -5314,
			Y = -7086,
			Name = "茶山",
			Sprite = "茶山"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1041,
			SourceId = 41,
			TypeId = 12,
			AreaId = 98,
			X = -1703,
			Y = -8333,
			Name = "盐矿",
			Sprite = "盐矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1042,
			SourceId = 42,
			TypeId = 9,
			AreaId = 85,
			X = -3983,
			Y = -11559,
			Name = "湖泽",
			Sprite = "湖泽"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1043,
			SourceId = 43,
			TypeId = 15,
			AreaId = 110,
			X = -5283,
			Y = -7620,
			Name = "甘泉",
			Sprite = "甘泉"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1044,
			SourceId = 44,
			TypeId = 6,
			AreaId = 81,
			X = 4192,
			Y = -5605,
			Name = "农田",
			Sprite = "农田"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1045,
			SourceId = 45,
			TypeId = 9,
			AreaId = 87,
			X = -2820,
			Y = -5831,
			Name = "湖泽",
			Sprite = "湖泽"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1046,
			SourceId = 46,
			TypeId = 0,
			AreaId = 106,
			X = 1608,
			Y = -5530,
			Name = "茶山",
			Sprite = "茶山"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1047,
			SourceId = 47,
			TypeId = 13,
			AreaId = 94,
			X = 2631,
			Y = -6895,
			Name = "铁矿",
			Sprite = "铁矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1048,
			SourceId = 48,
			TypeId = 6,
			AreaId = 99,
			X = -1593,
			Y = -7240,
			Name = "农田",
			Sprite = "农田"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1049,
			SourceId = 49,
			TypeId = 9,
			AreaId = 119,
			X = -4799,
			Y = -8126,
			Name = "湖泽",
			Sprite = "湖泽"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1050,
			SourceId = 50,
			TypeId = 0,
			AreaId = 115,
			X = -179,
			Y = -7401,
			Name = "茶山",
			Sprite = "茶山"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1051,
			SourceId = 51,
			TypeId = 1,
			AreaId = 115,
			X = 1086,
			Y = -7986,
			Name = "瓷窑",
			Sprite = "瓷窑"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1052,
			SourceId = 52,
			TypeId = 3,
			AreaId = 103,
			X = -7414,
			Y = -6917,
			Name = "铜矿",
			Sprite = "铜矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1053,
			SourceId = 53,
			TypeId = 13,
			AreaId = 118,
			X = -3752,
			Y = -9703,
			Name = "铁矿",
			Sprite = "铁矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1054,
			SourceId = 54,
			TypeId = 17,
			AreaId = 91,
			X = -1065,
			Y = -6566,
			Name = "灵谷",
			Sprite = "灵谷"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1055,
			SourceId = 55,
			TypeId = 15,
			AreaId = 95,
			X = 121,
			Y = -6818,
			Name = "甘泉",
			Sprite = "甘泉"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1056,
			SourceId = 56,
			TypeId = 3,
			AreaId = 79,
			X = -5005,
			Y = -5263,
			Name = "铜矿",
			Sprite = "铜矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1057,
			SourceId = 57,
			TypeId = 0,
			AreaId = 99,
			X = -1351,
			Y = -6960,
			Name = "茶山",
			Sprite = "茶山"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1058,
			SourceId = 58,
			TypeId = 7,
			AreaId = 86,
			X = -6240,
			Y = -8832,
			Name = "牧场",
			Sprite = "牧场"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1059,
			SourceId = 59,
			TypeId = 3,
			AreaId = 86,
			X = -6539,
			Y = -8870,
			Name = "铜矿",
			Sprite = "铜矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1060,
			SourceId = 60,
			TypeId = 4,
			AreaId = 91,
			X = -294,
			Y = -6626,
			Name = "银矿",
			Sprite = "银矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1061,
			SourceId = 61,
			TypeId = 10,
			AreaId = 84,
			X = 6895,
			Y = -7130,
			Name = "森林",
			Sprite = "森林"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1062,
			SourceId = 62,
			TypeId = 13,
			AreaId = 81,
			X = 3862,
			Y = -5795,
			Name = "铁矿",
			Sprite = "铁矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1063,
			SourceId = 63,
			TypeId = 15,
			AreaId = 93,
			X = 5045,
			Y = -4950,
			Name = "甘泉",
			Sprite = "甘泉"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1064,
			SourceId = 64,
			TypeId = 17,
			AreaId = 89,
			X = -6886,
			Y = -5069,
			Name = "灵谷",
			Sprite = "灵谷"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1065,
			SourceId = 65,
			TypeId = 11,
			AreaId = 89,
			X = -6295,
			Y = -5089,
			Name = "古木",
			Sprite = "古木"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1066,
			SourceId = 66,
			TypeId = 5,
			AreaId = 117,
			X = 1590,
			Y = -6586,
			Name = "金矿",
			Sprite = "金矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1067,
			SourceId = 67,
			TypeId = 10,
			AreaId = 99,
			X = -719,
			Y = -7564,
			Name = "森林",
			Sprite = "森林"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1068,
			SourceId = 68,
			TypeId = 7,
			AreaId = 98,
			X = -1996,
			Y = -8195,
			Name = "牧场",
			Sprite = "牧场"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1069,
			SourceId = 69,
			TypeId = 1,
			AreaId = 87,
			X = -1767,
			Y = -6297,
			Name = "瓷窑",
			Sprite = "瓷窑"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1070,
			SourceId = 70,
			TypeId = 4,
			AreaId = 117,
			X = 1192,
			Y = -6040,
			Name = "银矿",
			Sprite = "银矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1071,
			SourceId = 71,
			TypeId = 15,
			AreaId = 107,
			X = 2914,
			Y = -4830,
			Name = "甘泉",
			Sprite = "甘泉"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1072,
			SourceId = 72,
			TypeId = 16,
			AreaId = 85,
			X = -4430,
			Y = -11212,
			Name = "药圃",
			Sprite = "药圃"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1073,
			SourceId = 73,
			TypeId = 10,
			AreaId = 82,
			X = -6497,
			Y = -7066,
			Name = "森林",
			Sprite = "森林"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1074,
			SourceId = 74,
			TypeId = 6,
			AreaId = 83,
			X = -1979,
			Y = -8628,
			Name = "农田",
			Sprite = "农田"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1075,
			SourceId = 75,
			TypeId = 0,
			AreaId = 97,
			X = -3239,
			Y = -7266,
			Name = "茶山",
			Sprite = "茶山"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1076,
			SourceId = 76,
			TypeId = 15,
			AreaId = 100,
			X = -863,
			Y = -8739,
			Name = "甘泉",
			Sprite = "甘泉"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1077,
			SourceId = 77,
			TypeId = 8,
			AreaId = 99,
			X = -1262,
			Y = -7502,
			Name = "果园",
			Sprite = "果园"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1078,
			SourceId = 78,
			TypeId = 3,
			AreaId = 105,
			X = -3464,
			Y = -5380,
			Name = "铜矿",
			Sprite = "铜矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1079,
			SourceId = 79,
			TypeId = 12,
			AreaId = 96,
			X = -7283,
			Y = -5716,
			Name = "盐矿",
			Sprite = "盐矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1080,
			SourceId = 80,
			TypeId = 16,
			AreaId = 84,
			X = 6648,
			Y = -6203,
			Name = "药圃",
			Sprite = "药圃"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1081,
			SourceId = 81,
			TypeId = 10,
			AreaId = 115,
			X = 301,
			Y = -8128,
			Name = "森林",
			Sprite = "森林"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1082,
			SourceId = 82,
			TypeId = 16,
			AreaId = 114,
			X = -7247,
			Y = -9356,
			Name = "药圃",
			Sprite = "药圃"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1083,
			SourceId = 83,
			TypeId = 11,
			AreaId = 103,
			X = -7195,
			Y = -7646,
			Name = "古木",
			Sprite = "古木"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1084,
			SourceId = 84,
			TypeId = 3,
			AreaId = 82,
			X = -6084,
			Y = -7658,
			Name = "铜矿",
			Sprite = "铜矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1085,
			SourceId = 85,
			TypeId = 15,
			AreaId = 102,
			X = -4999,
			Y = -8712,
			Name = "甘泉",
			Sprite = "甘泉"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1086,
			SourceId = 86,
			TypeId = 11,
			AreaId = 87,
			X = -2037,
			Y = -6446,
			Name = "古木",
			Sprite = "古木"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1087,
			SourceId = 87,
			TypeId = 13,
			AreaId = 91,
			X = -834,
			Y = -6131,
			Name = "铁矿",
			Sprite = "铁矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1088,
			SourceId = 88,
			TypeId = 3,
			AreaId = 117,
			X = 1386,
			Y = -6524,
			Name = "铜矿",
			Sprite = "铜矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1089,
			SourceId = 89,
			TypeId = 1,
			AreaId = 94,
			X = 2879,
			Y = -6648,
			Name = "瓷窑",
			Sprite = "瓷窑"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1090,
			SourceId = 90,
			TypeId = 4,
			AreaId = 82,
			X = -6744,
			Y = -7498,
			Name = "银矿",
			Sprite = "银矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1091,
			SourceId = 91,
			TypeId = 12,
			AreaId = 86,
			X = -6048,
			Y = -9291,
			Name = "盐矿",
			Sprite = "盐矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1092,
			SourceId = 92,
			TypeId = 7,
			AreaId = 101,
			X = -7283,
			Y = -8242,
			Name = "牧场",
			Sprite = "牧场"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1093,
			SourceId = 93,
			TypeId = 4,
			AreaId = 102,
			X = -4713,
			Y = -8822,
			Name = "银矿",
			Sprite = "银矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1094,
			SourceId = 94,
			TypeId = 16,
			AreaId = 117,
			X = 1468,
			Y = -7010,
			Name = "药圃",
			Sprite = "药圃"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1095,
			SourceId = 95,
			TypeId = 3,
			AreaId = 115,
			X = 43,
			Y = -7834,
			Name = "铜矿",
			Sprite = "铜矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1096,
			SourceId = 96,
			TypeId = 12,
			AreaId = 113,
			X = -7036,
			Y = -9935,
			Name = "盐矿",
			Sprite = "盐矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1097,
			SourceId = 97,
			TypeId = 0,
			AreaId = 119,
			X = -4095,
			Y = -8257,
			Name = "茶山",
			Sprite = "茶山"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1098,
			SourceId = 98,
			TypeId = 12,
			AreaId = 93,
			X = 4526,
			Y = -5280,
			Name = "盐矿",
			Sprite = "盐矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1099,
			SourceId = 99,
			TypeId = 13,
			AreaId = 85,
			X = -4380,
			Y = -11716,
			Name = "铁矿",
			Sprite = "铁矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1100,
			SourceId = 100,
			TypeId = 6,
			AreaId = 101,
			X = -6523,
			Y = -8400,
			Name = "农田",
			Sprite = "农田"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1101,
			SourceId = 101,
			TypeId = 12,
			AreaId = 112,
			X = -3223,
			Y = -9237,
			Name = "盐矿",
			Sprite = "盐矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1102,
			SourceId = 102,
			TypeId = 5,
			AreaId = 117,
			X = 2149,
			Y = -6296,
			Name = "金矿",
			Sprite = "金矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1103,
			SourceId = 103,
			TypeId = 3,
			AreaId = 110,
			X = -5505,
			Y = -8533,
			Name = "铜矿",
			Sprite = "铜矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1104,
			SourceId = 104,
			TypeId = 6,
			AreaId = 84,
			X = 6072,
			Y = -7536,
			Name = "农田",
			Sprite = "农田"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1105,
			SourceId = 105,
			TypeId = 17,
			AreaId = 86,
			X = -6747,
			Y = -9352,
			Name = "灵谷",
			Sprite = "灵谷"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1106,
			SourceId = 106,
			TypeId = 6,
			AreaId = 114,
			X = -7395,
			Y = -9111,
			Name = "农田",
			Sprite = "农田"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1107,
			SourceId = 107,
			TypeId = 9,
			AreaId = 113,
			X = -7591,
			Y = -10000,
			Name = "湖泽",
			Sprite = "湖泽"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1108,
			SourceId = 108,
			TypeId = 6,
			AreaId = 85,
			X = -4594,
			Y = -12156,
			Name = "农田",
			Sprite = "农田"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1109,
			SourceId = 109,
			TypeId = 1,
			AreaId = 93,
			X = 4164,
			Y = -4950,
			Name = "瓷窑",
			Sprite = "瓷窑"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1110,
			SourceId = 110,
			TypeId = 16,
			AreaId = 115,
			X = 654,
			Y = -7948,
			Name = "药圃",
			Sprite = "药圃"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1111,
			SourceId = 111,
			TypeId = 10,
			AreaId = 119,
			X = -4232,
			Y = -7492,
			Name = "森林",
			Sprite = "森林"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1112,
			SourceId = 112,
			TypeId = 12,
			AreaId = 90,
			X = -1512,
			Y = -5700,
			Name = "盐矿",
			Sprite = "盐矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1113,
			SourceId = 113,
			TypeId = 4,
			AreaId = 110,
			X = -5131,
			Y = -8264,
			Name = "银矿",
			Sprite = "银矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1114,
			SourceId = 114,
			TypeId = 7,
			AreaId = 102,
			X = -4904,
			Y = -9339,
			Name = "牧场",
			Sprite = "牧场"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1115,
			SourceId = 115,
			TypeId = 15,
			AreaId = 118,
			X = -4364,
			Y = -10168,
			Name = "甘泉",
			Sprite = "甘泉"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1116,
			SourceId = 116,
			TypeId = 9,
			AreaId = 79,
			X = -4471,
			Y = -5795,
			Name = "湖泽",
			Sprite = "湖泽"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1117,
			SourceId = 117,
			TypeId = 0,
			AreaId = 104,
			X = -4451,
			Y = -4715,
			Name = "茶山",
			Sprite = "茶山"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1118,
			SourceId = 118,
			TypeId = 13,
			AreaId = 116,
			X = -3926,
			Y = -6522,
			Name = "铁矿",
			Sprite = "铁矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1119,
			SourceId = 119,
			TypeId = 16,
			AreaId = 118,
			X = -4183,
			Y = -10347,
			Name = "药圃",
			Sprite = "药圃"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1120,
			SourceId = 120,
			TypeId = 1,
			AreaId = 106,
			X = 1171,
			Y = -5688,
			Name = "瓷窑",
			Sprite = "瓷窑"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1121,
			SourceId = 121,
			TypeId = 3,
			AreaId = 85,
			X = -4893,
			Y = -12443,
			Name = "铜矿",
			Sprite = "铜矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1122,
			SourceId = 122,
			TypeId = 10,
			AreaId = 108,
			X = -5706,
			Y = -6979,
			Name = "森林",
			Sprite = "森林"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1123,
			SourceId = 123,
			TypeId = 7,
			AreaId = 116,
			X = -3559,
			Y = -6280,
			Name = "牧场",
			Sprite = "牧场"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1124,
			SourceId = 124,
			TypeId = 13,
			AreaId = 111,
			X = -3000,
			Y = -6811,
			Name = "铁矿",
			Sprite = "铁矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1125,
			SourceId = 125,
			TypeId = 12,
			AreaId = 83,
			X = -1795,
			Y = -8911,
			Name = "盐矿",
			Sprite = "盐矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1126,
			SourceId = 126,
			TypeId = 4,
			AreaId = 84,
			X = 6712,
			Y = -6704,
			Name = "银矿",
			Sprite = "银矿"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1127,
			SourceId = 127,
			TypeId = 6,
			AreaId = 107,
			X = 2640,
			Y = -6294,
			Name = "农田",
			Sprite = "农田"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1128,
			SourceId = 128,
			TypeId = 0,
			AreaId = 95,
			X = 726,
			Y = -6810,
			Name = "茶山",
			Sprite = "茶山"
		},
		new V2ResourceCopy
		{
			RuntimeId = 1129,
			SourceId = 129,
			TypeId = 1,
			AreaId = 107,
			X = 2339,
			Y = -5519,
			Name = "瓷窑",
			Sprite = "瓷窑"
		}
	};

	private const int NeutralForceId = -99;

	private static int _loggedCount = -1;

	private static int _loggedForcedCount = -1;

	private static string _lastWait;

	internal static void EnsureCopiedResources(string tag)
	{
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Expected O, but got Unknown
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Expected O, but got Unknown
		try
		{
			GameDataController instance = GameDataController.Instance;
			GameController instance2 = GameController.Instance;
			WorldData val = (((Object)(object)instance2 == (Object)null) ? null : instance2.worldData);
			if (val == null || val.ResourcePoints == null || val.ResourcePoints.Count == 0)
			{
				return;
			}
			ResourcePointFixRuntime.NormalizeNativeResourceOwners(val);
			ForceData val2 = FindForce(val, 31291);
			if (val2 == null)
			{
				if (_lastWait != "force")
				{
					_lastWait = "force";
					MelonLogger.Msg("[DragonMapExpansion] southern resource copies waiting for force " + 31291 + " (" + tag + ")");
				}
				return;
			}
			List<ResourcePointData> resourcePoints = val.ResourcePoints;
			if (val.resourcePointDict == null)
			{
				val.resourcePointDict = new Dictionary<int, ResourcePointData>();
			}
			Dictionary<int, ResourcePointData> dictionary = new Dictionary<int, ResourcePointData>();
			Dictionary<int, ResourcePointData> dictionary2 = new Dictionary<int, ResourcePointData>();
			for (int i = 0; i < resourcePoints.Count; i++)
			{
				ResourcePointData val3 = resourcePoints[i];
				if (val3 == null)
				{
					continue;
				}
				if (!dictionary.ContainsKey(val3.resourcePointID))
				{
					dictionary[val3.resourcePointID] = val3;
					if (!val.resourcePointDict.ContainsKey(val3.resourcePointID))
					{
						val.resourcePointDict[val3.resourcePointID] = val3;
					}
				}
				if (val3.resourcePointID >= 0 && val3.resourcePointID < 1000)
				{
					dictionary2[val3.resourcePointID] = val3;
				}
			}
			if (val.resourcePointDict.Count > dictionary.Count)
			{
				var enumerator = val.resourcePointDict.GetEnumerator();
				while (enumerator.MoveNext())
				{
					KeyValuePair<int, ResourcePointData> current = enumerator.Current;
					if (current.Value != null && !dictionary.ContainsKey(current.Key))
					{
						dictionary[current.Key] = current.Value;
						if (!resourcePoints.Contains(current.Value))
						{
							resourcePoints.Add(current.Value);
						}
					}
				}
			}
			Dictionary<int, AreaData> dictionary3 = new Dictionary<int, AreaData>();
			if (val.Areas != null)
			{
				for (int j = 0; j < val.Areas.Count; j++)
				{
					AreaData val4 = val.Areas[j];
					if (val4 != null)
					{
						dictionary3[val4.areaID] = val4;
					}
				}
			}
			if (val2.ownResourcePointsID == null)
			{
				val2.ownResourcePointsID = new List<int>();
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			for (int k = 0; k < Resources.Length; k++)
			{
				V2ResourceCopy v2ResourceCopy = Resources[k];
				dictionary.TryGetValue(v2ResourceCopy.RuntimeId, out var value);
				if (value == null)
				{
					if (!dictionary2.TryGetValue(v2ResourceCopy.SourceId, out var value2) || value2 == null)
					{
						num4++;
						continue;
					}
					value = ((Il2CppObjectBase)value2.Clone()).Cast<ResourcePointData>();
					if (value == null)
					{
						num4++;
						continue;
					}
					value.resourcePointID = v2ResourceCopy.RuntimeId;
					value.resourcePointTypeID = v2ResourceCopy.TypeId;
					value.resourcePointName = v2ResourceCopy.Name;
					value.spriteName = v2ResourceCopy.Sprite;
					value.bigMapPos = new BigMapPos();
					value.bigMapPos.x = v2ResourceCopy.X;
					value.bigMapPos.y = v2ResourceCopy.Y;
					value.belongForceID = 31291;
					value.connectAreaID = v2ResourceCopy.AreaId;
					value.thisMonthExplored = false;
					value.resourcePointDetailDirty = true;
					value.resourcePointIconDirty = true;
					resourcePoints.Add(value);
					val.resourcePointDict[v2ResourceCopy.RuntimeId] = value;
					dictionary[v2ResourceCopy.RuntimeId] = value;
					num++;
				}
				else
				{
					bool flag = false;
					if (value.bigMapPos == null)
					{
						value.bigMapPos = new BigMapPos();
						flag = true;
					}
					if (Math.Abs(value.bigMapPos.x - (float)v2ResourceCopy.X) > 0.01f || Math.Abs(value.bigMapPos.y - (float)v2ResourceCopy.Y) > 0.01f)
					{
						value.bigMapPos.x = v2ResourceCopy.X;
						value.bigMapPos.y = v2ResourceCopy.Y;
						flag = true;
					}
					if (value.resourcePointTypeID != v2ResourceCopy.TypeId)
					{
						value.resourcePointTypeID = v2ResourceCopy.TypeId;
						flag = true;
					}
					if (value.resourcePointName != v2ResourceCopy.Name)
					{
						value.resourcePointName = v2ResourceCopy.Name;
						flag = true;
					}
					if (value.spriteName != v2ResourceCopy.Sprite)
					{
						value.spriteName = v2ResourceCopy.Sprite;
						flag = true;
					}
					if (value.connectAreaID != v2ResourceCopy.AreaId)
					{
						value.connectAreaID = v2ResourceCopy.AreaId;
						flag = true;
					}
					if (!val.resourcePointDict.ContainsKey(v2ResourceCopy.RuntimeId))
					{
						val.resourcePointDict[v2ResourceCopy.RuntimeId] = value;
					}
					if (flag)
					{
						value.resourcePointDetailDirty = true;
						value.resourcePointIconDirty = true;
						num2++;
					}
				}
				if (value.belongForceID == -99)
				{
					value.belongForceID = 31291;
					value.resourcePointDetailDirty = true;
					value.resourcePointIconDirty = true;
					num3++;
				}
				if (value.belongForceID == 31291 && !val2.ownResourcePointsID.Contains(v2ResourceCopy.RuntimeId))
				{
					val2.ownResourcePointsID.Add(v2ResourceCopy.RuntimeId);
					num3++;
				}
				else if (value.belongForceID != 31291 && val2.ownResourcePointsID.Contains(v2ResourceCopy.RuntimeId))
				{
					val2.ownResourcePointsID.Remove(v2ResourceCopy.RuntimeId);
				}
				AreaData value3 = null;
				dictionary3.TryGetValue(v2ResourceCopy.AreaId, out value3);
				if (value3 != null)
				{
					if (value3.connectResourcePointID == null)
					{
						value3.connectResourcePointID = new List<int>();
					}
					if (!value3.connectResourcePointID.Contains(v2ResourceCopy.RuntimeId))
					{
						value3.connectResourcePointID.Add(v2ResourceCopy.RuntimeId);
					}
				}
				else
				{
					num5++;
				}
			}
			foreach (KeyValuePair<int, AreaData> item in dictionary3)
			{
				AreaData value4 = item.Value;
				if (value4 == null || value4.connectResourcePointID == null)
				{
					continue;
				}
				bool flag2 = false;
				for (int l = 0; l < Resources.Length; l++)
				{
					if (Resources[l].AreaId == value4.areaID)
					{
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					continue;
				}
				for (int num6 = value4.connectResourcePointID.Count - 1; num6 >= 0; num6--)
				{
					int num7 = value4.connectResourcePointID[num6];
					if (num7 >= 1000 && num7 < 1000 + Resources.Length)
					{
						value4.connectResourcePointID.RemoveAt(num6);
					}
				}
			}
			if ((Object)(object)instance != (Object)null && instance.resourcePointDataBase != null)
			{
				for (int m = 0; m < Resources.Length; m++)
				{
					V2ResourceCopy v2ResourceCopy2 = Resources[m];
					if (instance.resourcePointDataBase.ContainsKey(v2ResourceCopy2.RuntimeId))
					{
						continue;
					}
					dictionary.TryGetValue(v2ResourceCopy2.RuntimeId, out var value5);
					if (value5 != null)
					{
						ResourcePointData val5 = ((Il2CppObjectBase)value5.Clone()).Cast<ResourcePointData>();
						if (val5 != null)
						{
							val5.resourcePointID = v2ResourceCopy2.RuntimeId;
							val5.belongForceID = 31291;
							val5.connectAreaID = v2ResourceCopy2.AreaId;
							val5.thisMonthExplored = false;
							val5.resourcePointDetailDirty = false;
							val5.resourcePointIconDirty = true;
							instance.resourcePointDataBase[v2ResourceCopy2.RuntimeId] = val5;
						}
					}
				}
			}
			if (num > 0 || num2 > 0 || num3 > 0 || num4 > 0 || _loggedCount != resourcePoints.Count || _loggedForcedCount != val2.ownResourcePointsID.Count)
			{
				_loggedCount = resourcePoints.Count;
				_loggedForcedCount = val2.ownResourcePointsID.Count;
				MelonLogger.Msg("[DragonMapExpansion] southern resource copies (" + tag + "): added=" + num + " updated=" + num2 + " ownershipSet=" + num3 + " totalResources=" + resourcePoints.Count + " forceOwned=" + val2.ownResourcePointsID.Count + " missingSource=" + num4 + " missingArea=" + num5 + " base=" + (((Object)(object)instance == (Object)null || instance.resourcePointDataBase == null) ? (-1) : instance.resourcePointDataBase.Count));
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] EnsureCopiedResources EX: " + ex);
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
			ForceData val = null;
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
}
