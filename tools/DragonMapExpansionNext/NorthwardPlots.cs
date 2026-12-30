using System;
using Il2Cpp;
using UnityEngine;
using Il2CppSystem.Collections.Generic;

namespace DragonMapExpansion
{
    /// <summary>
    /// 由南向北「南征北伐」与熊雏间章的 PlotData 文案。
    /// 静态：雏凤于野 / 郢都朝议 / 暂缓。
    /// 动态：城下会战 / 战报与终局（读 PlotEventLog flag 实时重建，读档不丢文案）。
    /// </summary>
    internal static class NorthwardPlots
    {
        private const HeroFaceHightLightType Narr = (HeroFaceHightLightType)3;
        private const HeroFaceHightLightType Right = (HeroFaceHightLightType)0;
        private const HeroFaceHightLightType Left = (HeroFaceHightLightType)1;

        // ── 基础构造 ─────────────────────────────────────────────────────────

        private static PlotData NewPlot(int id, string name, int targetHeroId)
        {
            return new PlotData
            {
                plotID = id,
                plotName = name,
                spePlot = true,
                targetHeroID = targetHeroId,
                differentForce = false,
                randomStartPlot = false,
                plotCallFuc = "",
                plotDatas = new List<SinglePlotData>(),
                plotRandomHero = new List<PlotRandomHeroData>()
            };
        }

        private static void Page(PlotData plot, string text, HeroFaceHightLightType hl, List<SinglePlotChoiceData> choices = null)
        {
            plot.plotDatas.Add(new SinglePlotData
            {
                plotText = text,
                plotSource = (PlotTargetHeroType)3,
                sourceName = "0",
                plotTarget = (PlotTargetHeroType)3,
                targetName = plot.targetHeroID.ToString(),
                heroFaceHightLightType = hl,
                noAutoJump = false,
                choices = choices
            });
        }

        private static List<SinglePlotChoiceData> Choices()
        {
            return new List<SinglePlotChoiceData>();
        }

        private static void Choice(List<SinglePlotChoiceData> list, string text, string fuc, string param)
        {
            list.Add(new SinglePlotChoiceData
            {
                choiceText = text,
                callFuc = fuc,
                callParam = param,
                inheritMissionRequirement = false
            });
        }

        private static void JumpChoice(List<SinglePlotChoiceData> list, string text, int targetPlotId)
        {
            Choice(list, text, "ChangePlotDataBase", targetPlotId.ToString());
        }

        private static void End(PlotData plot, string text, HeroFaceHightLightType hl, string choiceText)
        {
            List<SinglePlotChoiceData> ch = Choices();
            Choice(ch, choiceText, "HideInteractUI", "");
            Page(plot, text, hl, ch);
        }

        // ── flag 读取（本类自用，动态重建不依赖 MainStoryRuntime 的私有助手）────

        private static string Flag(WorldData wd, string key)
        {
            try
            {
                PlotEventLogData log = wd == null ? null : wd.PlotEventLog;
                if (log == null || !log.HaveKey(key)) return "";
                return log.Get(key) ?? "";
            }
            catch
            {
                return "";
            }
        }

        private static int FlagInt(WorldData wd, string key)
        {
            int n;
            return int.TryParse(Flag(wd, key), out n) ? n : 0;
        }

        private static bool FlagBool(WorldData wd, string key)
        {
            return Flag(wd, key) == "1";
        }

        private static int[] ParseIds(string csv)
        {
            if (string.IsNullOrEmpty(csv)) return new int[0];
            string[] parts = csv.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            List<int> ids = new List<int>();
            for (int i = 0; i < parts.Length; i++)
            {
                int v;
                if (int.TryParse(parts[i].Trim(), out v) && !ids.Contains(v)) ids.Add(v);
            }
            return ids.ToArray();
        }

