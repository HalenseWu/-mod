using System;

namespace DragonMapExpansion
{
    /// <summary>
    /// 南境主线 / 南北归一：ID、时间与文本常量。
    /// 时间线（第二轮修订）：第 11 年 10 月启动；幽州 = 安南 + 2 年；问鼎 = 幽州 + 3 年；
    /// 贺州 = 问鼎 + 5 年（均取 10 月，且不低于名义年份）。既有「南国风物」仍在第 3 年 9 月，
    /// 作为前情；新主线不重播、不改写它。
    /// </summary>
    internal static class MainStoryIds
    {
        internal const int HeroBear = 32001;
        internal const int HeroXiongChu = 32032;
        internal const int HeroThirteen = 910;   // 施常广
        internal const int HeroBlood = 32029;    // 影
        internal const int HeroShiFangXia = 883;

        internal const int ForceNanChu = 31291;
        internal const int ForceThirteen = 31289;
        internal const int ForceBlood = 31290;

        internal const int StartYear = 11;
        internal const int StartMonth = 10;
        internal const int YouzhouBaseYear = 13;
        internal const int WendingBaseYear = 16;
        internal const int HezhouBaseYear = 21;

        internal const int AreaAnnan = 86;
        internal const int AreaLongBian = 102;
        internal const int AreaYouzhou = 4;
        internal const int AreaYingdu = 117;
        internal const int AreaJingcheng = 0;
        internal const int AreaHezhou = 80;
        internal const int AreaGuiling = 92;
        internal const int AreaThirteen = 115;
        internal const int AreaBlood = 116;

        internal const int MissionAnnan = 590002;
        internal const int MissionYouzhou = 590003;
        internal const int MissionWending = 590004;
        internal const int MissionHezhou = 590005;
        internal const int MissionNanbei = 590006;
        internal const int MissionXiongChu = 590007;
        internal const int MissionNorth = 590008;

        internal const int PlotBaseStart = 591000;
        internal const int PlotBlockSize = 100;
        internal const int PlotBlockProbeLimit = 8;

        internal const int TalentTagFallbackFirst = 59901;
        internal const int TalentTagFallbackLast = 59949;

        // ── 剧情 ID 偏移（相对 plot base）────────────────────────────────────
        internal const int AnnanMain = 0;
        internal const int AnnanYue = 1;
        internal const int AnnanChu = 2;
        internal const int AnnanShang = 3;
        internal const int AnnanHe = 4;

        internal const int YouzhouMain = 10;
        internal const int YouzhouPenglai = 11;
        internal const int YouzhouShaolin = 12;
        internal const int YouzhouNeutral = 13;
        internal const int YouzhouPush = 14;
        internal const int YouzhouQuiet = 15;

        internal const int WendingSworn = 20;
        internal const int WendingSectFirst = 21; // 21..38: main/friend/defeated × 6
        internal const int WendingCapitalMain = 40;
        internal const int WendingUnify = 41;
        internal const int WendingPeople = 42;
        internal const int WendingWatch = 43;
        internal const int WendingAgainst = 44;

        internal const int HezhouMain = 50;

        internal const int NanbeiIntro = 60;
        internal const int NanbeiCityFirst = 61; // 61..69
        internal const int NanbeiThirteenMain = 70;
        internal const int NanbeiThirteenKeep = 71;
        internal const int NanbeiThirteenClear = 72;
        internal const int NanbeiThirteenBoard = 73;
        internal const int NanbeiBloodMain = 74;
        internal const int NanbeiBloodAbsorb = 75;
        internal const int NanbeiBloodDestroy = 76;
        internal const int NanbeiBloodDeal = 77;
        internal const int NanbeiFinalMain = 78;
        internal const int BearLet = 79;
        internal const int BearCo = 80;
        internal const int BearDie = 81;

        // 由南向北「南征北伐」：使用既有 90 槽区块中尚未使用的 82..86（原 0..81 已用），
        // 不改 plot base、不占 591090..591099、不另开 592000 块。
        internal const int XiongChuBond = 82;
        internal const int NorthOath = 83;
        internal const int NorthDefer = 84;
        internal const int NorthSiege = 85;
        internal const int NorthResult = 86;

        internal const int PlotCount = 90;

        internal static readonly string[] WendingKeys = { "fj", "jl", "yt", "ywg", "plt", "flm" };
        internal static readonly int[] WendingAreas = { 2, 8, 67, 32, 47, 34 };
        internal static readonly string[] WendingSectNames = { "大隐阁", "武当派", "丐帮", "药王谷", "霹雳堂", "飞龙门" };
        internal static readonly string[] WendingPlaceNames = { "福州", "江陵", "应天", "药王谷", "霹雳堂", "飞龙门" };
        internal static readonly string[] WendingLeaders = { "道无名", "张青蓬", "朱断岳", "皇甫青衫", "雷震天", "赵破虏" };

        internal static readonly int[] CityAreas = { 79, 80, 81, 82, 83, 84, 85, 86, 118 };
        internal static readonly string[] CityNames = { "静江", "贺州", "梧桐", "端州", "南海", "夷洲", "珠崖", "安南", "雷州" };

        // 北境主城：0 京城为终局，不计入“至少六城”；其余 10 座可任意顺序攻克。
        internal static readonly int[] NorthTargetAreas = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 67 };
        internal static readonly string[] NorthForceNames =
        {
            "长乐帮", "唐门", "药王谷", "丐帮", "飞龙门", "茅山派", "铸剑山庄", "五毒教", "阎罗殿", "大隐阁",
            "少林寺", "武当派", "霸刀门", "蓬莱派", "峨眉派", "崆峒派", "神机门", "霹雳堂", "金刚密宗", "天山派",
            "聚义门", "黄河帮", "八卦门", "海沙帮", "铁掌帮", "仙霞派", "巨鲸帮", "金龙帮", "青城派", "伏牛派"
        };
        internal const int NorthMinCities = 6;

        internal static int WendingSectMainOffset(int index) { return WendingSectFirst + index * 3; }
        internal static int WendingSectFriendOffset(int index) { return WendingSectFirst + index * 3 + 1; }
        internal static int WendingSectDefeatedOffset(int index) { return WendingSectFirst + index * 3 + 2; }

        internal static int CityOffset(int index) { return NanbeiCityFirst + index; }

        internal static string NodeWending(string key) { return "wending_" + key; }

        internal static int WendingIndexByKey(string key)
        {
            for (int i = 0; i < WendingKeys.Length; i++)
            {
                if (WendingKeys[i] == key) return i;
            }
            return -1;
        }

        internal static int CityIndexByArea(int areaId)
        {
            for (int i = 0; i < CityAreas.Length; i++)
            {
                if (CityAreas[i] == areaId) return i;
            }
            return -1;
        }
    }
}
