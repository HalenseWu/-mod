using Object = UnityEngine.Object;
using Random = System.Random;
using Type = System.Type;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
namespace DragonMapExpansion;

internal static class NanChuSkillData
{
	internal sealed class Def
	{
		public int Id;

		public int Type;

		public int Rare;

		public int Template;

		public string Element;

		public string Name;

		public string Desc;
	}

	internal const int FirstId = 40001;

	internal static readonly Def[] Defs = new Def[100]
	{
		new Def
		{
			Id = 40001,
			Type = 0,
			Rare = 5,
			Template = 279,
			Element = "水",
			Name = "沧浪归元功",
			Desc = "南楚水属内功「沧浪归元功」，气韵自成一家，讲究以水意行功，绵长不息。"
		},
		new Def
		{
			Id = 40002,
			Type = 3,
			Rare = 5,
			Template = 282,
			Element = "雷",
			Name = "惊雷神掌",
			Desc = "南楚雷属拳掌绝学「惊雷神掌」。拳发如霹雳，雷劲随掌而走，震敌经脉。"
		},
		new Def
		{
			Id = 40003,
			Type = 3,
			Rare = 5,
			Template = 282,
			Element = "火",
			Name = "朱雀捉月手",
			Desc = "南楚火属拳掌绝学「朱雀捉月手」。拳出如赤凰振翼，炎劲透体，裂石焚金。"
		},
		new Def
		{
			Id = 40004,
			Type = 3,
			Rare = 5,
			Template = 282,
			Element = "风",
			Name = "天风断流拳",
			Desc = "南楚风属拳掌绝学「天风断流拳」。身随扶摇，拳出无影，风行电掣。"
		},
		new Def
		{
			Id = 40005,
			Type = 7,
			Rare = 5,
			Template = 286,
			Element = "火",
			Name = "赤凰天章",
			Desc = "南楚火属奇门绝学「赤凰天章」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40006,
			Type = 7,
			Rare = 5,
			Template = 286,
			Element = "火",
			Name = "朱雀玄功",
			Desc = "南楚火属奇门绝学「朱雀玄功」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40007,
			Type = 7,
			Rare = 5,
			Template = 286,
			Element = "火",
			Name = "炎帝神篇",
			Desc = "南楚火属奇门绝学「炎帝神篇」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40008,
			Type = 7,
			Rare = 5,
			Template = 286,
			Element = "火",
			Name = "祝融心典",
			Desc = "南楚火属奇门绝学「祝融心典」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40009,
			Type = 7,
			Rare = 5,
			Template = 286,
			Element = "火",
			Name = "离火神功",
			Desc = "南楚火属奇门绝学「离火神功」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40010,
			Type = 0,
			Rare = 4,
			Template = 252,
			Element = "水",
			Name = "碧海归元功",
			Desc = "南楚水属内功「碧海归元功」，气韵自成一家，讲究以水意行功，绵长不息。"
		},
		new Def
		{
			Id = 40011,
			Type = 0,
			Rare = 4,
			Template = 252,
			Element = "火",
			Name = "朱雀宝鉴",
			Desc = "南楚火属内功「朱雀宝鉴」，气韵自成一家，讲究以火意催劲，炽烈刚猛。"
		},
		new Def
		{
			Id = 40012,
			Type = 1,
			Rare = 4,
			Template = 255,
			Element = "风",
			Name = "青岚飞鸿步",
			Desc = "南楚风属轻功「青岚飞鸿步」，气韵自成一家，讲究以风意变化，轻灵迅疾。"
		},
		new Def
		{
			Id = 40013,
			Type = 2,
			Rare = 4,
			Template = 258,
			Element = "雷",
			Name = "惊雷归元印",
			Desc = "南楚雷属绝技「惊雷归元印」，气韵自成一家，讲究以雷意发声，迅烈难当。"
		},
		new Def
		{
			Id = 40014,
			Type = 3,
			Rare = 4,
			Template = 261,
			Element = "火",
			Name = "赤凰神掌",
			Desc = "南楚火属拳掌绝学「赤凰神掌」。拳出如赤凰振翼，炎劲透体，裂石焚金。"
		},
		new Def
		{
			Id = 40015,
			Type = 3,
			Rare = 4,
			Template = 261,
			Element = "火",
			Name = "炎帝捉月手",
			Desc = "南楚火属拳掌绝学「炎帝捉月手」。拳出如赤凰振翼，炎劲透体，裂石焚金。"
		},
		new Def
		{
			Id = 40016,
			Type = 3,
			Rare = 4,
			Template = 261,
			Element = "水",
			Name = "玄水断流拳",
			Desc = "南楚水属拳掌绝学「玄水断流拳」。掌势如潮，玄水层层叠叠，柔能克刚。"
		},
		new Def
		{
			Id = 40017,
			Type = 3,
			Rare = 4,
			Template = 261,
			Element = "雷",
			Name = "雷泽通玄手",
			Desc = "南楚雷属拳掌绝学「雷泽通玄手」。拳发如霹雳，雷劲随掌而走，震敌经脉。"
		},
		new Def
		{
			Id = 40018,
			Type = 3,
			Rare = 4,
			Template = 261,
			Element = "雷",
			Name = "震霆拂云掌",
			Desc = "南楚雷属拳掌绝学「震霆拂云掌」。拳发如霹雳，雷劲随掌而走，震敌经脉。"
		},
		new Def
		{
			Id = 40019,
			Type = 3,
			Rare = 4,
			Template = 261,
			Element = "风",
			Name = "疾风朝阳掌",
			Desc = "南楚风属拳掌绝学「疾风朝阳掌」。身随扶摇，拳出无影，风行电掣。"
		},
		new Def
		{
			Id = 40020,
			Type = 7,
			Rare = 4,
			Template = 273,
			Element = "火",
			Name = "朱雀天章",
			Desc = "南楚火属奇门绝学「朱雀天章」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40021,
			Type = 7,
			Rare = 4,
			Template = 273,
			Element = "火",
			Name = "炎帝玄功",
			Desc = "南楚火属奇门绝学「炎帝玄功」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40022,
			Type = 7,
			Rare = 4,
			Template = 273,
			Element = "火",
			Name = "祝融神篇",
			Desc = "南楚火属奇门绝学「祝融神篇」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40023,
			Type = 7,
			Rare = 4,
			Template = 273,
			Element = "火",
			Name = "离火心典",
			Desc = "南楚火属奇门绝学「离火心典」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40024,
			Type = 7,
			Rare = 4,
			Template = 273,
			Element = "火",
			Name = "南明神功",
			Desc = "南楚火属奇门绝学「南明神功」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40025,
			Type = 7,
			Rare = 4,
			Template = 273,
			Element = "火",
			Name = "南明玄典",
			Desc = "南楚火属奇门绝学「南明玄典」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40026,
			Type = 7,
			Rare = 4,
			Template = 273,
			Element = "火",
			Name = "焚天秘典",
			Desc = "南楚火属奇门绝学「焚天秘典」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40027,
			Type = 7,
			Rare = 4,
			Template = 273,
			Element = "水",
			Name = "秋水真解",
			Desc = "南楚水属奇门「秋水真解」。借沧浪玄水之力布阵，潮生浪涌、柔中带刚，可困敌于烟波之间。"
		},
		new Def
		{
			Id = 40028,
			Type = 7,
			Rare = 4,
			Template = 273,
			Element = "雷",
			Name = "玄雷秘录",
			Desc = "南楚雷属奇门「玄雷秘录」。引九霄雷霆入阵，紫电惊雷破空而落，震慑群邪。"
		},
		new Def
		{
			Id = 40029,
			Type = 7,
			Rare = 4,
			Template = 273,
			Element = "风",
			Name = "和风奥义",
			Desc = "南楚风属奇门「和风奥义」。借天风扶摇之势，回风成刃、疾岚裂空，来去无踪。"
		},
		new Def
		{
			Id = 40030,
			Type = 0,
			Rare = 2,
			Template = 117,
			Element = "水",
			Name = "玄水归元功",
			Desc = "南楚水属内功「玄水归元功」，气韵自成一家，讲究以水意行功，绵长不息。"
		},
		new Def
		{
			Id = 40031,
			Type = 0,
			Rare = 2,
			Template = 117,
			Element = "风",
			Name = "扶摇宝鉴",
			Desc = "南楚风属内功「扶摇宝鉴」，气韵自成一家，讲究以风意变化，轻灵迅疾。"
		},
		new Def
		{
			Id = 40032,
			Type = 1,
			Rare = 2,
			Template = 127,
			Element = "风",
			Name = "扶摇飞鸿步",
			Desc = "南楚风属轻功「扶摇飞鸿步」，气韵自成一家，讲究以风意变化，轻灵迅疾。"
		},
		new Def
		{
			Id = 40033,
			Type = 1,
			Rare = 2,
			Template = 127,
			Element = "风",
			Name = "扶摇御风诀",
			Desc = "南楚风属轻功「扶摇御风诀」，气韵自成一家，讲究以风意变化，轻灵迅疾。"
		},
		new Def
		{
			Id = 40034,
			Type = 2,
			Rare = 2,
			Template = 137,
			Element = "雷",
			Name = "紫电归元印",
			Desc = "南楚雷属绝技「紫电归元印」，气韵自成一家，讲究以雷意发声，迅烈难当。"
		},
		new Def
		{
			Id = 40035,
			Type = 2,
			Rare = 2,
			Template = 137,
			Element = "风",
			Name = "扶摇神篇",
			Desc = "南楚风属绝技「扶摇神篇」，气韵自成一家，讲究以风意变化，轻灵迅疾。"
		},
		new Def
		{
			Id = 40036,
			Type = 3,
			Rare = 2,
			Template = 147,
			Element = "火",
			Name = "朱雀神掌",
			Desc = "南楚火属拳掌绝学「朱雀神掌」。拳出如赤凰振翼，炎劲透体，裂石焚金。"
		},
		new Def
		{
			Id = 40037,
			Type = 3,
			Rare = 2,
			Template = 147,
			Element = "火",
			Name = "祝融捉月手",
			Desc = "南楚火属拳掌绝学「祝融捉月手」。拳出如赤凰振翼，炎劲透体，裂石焚金。"
		},
		new Def
		{
			Id = 40038,
			Type = 3,
			Rare = 2,
			Template = 147,
			Element = "水",
			Name = "寒江断流拳",
			Desc = "南楚水属拳掌绝学「寒江断流拳」。掌势如潮，玄水层层叠叠，柔能克刚。"
		},
		new Def
		{
			Id = 40039,
			Type = 3,
			Rare = 2,
			Template = 147,
			Element = "水",
			Name = "寒江通玄手",
			Desc = "南楚水属拳掌绝学「寒江通玄手」。掌势如潮，玄水层层叠叠，柔能克刚。"
		},
		new Def
		{
			Id = 40040,
			Type = 3,
			Rare = 2,
			Template = 147,
			Element = "雷",
			Name = "奔雷拂云掌",
			Desc = "南楚雷属拳掌绝学「奔雷拂云掌」。拳发如霹雳，雷劲随掌而走，震敌经脉。"
		},
		new Def
		{
			Id = 40041,
			Type = 3,
			Rare = 2,
			Template = 147,
			Element = "雷",
			Name = "奔雷朝阳掌",
			Desc = "南楚雷属拳掌绝学「奔雷朝阳掌」。拳发如霹雳，雷劲随掌而走，震敌经脉。"
		},
		new Def
		{
			Id = 40042,
			Type = 3,
			Rare = 2,
			Template = 147,
			Element = "雷",
			Name = "雷狱破空指",
			Desc = "南楚雷属拳掌绝学「雷狱破空指」。拳发如霹雳，雷劲随掌而走，震敌经脉。"
		},
		new Def
		{
			Id = 40043,
			Type = 3,
			Rare = 2,
			Template = 147,
			Element = "风",
			Name = "飓岚裂云掌",
			Desc = "南楚风属拳掌绝学「飓岚裂云掌」。身随扶摇，拳出无影，风行电掣。"
		},
		new Def
		{
			Id = 40044,
			Type = 3,
			Rare = 2,
			Template = 147,
			Element = "风",
			Name = "烈风碎星指",
			Desc = "南楚风属拳掌绝学「烈风碎星指」。身随扶摇，拳出无影，风行电掣。"
		},
		new Def
		{
			Id = 40045,
			Type = 4,
			Rare = 2,
			Template = 157,
			Element = "水",
			Name = "沧浪剑法",
			Desc = "南楚水属剑法「沧浪剑法」，气韵自成一家，讲究以水意行功，绵长不息。"
		},
		new Def
		{
			Id = 40046,
			Type = 5,
			Rare = 2,
			Template = 167,
			Element = "火",
			Name = "赤凰刀法",
			Desc = "南楚火属刀法「赤凰刀法」，气韵自成一家，讲究以火意催劲，炽烈刚猛。"
		},
		new Def
		{
			Id = 40047,
			Type = 7,
			Rare = 2,
			Template = 187,
			Element = "火",
			Name = "炎帝天章",
			Desc = "南楚火属奇门绝学「炎帝天章」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40048,
			Type = 7,
			Rare = 2,
			Template = 187,
			Element = "火",
			Name = "祝融玄功",
			Desc = "南楚火属奇门绝学「祝融玄功」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40049,
			Type = 7,
			Rare = 2,
			Template = 187,
			Element = "火",
			Name = "离火神篇",
			Desc = "南楚火属奇门绝学「离火神篇」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40050,
			Type = 7,
			Rare = 2,
			Template = 187,
			Element = "火",
			Name = "南明心典",
			Desc = "南楚火属奇门绝学「南明心典」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40051,
			Type = 7,
			Rare = 2,
			Template = 187,
			Element = "火",
			Name = "焚天神功",
			Desc = "南楚火属奇门绝学「焚天神功」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40052,
			Type = 7,
			Rare = 2,
			Template = 187,
			Element = "火",
			Name = "焚天玄典",
			Desc = "南楚火属奇门绝学「焚天玄典」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40053,
			Type = 7,
			Rare = 2,
			Template = 187,
			Element = "水",
			Name = "烟波秘典",
			Desc = "南楚水属奇门「烟波秘典」。借沧浪玄水之力布阵，潮生浪涌、柔中带刚，可困敌于烟波之间。"
		},
		new Def
		{
			Id = 40054,
			Type = 7,
			Rare = 2,
			Template = 187,
			Element = "水",
			Name = "流霞真解",
			Desc = "南楚水属奇门「流霞真解」。借沧浪玄水之力布阵，潮生浪涌、柔中带刚，可困敌于烟波之间。"
		},
		new Def
		{
			Id = 40055,
			Type = 7,
			Rare = 2,
			Template = 187,
			Element = "雷",
			Name = "雷霆秘录",
			Desc = "南楚雷属奇门「雷霆秘录」。引九霄雷霆入阵，紫电惊雷破空而落，震慑群邪。"
		},
		new Def
		{
			Id = 40056,
			Type = 7,
			Rare = 2,
			Template = 187,
			Element = "雷",
			Name = "雷霆奥义",
			Desc = "南楚雷属奇门「雷霆奥义」。引九霄雷霆入阵，紫电惊雷破空而落，震慑群邪。"
		},
		new Def
		{
			Id = 40057,
			Type = 7,
			Rare = 2,
			Template = 187,
			Element = "雷",
			Name = "霹雳天图",
			Desc = "南楚雷属奇门「霹雳天图」。引九霄雷霆入阵，紫电惊雷破空而落，震慑群邪。"
		},
		new Def
		{
			Id = 40058,
			Type = 7,
			Rare = 2,
			Template = 187,
			Element = "风",
			Name = "清风真经",
			Desc = "南楚风属奇门「清风真经」。借天风扶摇之势，回风成刃、疾岚裂空，来去无踪。"
		},
		new Def
		{
			Id = 40059,
			Type = 7,
			Rare = 2,
			Template = 187,
			Element = "风",
			Name = "朔风真诀",
			Desc = "南楚风属奇门「朔风真诀」。借天风扶摇之势，回风成刃、疾岚裂空，来去无踪。"
		},
		new Def
		{
			Id = 40060,
			Type = 0,
			Rare = 1,
			Template = 27,
			Element = "水",
			Name = "寒江归元功",
			Desc = "南楚水属内功「寒江归元功」，气韵自成一家，讲究以水意行功，绵长不息。"
		},
		new Def
		{
			Id = 40061,
			Type = 1,
			Rare = 1,
			Template = 37,
			Element = "风",
			Name = "天风飞鸿步",
			Desc = "南楚风属轻功「天风飞鸿步」，气韵自成一家，讲究以风意变化，轻灵迅疾。"
		},
		new Def
		{
			Id = 40062,
			Type = 2,
			Rare = 1,
			Template = 47,
			Element = "雷",
			Name = "九霄归元印",
			Desc = "南楚雷属绝技「九霄归元印」，气韵自成一家，讲究以雷意发声，迅烈难当。"
		},
		new Def
		{
			Id = 40063,
			Type = 3,
			Rare = 1,
			Template = 57,
			Element = "火",
			Name = "炎帝神掌",
			Desc = "南楚火属拳掌绝学「炎帝神掌」。拳出如赤凰振翼，炎劲透体，裂石焚金。"
		},
		new Def
		{
			Id = 40064,
			Type = 3,
			Rare = 1,
			Template = 57,
			Element = "火",
			Name = "离火捉月手",
			Desc = "南楚火属拳掌绝学「离火捉月手」。拳出如赤凰振翼，炎劲透体，裂石焚金。"
		},
		new Def
		{
			Id = 40065,
			Type = 3,
			Rare = 1,
			Template = 57,
			Element = "水",
			Name = "潮生断流拳",
			Desc = "南楚水属拳掌绝学「潮生断流拳」。掌势如潮，玄水层层叠叠，柔能克刚。"
		},
		new Def
		{
			Id = 40066,
			Type = 3,
			Rare = 1,
			Template = 57,
			Element = "水",
			Name = "潮生通玄手",
			Desc = "南楚水属拳掌绝学「潮生通玄手」。掌势如潮，玄水层层叠叠，柔能克刚。"
		},
		new Def
		{
			Id = 40067,
			Type = 3,
			Rare = 1,
			Template = 57,
			Element = "水",
			Name = "潮生拂云掌",
			Desc = "南楚水属拳掌绝学「潮生拂云掌」。掌势如潮，玄水层层叠叠，柔能克刚。"
		},
		new Def
		{
			Id = 40068,
			Type = 3,
			Rare = 1,
			Template = 57,
			Element = "雷",
			Name = "雷狱朝阳掌",
			Desc = "南楚雷属拳掌绝学「雷狱朝阳掌」。拳发如霹雳，雷劲随掌而走，震敌经脉。"
		},
		new Def
		{
			Id = 40069,
			Type = 3,
			Rare = 1,
			Template = 57,
			Element = "雷",
			Name = "天罚破空指",
			Desc = "南楚雷属拳掌绝学「天罚破空指」。拳发如霹雳，雷劲随掌而走，震敌经脉。"
		},
		new Def
		{
			Id = 40070,
			Type = 3,
			Rare = 1,
			Template = 57,
			Element = "雷",
			Name = "天罚裂云掌",
			Desc = "南楚雷属拳掌绝学「天罚裂云掌」。拳发如霹雳，雷劲随掌而走，震敌经脉。"
		},
		new Def
		{
			Id = 40071,
			Type = 3,
			Rare = 1,
			Template = 57,
			Element = "风",
			Name = "和风碎星指",
			Desc = "南楚风属拳掌绝学「和风碎星指」。身随扶摇，拳出无影，风行电掣。"
		},
		new Def
		{
			Id = 40072,
			Type = 3,
			Rare = 1,
			Template = 57,
			Element = "风",
			Name = "和风降魔拳",
			Desc = "南楚风属拳掌绝学「和风降魔拳」。身随扶摇，拳出无影，风行电掣。"
		},
		new Def
		{
			Id = 40073,
			Type = 3,
			Rare = 1,
			Template = 57,
			Element = "风",
			Name = "狂风踏雪印",
			Desc = "南楚风属拳掌绝学「狂风踏雪印」。身随扶摇，拳出无影，风行电掣。"
		},
		new Def
		{
			Id = 40074,
			Type = 4,
			Rare = 1,
			Template = 67,
			Element = "风",
			Name = "青岚剑法",
			Desc = "南楚风属剑法「青岚剑法」，气韵自成一家，讲究以风意变化，轻灵迅疾。"
		},
		new Def
		{
			Id = 40075,
			Type = 5,
			Rare = 1,
			Template = 77,
			Element = "火",
			Name = "朱雀刀法",
			Desc = "南楚火属刀法「朱雀刀法」，气韵自成一家，讲究以火意催劲，炽烈刚猛。"
		},
		new Def
		{
			Id = 40076,
			Type = 7,
			Rare = 1,
			Template = 97,
			Element = "火",
			Name = "祝融天章",
			Desc = "南楚火属奇门绝学「祝融天章」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40077,
			Type = 7,
			Rare = 1,
			Template = 97,
			Element = "火",
			Name = "离火玄功",
			Desc = "南楚火属奇门绝学「离火玄功」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40078,
			Type = 7,
			Rare = 1,
			Template = 97,
			Element = "火",
			Name = "南明神篇",
			Desc = "南楚火属奇门绝学「南明神篇」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40079,
			Type = 7,
			Rare = 1,
			Template = 97,
			Element = "火",
			Name = "焚天心典",
			Desc = "南楚火属奇门绝学「焚天心典」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40080,
			Type = 7,
			Rare = 1,
			Template = 97,
			Element = "火",
			Name = "丹凰神功",
			Desc = "南楚火属奇门绝学「丹凰神功」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40081,
			Type = 7,
			Rare = 1,
			Template = 97,
			Element = "火",
			Name = "丹凰玄典",
			Desc = "南楚火属奇门绝学「丹凰玄典」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40082,
			Type = 7,
			Rare = 1,
			Template = 97,
			Element = "火",
			Name = "丹凰秘典",
			Desc = "南楚火属奇门绝学「丹凰秘典」。以离火之精催动奇门阵势，赤焰焚天、流火成阵，火势所至焚尽百邪。"
		},
		new Def
		{
			Id = 40083,
			Type = 7,
			Rare = 1,
			Template = 97,
			Element = "水",
			Name = "镜湖真解",
			Desc = "南楚水属奇门「镜湖真解」。借沧浪玄水之力布阵，潮生浪涌、柔中带刚，可困敌于烟波之间。"
		},
		new Def
		{
			Id = 40084,
			Type = 7,
			Rare = 1,
			Template = 97,
			Element = "水",
			Name = "流霞秘录",
			Desc = "南楚水属奇门「流霞秘录」。借沧浪玄水之力布阵，潮生浪涌、柔中带刚，可困敌于烟波之间。"
		},
		new Def
		{
			Id = 40085,
			Type = 7,
			Rare = 1,
			Template = 97,
			Element = "水",
			Name = "镜湖奥义",
			Desc = "南楚水属奇门「镜湖奥义」。借沧浪玄水之力布阵，潮生浪涌、柔中带刚，可困敌于烟波之间。"
		},
		new Def
		{
			Id = 40086,
			Type = 7,
			Rare = 1,
			Template = 97,
			Element = "雷",
			Name = "青雷天图",
			Desc = "南楚雷属奇门「青雷天图」。引九霄雷霆入阵，紫电惊雷破空而落，震慑群邪。"
		},
		new Def
		{
			Id = 40087,
			Type = 7,
			Rare = 1,
			Template = 97,
			Element = "雷",
			Name = "青雷真经",
			Desc = "南楚雷属奇门「青雷真经」。引九霄雷霆入阵，紫电惊雷破空而落，震慑群邪。"
		},
		new Def
		{
			Id = 40088,
			Type = 7,
			Rare = 1,
			Template = 97,
			Element = "雷",
			Name = "赤雷真诀",
			Desc = "南楚雷属奇门「赤雷真诀」。引九霄雷霆入阵，紫电惊雷破空而落，震慑群邪。"
		},
		new Def
		{
			Id = 40089,
			Type = 7,
			Rare = 1,
			Template = 97,
			Element = "风",
			Name = "薰风天书",
			Desc = "南楚风属奇门「薰风天书」。借天风扶摇之势，回风成刃、疾岚裂空，来去无踪。"
		},
		new Def
		{
			Id = 40090,
			Type = 7,
			Rare = 1,
			Template = 97,
			Element = "风",
			Name = "飘风归元诀",
			Desc = "南楚风属奇门「飘风归元诀」。借天风扶摇之势，回风成刃、疾岚裂空，来去无踪。"
		},
		new Def
		{
			Id = 40091,
			Type = 7,
			Rare = 1,
			Template = 97,
			Element = "风",
			Name = "长风宝鉴",
			Desc = "南楚风属奇门「长风宝鉴」。借天风扶摇之势，回风成刃、疾岚裂空，来去无踪。"
		},
		new Def
		{
			Id = 40092,
			Type = 0,
			Rare = 0,
			Template = 0,
			Element = "水",
			Name = "南楚吐纳法",
			Desc = "南楚官学编定的入门内功。根基扎实，循序渐进，是南楚子弟修习上乘武学的第一级台阶。"
		},
		new Def
		{
			Id = 40093,
			Type = 1,
			Rare = 0,
			Template = 3,
			Element = "风",
			Name = "南楚轻身步",
			Desc = "南楚官学编定的入门轻功。根基扎实，循序渐进，是南楚子弟修习上乘武学的第一级台阶。"
		},
		new Def
		{
			Id = 40094,
			Type = 2,
			Rare = 0,
			Template = 6,
			Element = "雷",
			Name = "南楚凝神术",
			Desc = "南楚官学编定的入门绝技。根基扎实，循序渐进，是南楚子弟修习上乘武学的第一级台阶。"
		},
		new Def
		{
			Id = 40095,
			Type = 3,
			Rare = 0,
			Template = 9,
			Element = "火",
			Name = "南楚长拳",
			Desc = "南楚官学编定的入门拳掌。根基扎实，循序渐进，是南楚子弟修习上乘武学的第一级台阶。"
		},
		new Def
		{
			Id = 40096,
			Type = 4,
			Rare = 0,
			Template = 12,
			Element = "雷",
			Name = "南楚基础剑法",
			Desc = "南楚官学编定的入门剑法。根基扎实，循序渐进，是南楚子弟修习上乘武学的第一级台阶。"
		},
		new Def
		{
			Id = 40097,
			Type = 5,
			Rare = 0,
			Template = 15,
			Element = "火",
			Name = "南楚基础刀法",
			Desc = "南楚官学编定的入门刀法。根基扎实，循序渐进，是南楚子弟修习上乘武学的第一级台阶。"
		},
		new Def
		{
			Id = 40098,
			Type = 6,
			Rare = 0,
			Template = 18,
			Element = "水",
			Name = "南楚基础枪法",
			Desc = "南楚官学编定的入门长兵。根基扎实，循序渐进，是南楚子弟修习上乘武学的第一级台阶。"
		},
		new Def
		{
			Id = 40099,
			Type = 7,
			Rare = 0,
			Template = 21,
			Element = "火",
			Name = "南楚奇门入门",
			Desc = "南楚官学编定的入门奇门。根基扎实，循序渐进，是南楚子弟修习上乘武学的第一级台阶。"
		},
		new Def
		{
			Id = 40100,
			Type = 8,
			Rare = 0,
			Template = 24,
			Element = "风",
			Name = "南楚基础射术",
			Desc = "南楚官学编定的入门射术。根基扎实，循序渐进，是南楚子弟修习上乘武学的第一级台阶。"
		}
	};

	internal static string[] EffectsFor(string elem, int rare)
	{
		switch (elem)
		{
		case "火":
			if (rare < 4)
			{
				if (rare >= 2)
				{
					return new string[2] { "火焰", "火圈" };
				}
				return new string[1] { "圆斩火" };
			}
			return new string[3] { "火龙卷", "火焰爆发", "火柱" };
		case "水":
			if (rare < 4)
			{
				if (rare >= 2)
				{
					return new string[2] { "喷水", "水滴" };
				}
				return new string[1] { "水滴" };
			}
			return new string[3] { "水旋风", "喷泉", "冰锥" };
		case "雷":
			if (rare < 4)
			{
				if (rare >= 2)
				{
					return new string[2] { "闪电", "雷球" };
				}
				return new string[1] { "雷击" };
			}
			return new string[3] { "雷暴", "雷球", "雷击" };
		default:
			if (rare < 4)
			{
				if (rare >= 2)
				{
					return new string[2] { "风轮", "清风" };
				}
				return new string[1] { "旋风" };
			}
			return new string[3] { "蓝旋风", "风刺", "旋风" };
		}
	}
}