        private static string ForceName(WorldData wd, int forceId)
        {
            try
            {
                ForceData f = wd == null ? null : wd.GetForce(forceId);
                if (f != null && !string.IsNullOrEmpty(f.forceName)) return f.forceName;
            }
            catch
            {
            }
            if (forceId >= 0 && forceId < MainStoryIds.NorthForceNames.Length) return MainStoryIds.NorthForceNames[forceId];
            return "门派" + forceId;
        }

        private static string CityName(WorldData wd, int areaId)
        {
            try
            {
                AreaData a = wd == null ? null : wd.GetArea(areaId);
                if (a != null && !string.IsNullOrEmpty(a.areaName)) return a.areaName;
            }
            catch
            {
            }
            switch (areaId)
            {
                case 0: return "京城";
                case 1: return "杭州";
                case 2: return "福州";
                case 3: return "大理";
                case 4: return "幽州";
                case 5: return "晋阳";
                case 6: return "成都";
                case 7: return "西凉";
                case 8: return "江陵";
                case 9: return "扬州";
                case 67: return "应天";
                default: return "北境主城";
            }
        }

        private static int CitiesDone(WorldData wd)
        {
            int n = 0;
            for (int i = 0; i < MainStoryIds.NorthTargetAreas.Length; i++)
            {
                // “已克 X/6”＝会战攻克；预属/传檄只算已归，不算攻克（评审 S2）。
                if (FlagBool(wd, "nanzhu_north_city_captured_" + MainStoryIds.NorthTargetAreas[i])) n++;
            }
            return n;
        }

        private static bool HeroAlive(WorldData wd, int heroId)
        {
            try
            {
                HeroData h = wd == null ? null : wd.GetHero(heroId);
                return h != null && !h.dead;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>与 MainStoryRuntime.NorthXiongChuAvailable 同口径：完成且未回退、人在南楚可出场。</summary>
        private static bool XiongChuAvailable(WorldData wd)
        {
            if (wd == null) return true; // 注册静态兜底时按“在场”写；真正播放前会动态重建
            if (!FlagBool(wd, "nanzhu_xiongchu_done") || FlagBool(wd, "nanzhu_xiongchu_skipped")) return false;
            try
            {
                HeroData xc = wd.GetHero(32032);
                return xc != null && !xc.dead && !xc.hide && !xc.isLeader && xc.belongForceID == MainStoryIds.ForceNanChu;
            }
            catch
            {
                return false;
            }
        }

        private static string JoinForceNames(WorldData wd, int[] ids)
        {
            string s = "";
            for (int i = 0; i < ids.Length; i++)
            {
                if (i > 0) s += "、";
                s += ForceName(wd, ids[i]);
            }
            return s;
        }

        private static string VillageNames(WorldData wd, int areaId)
        {
            int[] ids = ParseIds(Flag(wd, "nanzhu_north_villages_" + areaId));
            string s = "";
            for (int i = 0; i < ids.Length; i++)
            {
                string name = "";
                try
                {
                    AreaData a = wd.GetArea(ids[i]);
                    if (a != null) name = a.areaName;
                }
                catch
                {
                }
                if (string.IsNullOrEmpty(name)) name = "村镇" + ids[i];
                if (i > 0) s += "、";
                s += name;
            }
            return s;
        }

        // ── 静态：熊雏间章（桂岭 92）─────────────────────────────────────────

        internal static PlotData BuildXiongChuBond(int id, int targetHeroId)
        {
            PlotData p = NewPlot(id, "南境主线·雏凤于野", targetHeroId);
            Page(p, "贺州战后，新土还没长草。桂岭义冢前，熊雏蹲在碑下，一笔一画描着名字；描到一半，笔尖停住了。", Narr);
            Page(p, "“军册上三百一十七个名字，义庄只收到两百九十个。”她没有抬头，“差的那三十七个，不知是死在路上，还是被人从册子上抹了。”", Right);
            Page(p, "“你要去桂岭？”你问。她把名册合上，拍了拍上面的土：“名册在桂岭义庄。我想把它送回去。王兄说，打完仗的人，名字得有个地方搁。”", Narr);
            Page(p, "“我一个人去，穿南楚的甲，县吏要迎，山里的残兵要躲。你跟我去，就当是……一个不在军册里的人。”", Right);
            Page(p, "桂岭道窄，两边是烧过的林子。名册送到义庄，老卒捧着看了很久，说还差三十七个名字。回程时，雾里忽然钻出箭来。", Narr);
            Page(p, "一支箭钉进你的肩头，箭头有毒。第二支又至——熊雏一剑挑开，把你拖进山神庙，撕下披风按住伤口：“别动！你肩上的箭有毒。忍着。”", Narr);
            Page(p, "她掌心贴在你背上，以内力逼毒。手很稳，声音却在抖：“你救过贺州。今日我救你，不算还。”", Right);
            Page(p, "庙外火把逼近。她提剑挡在门前，却在下一瞬被暗器逼退，肩头重重挨了一刀。血浸透了王妹的披风，她仍把剑横在你身前。", Narr);
            Page(p, "“现在换我救你。”你带伤从后窗绕出，以火盆为饵，声东击西，背着她杀出庙门。山雨里，你采来解毒的草，守到天亮。", Narr);
            Page(p, "她靠在山神像前，脸色苍白，却笑了笑：“你比我王兄更像会算的人。可你回头救我了——这比会算难。”", Right);
            Page(p, "“名册最后几页，是北境死者的名字。”她把笔递给你，“要不要也添上？”你提笔，把两边的名字一并补完。", Narr);
            Page(p, "“北伐若起，我王兄会把兵交给你。”她把王妹令箭放进你手里，“我只有一句话：别把名字，当成数字。”", Right);
            End(p, "山雨初歇。你把名册与令箭收好，扶她上马。贺州道远，但这一次，你们不是一个人在走。", Narr, "把名册收好");
            return p;
        }

        // ── 静态：郢都朝议 / 暂缓 ─────────────────────────────────────────────

        internal static PlotData BuildOath(int id, int targetHeroId, int deferPlotId)
        {
            // 注册时的静态兜底；真正播放前 ShowPlotById 会按当前人物状态动态重建（见 BuildDynamic）。
            return BuildOathCore(null, id, targetHeroId, deferPlotId);
        }

        private static PlotData BuildOathCore(WorldData wd, int id, int targetHeroId, int deferPlotId)
        {
            PlotData p = NewPlot(id, "南境主线·南征北伐·郢都朝议", targetHeroId);
            bool bear = HeroAlive(wd, MainStoryIds.HeroBear);
            bool xc = XiongChuAvailable(wd);
            Page(p, "贺州战后三年。南楚只做了三件事：修渠、屯田、养马。贺州城下的土里，新稻已经抽穗；郢都朝堂上，舆图换成了北境十一城。", Narr);
            if (bear)
            {
                Page(p, "熊侣：“贺州之后，寡人三年不鸣。不是不想，是不能——楚国的田要人种，楚国的儿子要人养。如今稻子熟了，寡人想问一问北边那尊鼎。”", Right);
                Page(p, "屈原：“大王，贺州城下的血还没干。”熊侣：“所以寡人才要一次把仗打完，而不是年年打。”", Narr);
            }
            else
            {
                Page(p, "殿上没有人说话。石防夏捧着贺州的名册：“大王没能等到今天。临走前他留下话：楚国歇了三年，稻子熟了，该问一问北边那尊鼎了。”", Narr);
                Page(p, "屈原：“贺州城下的血还没干。”石防夏：“所以大王遗命：要一次把仗打完，而不是年年打。”", Narr);
            }
            if (xc)
            {
                Page(p, "伍举：“北境诸派，少林、武当、丐帮、大隐、飞龙……打一家，其余会救；打六家，谁先援、谁后援？”熊雏上前一步：“所以他们不是一条心。这正是我们的机会。”", Right);
            }
            else
            {
                Page(p, "伍举：“北境诸派，少林、武当、丐帮、大隐、飞龙……打一家，其余会救；打六家，谁先援、谁后援？”满殿无人接话，石防夏上前一步：“所以他们不是一条心。这正是我们的机会。”", Right);
            }
            Page(p, "孙叔敖摊开舆图：“粮在十三行的船上，路在江陵、应天、杭州、扬州。北境十一城，至少要下六座，粮道才接得上京城；少一座，京城就是孤军。”", Left);
            if (bear)
            {
                Page(p, "“所以，六城之后，才进京城。”熊侣转向你，“寡人命你为北伐大元帅，假节钺。楚军、江湖客卿、十三行粮道，都听你调遣。养由基先生只肯射一箭，这一箭，也交给你。”", Right);
                Page(p, "“京城之下，还有飞龙门与北境残部。寡人要的不是一座空城，是天下再不用年年打仗。”他顿了顿，声音低下去，“至于寡人这顶王冠——楚法有定：非熊氏宗室，不得承大统。你不必跪，也不必争。你只管替楚人，把北境带回来。”", Right);
            }
            else
            {
                Page(p, "“所以，六城之后，才进京城。”石防夏把兵符推到你面前，“南楚以副掌门为北伐大元帅，假节钺。楚军、江湖客卿、十三行粮道，都听你调遣。”", Right);
                Page(p, "“京城之下，还有飞龙门与北境残部。南楚要的不是一座空城，是天下再不用年年打仗。”石防夏顿了顿，声音低下去，“至于那顶王冠——楚法有定：非熊氏宗室，不得承大统。你不必跪，也不必争。你只管替楚人，把北境带回来。”", Right);
            }
            if (xc)
            {
                Page(p, "熊雏把王妹令箭放在案上：“北伐，我与你同去。别把名字，当成数字。”", Left);
            }
            else
            {
                Page(p, "案上摆着一支旧令箭。石防夏把它推到你面前：“这是王妹贺州时留下的。她没能来，你带着它去——别把名字，当成数字。”", Left);
            }

            List<SinglePlotChoiceData> ch = Choices();
            Choice(ch, "受命：率南楚之众，北向问鼎", "HideInteractUI", "");
            JumpChoice(ch, "暂缓：容我再思", deferPlotId);
            if (bear)
            {
                Page(p, "殿外，三军列阵，旌旗压江。熊侣最后看了你一眼：“贺州之后，寡人等了你三年。今日，寡人把兵符交给你。”", Narr, ch);
            }
            else
            {
                Page(p, "殿外，三军列阵，旌旗压江。石防夏最后看了你一眼：“贺州之后，南楚等了三年。今日，南楚把兵符交给你。”", Narr, ch);
            }
            return p;
        }

        internal static PlotData BuildDefer(int id, int targetHeroId)
        {
            PlotData p = NewPlot(id, "南境主线·南征北伐·暂缓", targetHeroId);
            End(p, "朝议未决。没有人催你：“三年都等了，不差这一日。想好了，再回郢都。”城外的旗，仍在风里等。", Narr, "离开");
            return p;
        }

        // ── 动态：城下会战 ────────────────────────────────────────────────────

        internal static PlotData BuildSiegePlaceholder(int id, int targetHeroId)
        {
            PlotData p = NewPlot(id, "南境主线·南征北伐·城下会战", targetHeroId);
            Page(p, "北伐军抵北境城下。守军闭门登城，斥候正在探明诸派旗号。", Narr);
            End(p, "此页为兜底页；若正文未能重建，仍可关闭回到地图，不会改属或发奖。", Narr, "暂缓");
            return p;
        }

        internal static PlotData BuildResultPlaceholder(int id, int targetHeroId)
        {
            PlotData p = NewPlot(id, "南境主线·南征北伐·战报", targetHeroId);
            End(p, "北伐战报正在整理。若正文未能重建，关闭此页即可；已结算的归属与奖励不会重复。", Narr, "收好战报");
            return p;
        }

        internal static PlotData BuildDynamic(WorldData wd, string key, int id, int targetHeroId, int plotBase)
        {
            if (wd == null) return null;
            if (key == "north_oath") return BuildOathCore(wd, id, targetHeroId, plotBase + MainStoryIds.NorthDefer);
            int area = FlagInt(wd, "nanzhu_north_target");
            if (area < 0) return null;
            if (key == "north_siege") return BuildSiege(id, targetHeroId, wd, area, plotBase);
            if (key == "north_result") return BuildResult(id, targetHeroId, wd, area);
            return null;
        }

        private static PlotData BuildSiege(int id, int targetHeroId, WorldData wd, int areaId, int plotBase)
        {
            PlotData p = NewPlot(id, "南境主线·南征北伐·" + CityName(wd, areaId) + "城下会战", targetHeroId);
            int[] fixedIds = ParseIds(Flag(wd, "nanzhu_north_fixed_" + areaId));
            int[] extraIds = ParseIds(Flag(wd, "nanzhu_north_extra_" + areaId));
            bool rolled = FlagBool(wd, "nanzhu_north_roll_" + areaId);
            int count = CitiesDone(wd);
            int owner = FlagInt(wd, "nanzhu_north_owner_" + areaId);
            string city = CityName(wd, areaId);
            string ownerName = owner < 0 ? "无主守军" : ForceName(wd, owner);
            string fixedNames = JoinForceNames(wd, fixedIds);
            string extraNames = JoinForceNames(wd, extraIds);
            bool capital = areaId == MainStoryIds.AreaJingcheng;

            if (capital)
            {
                Page(p, "六城已下，粮道已通。北伐军自南而来，营火连天，直抵京城城下。城头" + ownerName + "的旗还在，可谁都知道，这是北境最后一局。", Narr);
            }
            else
            {
                Page(p, "北伐军抵" + city + "城下。麾下是南楚子弟、十三行的粮船、江湖中应约而来的宗师；你以副掌门、北伐大元帅的身份，把中军大旗插在了城外。", Narr);
            }
            Page(p, "斥候报：城主持有者为" + ownerName + "；最近的两派" + fixedNames + "也已登城。城下会战，至少要与这三派交手。", Narr);
            if (rolled && extraIds.Length > 0)
            {
                Page(p, "又有三路旗号从四野赶来：" + extraNames + "。他们未必肯为" + ownerName + "赴死，但今日既来了，便都要在城下见个分晓。", Narr);
            }
            else
            {
                Page(p, "斥候又探了半日：四野并无援军。北境诸派都在看，谁先流血，谁先低头。", Narr);
            }
            Page(p, "你展开舆图：已克 " + count + "/6 城。粮在十三行的船上，路在孙叔敖的算筹里；身后是养由基的弓，身侧是南楚诸将与江湖客卿。城上的人，在等你的鼓声。", Narr);

            List<SinglePlotChoiceData> ch = Choices();
            Choice(ch, "开战：擂鼓攻城，与守军各派见个分晓", "HideInteractUI", "");
            JumpChoice(ch, "暂缓：再探敌情", plotBase + MainStoryIds.NorthDefer);
            Page(p, "鼓声三通，三军列阵。你披甲升帐，把最后的军令压在案上：此战之后，" + city + "与它的附属村镇，都归南楚。", Narr, ch);
            return p;
        }

        // ── 动态：战报 / 终局 ─────────────────────────────────────────────────

        private static PlotData BuildResult(int id, int targetHeroId, WorldData wd, int areaId)
        {
            string city = CityName(wd, areaId);
            string outcome = Flag(wd, "nanzhu_north_outcome_" + areaId);
            string outcomeText = outcome == "great" ? "大胜" : "险胜";
            int count = CitiesDone(wd);
            int[] fixedIds = ParseIds(Flag(wd, "nanzhu_north_fixed_" + areaId));
            int[] extraIds = ParseIds(Flag(wd, "nanzhu_north_extra_" + areaId));
            string fixedNames = JoinForceNames(wd, fixedIds);
            string extraNames = JoinForceNames(wd, extraIds);
            string villages = VillageNames(wd, areaId);
            bool capital = areaId == MainStoryIds.AreaJingcheng && FlagBool(wd, "nanzhu_north_capital_done");

            PlotData p = NewPlot(id, "南境主线·南征北伐·" + city + "战报", targetHeroId);
            if (!capital)
            {
                Page(p, "城下鼓声停了。这一战，南楚" + outcomeText + "。你与" + fixedNames + (extraIds.Length > 0 ? "及" + extraNames + "援军" : "") + "各派轮番接战，城头旗号终于倒下。", Narr);
                Page(p, city + "城门洞开。南楚的旗从城门一路插上城楼；" + (string.IsNullOrEmpty(villages) ? "城中附属村镇随城归附。" : villages + "等附属村镇也一并归南楚。"), Narr);
                Page(p, "已克 " + count + "/6 座北境主城。孙叔敖的驿马连夜南报；" + (count >= 6 ? "京城，已在舆图上亮起。" : "还差 " + (6 - count) + " 城，粮道才接得上京城。"), Narr);
                End(p, "你命人出榜安民，锁好府库，把降旗与舆图一并收好。下一战，由你选。", Narr, "出榜安民");
                return p;
            }

            // 京城终局
            bool bear = HeroAlive(wd, MainStoryIds.HeroBear);
            bool xc = XiongChuAvailable(wd);
            int ownerId = FlagInt(wd, "nanzhu_north_owner_" + areaId);
            string ownerName = ownerId < 0 ? "守军" : ForceName(wd, ownerId);
            if (string.IsNullOrEmpty(fixedNames))
            {
                // 极端旧档/其他路径已控京城：未打城下会战，没有守军名单（评审 T10 预属分支）。
                Page(p, "京城城门已开。南楚的旗自南而入，未遇一战；北伐军列阵城外，把最后一份军令收进鞘中。", Narr);
            }
            else
            {
                Page(p, "京城城头，" + ownerName + "的旗终于落下。这一战，南楚" + outcomeText + "；你与" + fixedNames + (extraIds.Length > 0 ? "、" + extraNames : "") + "在城下各派接战，从清晨杀到日暮。", Narr);
            }
            Page(p, "北方十一城的驿马在官道上跑了一夜。南楚的旗，从贺州一路插到了京城；" + (string.IsNullOrEmpty(villages) ? "京城的附属村镇随城归附。" : villages + "也一并归南楚。") + "尚有未克之城，闻京城已下，皆传檄而定。", Narr);
            if (bear)
            {
                Page(p, "熊侣没有进京。他站在郢都王台上，遥望北方，对群臣说：“寡人求了一辈子南北归一；今日归一，不是把北境踩在脚下，是把刀收进鞘里。”", Right);
            }
            else
            {
                Page(p, "郢都王台空着。熊侣没能等到这一天；石防夏把国书展开：“大王遗命：北伐功成，南北归一。不是把北境踩在脚下，是把刀收进鞘里。”", Narr);
            }
            Page(p, "孙叔敖在算粮，屈原在写《离骚》的最后一章，养由基把弓收进匣中：“这一箭，终究没射出去。”石防夏说，老臣看见了，楚旗真的到了京城。", Narr);
            Page(p, "你没有坐那顶王冠。楚法有定：非熊氏宗室，不得承大统。" + (bear ? "熊侣仍是南楚皇帝；" : "王台由熊氏宗室与群臣共守；") + "你以副掌门、北伐大元帅的身份，把兵符交还王台。", Narr);
            if (xc)
            {
                Page(p, "熊雏站在王台侧，把那卷补完的名册递给你：“当年你把北境死者的名字也写上了。今日，北境也把你的名字，写进了楚史。”", Left);
            }
            else
            {
                Page(p, "王台侧，那卷补完的名册静静摆着：当年你把北境死者的名字也写上了。今日，北境也把你的名字，写进了楚史。", Narr);
            }
            End(p, "史官落笔：南征北伐，六城定鼎。自此南北归一，天下再无南北。", Narr, "收兵，南北归一");
            return p;
        }
    }
}
