using System;
using Il2Cpp;
using UnityEngine;
using Il2CppSystem.Collections.Generic;

namespace DragonMapExpansion
{
    /// <summary>
    /// 南境主线 / 南北归一：全部原生 PlotData 的文本与页面。
    /// 由 MainStoryRuntime 按 key 创建并注册到 GameDataController.PlotDataBase。
    /// 规则：所有剧情末页必须有可点击选项（v3.8.1 卡死教训）；分支末页用“离开;HideInteractUI”。
    /// </summary>
    internal static class MainStoryPlots
    {
        private const HeroFaceHightLightType Narr = (HeroFaceHightLightType)3;
        private const HeroFaceHightLightType Right = (HeroFaceHightLightType)0;
        private const HeroFaceHightLightType Left = (HeroFaceHightLightType)1;

        internal static PlotData Build(string key, int id, int targetHeroId, int plotBase)
        {
            switch (key)
            {
                case "annan_main": return AnnanMain(id, targetHeroId, plotBase);
                case "annan_yue": return AnnanTail(id, targetHeroId, "yue");
                case "annan_chu": return AnnanTail(id, targetHeroId, "chu");
                case "annan_shang": return AnnanTail(id, targetHeroId, "shang");
                case "annan_he": return AnnanTail(id, targetHeroId, "he");

                case "youzhou_main": return YouzhouMain(id, targetHeroId, plotBase);
                case "youzhou_penglai": return YouzhouSide(id, targetHeroId, plotBase, "penglai");
                case "youzhou_shaolin": return YouzhouSide(id, targetHeroId, plotBase, "shaolin");
                case "youzhou_neutral": return YouzhouSide(id, targetHeroId, plotBase, "neutral");
                case "youzhou_push": return YouzhouTalk(id, targetHeroId, true);
                case "youzhou_quiet": return YouzhouTalk(id, targetHeroId, false);

                case "wending_sworn": return WendingSworn(id, targetHeroId);
                case "wending_capital_main": return WendingCapitalMain(id, targetHeroId, plotBase);
                case "wending_unify": return WendingCapitalTail(id, targetHeroId, "unify");
                case "wending_people": return WendingCapitalTail(id, targetHeroId, "people");
                case "wending_watch": return WendingCapitalTail(id, targetHeroId, "watch");
                case "wending_against": return WendingCapitalTail(id, targetHeroId, "against");

                case "hezhou_main": return HezhouMain(id, targetHeroId);

                case "nanbei_intro": return NanbeiIntro(id, targetHeroId);
                case "nanbei_13_main": return ThirteenMain(id, targetHeroId, plotBase);
                case "nanbei_13_keep": return ThirteenTail(id, targetHeroId, "keep");
                case "nanbei_13_clear": return ThirteenTail(id, targetHeroId, "clear");
                case "nanbei_13_board": return ThirteenTail(id, targetHeroId, "board");
                case "nanbei_blood_main": return BloodMain(id, targetHeroId, plotBase);
                case "nanbei_blood_absorb": return BloodTail(id, targetHeroId, "absorb");
                case "nanbei_blood_destroy": return BloodTail(id, targetHeroId, "destroy");
                case "nanbei_blood_deal": return BloodTail(id, targetHeroId, "deal");
                case "nanbei_final_main": return FinalMain(id, targetHeroId, plotBase);
                case "bear_let": return BearTail(id, targetHeroId, "let");
                case "bear_co": return BearTail(id, targetHeroId, "co");
                case "bear_die": return BearTail(id, targetHeroId, "die");

                case "xiongchu_bond": return NorthwardPlots.BuildXiongChuBond(id, targetHeroId);
                case "north_oath": return NorthwardPlots.BuildOath(id, targetHeroId, plotBase + MainStoryIds.NorthDefer);
                case "north_defer": return NorthwardPlots.BuildDefer(id, targetHeroId);
                case "north_siege": return NorthwardPlots.BuildSiegePlaceholder(id, targetHeroId);
                case "north_result": return NorthwardPlots.BuildResultPlaceholder(id, targetHeroId);
            }

            if (key.StartsWith("wending_", StringComparison.Ordinal) && key.EndsWith("_main", StringComparison.Ordinal))
            {
                string sect = key.Substring("wending_".Length, key.Length - "wending_".Length - "_main".Length);
                int index = MainStoryIds.WendingIndexByKey(sect);
                if (index >= 0) return WendingSectMain(id, targetHeroId, plotBase, index);
            }
            if (key.StartsWith("wending_", StringComparison.Ordinal) && (key.EndsWith("_friend", StringComparison.Ordinal) || key.EndsWith("_defeated", StringComparison.Ordinal)))
            {
                bool friend = key.EndsWith("_friend", StringComparison.Ordinal);
                string suffix = friend ? "_friend" : "_defeated";
                string sect = key.Substring("wending_".Length, key.Length - "wending_".Length - suffix.Length);
                int index = MainStoryIds.WendingIndexByKey(sect);
                if (index >= 0) return WendingSectTail(id, targetHeroId, index, friend);
            }
            if (key.StartsWith("city_", StringComparison.Ordinal))
            {
                string num = key.Substring("city_".Length);
                int areaId;
                if (int.TryParse(num, out areaId)) return CityMain(id, targetHeroId, areaId);
            }

            return null;
        }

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

        // ── 第一幕 · 安南·铜柱之南 ──────────────────────────────────────────

        private static PlotData AnnanMain(int id, int targetHeroId, int plotBase)
        {
            PlotData p = NewPlot(id, "南境主线·安南铜柱", targetHeroId);
            Page(p, "龙编渡口，交趾故道。半截铜柱没在藤蔓里，柱身汉隶已漫漶，却还有人年年上香。越人头人、十三行管事、南楚押运使团，三方在柱下僵着。", Narr);
            Page(p, "越人头人：“汉人立一根柱，说这是界；我们拜了三百年，它成了神。如今楚人又抬一根新的来，是要我们连神也换一个？”", Left);
            Page(p, "十三行管事：“货在海上走，路在岸上走。岸上的人不认路，船就得停。停一天，南楚的米就贵一分。”", Left);
            Page(p, "一个未着甲胄的年轻将领站在人群里，只亮出一块禁军腰牌。他便是约你前来的“熊定”。", Narr);
            Page(p, "熊定：“铜柱立在哪儿，不取决于谁打赢了，取决于谁能让这里的人明天还愿意开门做生意、下田插秧。你信不信？”", Right);
            Page(p, "你看着他。他笑了一下，把话头抛回来：“你是名满江湖的#PlayerName#，今日这柱，你说该怎么立？”", Narr);
            List<SinglePlotChoiceData> ch = Choices();
            JumpChoice(ch, "护越人：让越人重立旧碑，新祭器改为共祀", plotBase + MainStoryIds.AnnanYue);
            JumpChoice(ch, "护南楚：替熊定收拢祭器，以楚礼重立", plotBase + MainStoryIds.AnnanChu);
            JumpChoice(ch, "护商路：先保十三行货船，以商止争", plotBase + MainStoryIds.AnnanShang);
            JumpChoice(ch, "两边周旋：汉碑存、楚祭入、越人主祭，三方共立", plotBase + MainStoryIds.AnnanHe);
            Page(p, "铜柱无言。你要在这根柱子前，落下第一子。", Narr, ch);
            return p;
        }

        private static PlotData AnnanTail(int id, int targetHeroId, string choice)
        {
            PlotData p = NewPlot(id, "南境主线·安南铜柱·终", targetHeroId);
            if (choice == "yue")
            {
                Page(p, "你帮越人把旧碑扶正，把楚人新抬来的祭器摆进共祀的棚里。越人头人沉默很久，终于让人把扣下的货船放了。", Narr);
                Page(p, "熊定在一旁看着，没拦。事后他才说：“你心软。可你看得见人——这比会算账难。”", Right);
                Page(p, "十三行的管事脸色不太好看，却也没再说什么。", Narr);
            }
            else if (choice == "chu")
            {
                Page(p, "你替熊定收拢祭器，以楚礼重立。越人不再上前，却也没有散，只是远远看着。", Narr);
                Page(p, "熊定拍了拍你的肩：“你站在楚这边，我很高兴——虽然你未必是替楚说话。”", Right);
                Page(p, "他回头看了看那根柱子，声音低了些：“我若是楚王，也会在这根柱子前站很久。”", Right);
            }
            else if (choice == "shang")
            {
                Page(p, "你先保十三行的货船，让管事出面补了越人的损失。商路通了，铜柱的事反倒有了转圜。", Narr);
                Page(p, "熊定笑：“你比我想的会算。南楚的米价，今日总算没涨。”", Right);
                Page(p, "十三行管事递来一节竹牌：“交趾商路凭证。往后在南海、安南，凭这个说话。”", Narr);
            }
            else
            {
                Page(p, "你让越人、楚人、十三行各退一步：汉碑存，楚祭入，越人主祭。三方都不算满意，却都点了头。", Narr);
                Page(p, "熊定看了你很久：“你比我想的会算，也比我更会做人。这柱立得住。”", Right);
                Page(p, "十三行管事也递来一节竹牌：“交趾商路凭证。往后在南海、安南，凭这个说话。”", Narr);
            }
            End(p, "渡口的风把铜柱上的苔吹落了一点。熊定望着北边，像在等一个很远的日子。", Narr, "离开");
            return p;
        }

        // ── 第三幕 · 幽州·剑与禅 ──────────────────────────────────────────

        private static PlotData YouzhouMain(int id, int targetHeroId, int plotBase)
        {
            PlotData p = NewPlot(id, "南境主线·幽州剑禅", targetHeroId);
            Page(p, "幽州城北，少林设“护法别院”，施粥、编户、巡夜；城东，蓬莱立“剑庐”，护商旅、收流民。茅山山门紧闭，南宫瑶称病。这座城名义上还是茅山的，可谁的人多，谁说了算。", Narr);
            Page(p, "空闻大师：“北境乱了百年，少林不站出来，难道等下一个魔头来立规矩？楚王远在南边，他懂什么北境？”", Right);
            Page(p, "吕寻峰：“蓬莱不争天下，只争一口气：剑在，人就不能跪着活。可剑不能当饭吃。熊大人带来的药与粮，比剑实在。”", Left);
            Page(p, "熊定带着十几条商船与一批药材，站在蓬莱剑庐的檐下。他仍是那身南楚禁军的青衫，却没人敢真把他当寻常禁军。", Narr);
            Page(p, "熊定：“蓬莱弱，少林强。弱的那个才会记得谁帮过它；强的那个，只会觉得天下都该听它的。”", Right);
            Page(p, "南宫瑶远远看着：“幽州不是谁的棋盘。你们打完了，拍拍屁股走人，剩下的人还要在这儿过日子。”", Left);
            Page(p, "夜里，熊定在酒肆后巷温了一壶酒等你。幽州这盘棋，你打算替谁落子？", Narr);
            List<SinglePlotChoiceData> ch = Choices();
            JumpChoice(ch, "助蓬莱：替弱派守住剑庐，不让少林一家独大", plotBase + MainStoryIds.YouzhouPenglai);
            JumpChoice(ch, "助少林：替北境立一个秩序，压下蓬莱", plotBase + MainStoryIds.YouzhouShaolin);
            JumpChoice(ch, "两不相帮：促成“幽州之约”，让两派各退一步", plotBase + MainStoryIds.YouzhouNeutral);
            Page(p, "熊定把酒杯推到你面前：“三杯酒，三条路。你选哪一条？”", Right, ch);
            return p;
        }

        private static PlotData YouzhouSide(int id, int targetHeroId, int plotBase, string side)
        {
            PlotData p = NewPlot(id, "南境主线·幽州夜谈", targetHeroId);
            if (side == "penglai")
            {
                Page(p, "你替蓬莱守住了剑庐与粮道。少林退驻城北，没有翻脸，却把账记在了心里。", Narr);
                Page(p, "吕寻峰没有谢你，只说：“蓬莱记得这一回。可熊大人给的是药，不是粮；药吊着命，可长不出肉。”", Left);
                Page(p, "夜更深。熊定把残酒一饮而尽，脸上没什么得意，倒像刚下完一盘算好的棋：“你问我为什么帮蓬莱？我看你顺眼。也看看你，会不会变成第二个少林。”", Right);
            }
            else if (side == "shaolin")
            {
                Page(p, "你替少林压下蓬莱。城北的粥棚排起了长队，城东的剑庐关了门。", Narr);
                Page(p, "空闻合十：“施主慈悲。北境若无秩序，死的人只会更多。”", Right);
                Page(p, "熊定在夜里等你，神色淡淡：“你帮少林，我不拦。可你今日帮它压了蓬莱，明日它就会觉得，天下都该听它的。到那时，你拿什么拦？”", Right);
            }
            else
            {
                Page(p, "你促成了“幽州之约”：两派各退一步，共管粥棚与剑庐，茅山出面作保。谁都没赢，谁都没死。", Narr);
                Page(p, "南宫瑶把茶盏放下：“这才是幽州人想要的。”", Left);
                Page(p, "熊定看着你，像重新认识了一遍：“你比我还沉得住气。让谁也吃不掉谁——这才是最难的一步棋。”", Right);
            }
            Page(p, "酒过三巡，他忽然不说话了。你心里那些疑问，也到了该出口的时候：一个南楚禁军，为何能让十三行的船改道？为何少林知客见他如见王侯？", Narr);
            List<SinglePlotChoiceData> ch = Choices();
            JumpChoice(ch, "追问到底：把话挑明", plotBase + MainStoryIds.YouzhouPush);
            JumpChoice(ch, "不点破：继续陪他把这杯酒喝完", plotBase + MainStoryIds.YouzhouQuiet);
            Page(p, "巷口的风灯晃了一下。你决定——", Narr, ch);
            return p;
        }

        private static PlotData YouzhouTalk(int id, int targetHeroId, bool push)
        {
            PlotData p = NewPlot(id, "南境主线·幽州摊牌", targetHeroId);
            if (push)
            {
                Page(p, "你把酒杯放下：“熊定，你到底是谁？你要北境怎样？”", Left);
                Page(p, "他沉默片刻，把“熊定”二字轻轻放回桌上，像卸下一层甲。", Narr);
                Page(p, "熊定：“‘熊定’是我行走北境的名字。我乃南楚之主，熊侣。至于我要什么——我要一个不会一统的北境。”", Right);
                Page(p, "熊侣：“我若只讲仁义，南楚的米过不了江；我若只讲利害，今日就不必亲自来幽州。蓬莱不是我的刀，它是北境的一根刺——少林想拔，我就偏偏让它留着。”", Right);
                Page(p, "熊侣：“你问我是不是在利用蓬莱？是。可我也在利用你——看你值不值得我把南楚的下一步，压在你身上。”", Right);
                Page(p, "“你早就知道了，是不是？”他笑了笑，“那就别在他面前说破，他这人，最怕被人看穿。”——窗外，熊雏的声音轻得像叹息。", Narr);
            }
            else
            {
                Page(p, "你没有点破。只是把酒替他满上，问了一句：“北境，一定要这样乱着吗？”", Left);
                Page(p, "熊定看着杯里的月影，很久才说：“乱着，总比只剩一个声音好。你信不信，若今日我帮少林，明日北境连这杯酒都不会有。”", Right);
                Page(p, "他抬眼看你，像看穿了你的沉默：“你早就知道了，是不是？你比我想的沉得住气。”", Right);
                Page(p, "“那就先别说破。”他把最后一口酒喝完，“等郢都的酒喝完，我一次说清。”", Right);
            }
            End(p, "酒尽。更鼓从城北传来，佛号与剑鸣都歇了。幽州这一夜，你看见了熊侣的另一副面孔。", Narr, "离开");
            return p;
        }

        // ── 第四幕 · 问鼎·京城观兵 ────────────────────────────────────────

        private static PlotData WendingSworn(int id, int targetHeroId)
        {
            PlotData p = NewPlot(id, "南境主线·郢都誓师", targetHeroId);
            Page(p, "郢都校场。楚王熊侣着玄朱王服登台，三军列阵，旌旗压江。他开口第一句不是“讨伐”，而是：“今年不问鬼神，只问鼎。”", Narr);
            Page(p, "那人站在台上，褪去了禁军青衫，换上玄黑朱红王服。你这才明白——或者说，你早已明白：“熊定”只是他行走江湖的名字。", Narr);
            Page(p, "熊侣：“寡人不是去灭北境。寡人是去让北境知道：楚的兵，能走到京城。”", Right);
            Page(p, "屈原出列：“大王，鼎在京城，可百姓在田里。您问鼎，谁来信您问的是百姓？”", Left);
            Page(p, "伍举、苏从附议。孙叔敖捧着粮册：“十三行的船能撑到秋天；再往后，要看天。”", Narr);
            Page(p, "熊雏监国，养由基持弓立于台侧。熊侣把“三路并进”的军令交到你手里：福州、江陵、应天三城，药王谷、霹雳堂、飞龙门三派，随你先后。", Narr);
            Page(p, "熊侣：“你曾问我，为什么帮蓬莱。今日跟寡人走一趟，你会看到更大的局。克制的，才是最大的野心。”", Right);
            End(p, "你接过军令。楚歌从城头响起，一路压向北境。", Narr, "领命");
            return p;
        }

        private static PlotData WendingSectMain(int id, int targetHeroId, int plotBase, int index)
        {
            string place = MainStoryIds.WendingPlaceNames[index];
            string sect = MainStoryIds.WendingSectNames[index];
            string leader = MainStoryIds.WendingLeaders[index];
            PlotData p = NewPlot(id, "南境主线·问鼎·" + place, targetHeroId);
            if (index == 0)
            {
                Page(p, "福州城下，大隐阁没有闭门。道无名立于城楼，身后书阁已空了大半——若楚军破城，他宁可焚书，也不留给南楚。", Narr);
                Page(p, "道无名：“天下需不需要一个主人？楚王，你答得出，福州便开；答不出，这些书就与我同焚。”", Right);
                Page(p, "逍遥生在一旁低声道：“他们来得比我想的快。你若只要一座空城，便用强；若想要大隐阁的心，便用理。”", Left);
            }
            else if (index == 1)
            {
                Page(p, "江陵城坚，武当派以阵法守城。张青蓬站在城头，不问兵势，只问一句：“破城之后，道观可留？”", Narr);
                Page(p, "张青蓬：“无为，不是不争；是知道争到最后，总得留一点不争的东西。楚王要的，是城，还是道？”", Right);
                Page(p, "楚军阵前，熊侣没有答话，只把目光投向你。", Narr);
            }
            else if (index == 2)
            {
                Page(p, "应天城中，丐帮人海巷战，最不怕攻城。朱断岳立在街口，先问：“楚军进城，抢不抢粮？”", Narr);
                Page(p, "朱断岳：“你楚王问鼎，问的是周天子的鼎，还是我们这些人的饭碗？”", Right);
                Page(p, "郭淮在人群里抱臂看着：“你比楚王更像个江湖人。今日若能不扰民，应天让你一条路。”", Left);
            }
            else if (index == 3)
            {
                Page(p, "药王谷中，药香盖过了杀气压。皇甫青衫不问立场，只问：“城外那些伤兵，谁来救？”", Narr);
                Page(p, "皇甫青衫：“医者不能在乱世里中立，可医者总得先救人。楚王若允谷中不驻兵、伤员皆可入谷，药王谷不助少林。”", Right);
            }
            else if (index == 4)
            {
                Page(p, "霹雳堂外，硫磺味刺鼻。雷震天把火折子一明一暗地转着，只认一句话：“谁给的路宽？”", Narr);
                Page(p, "雷震天：“楚王的兵若断了我的硫磺商路，我自然跟他谈。可谈完之后，火药卖给谁，得看谁的价高。”", Right);
            }
            else
            {
                Page(p, "飞龙门总坛，骑兵列阵，京畿门户。赵破虏横枪立马：“想过飞龙门，先问过我手里的枪。”", Narr);
                Page(p, "赵胤宗策马而出：“都少说两句。楚王要的是问鼎，不是灭门；飞龙门要的是京畿安稳，不是陪葬。能谈，就别让儿郎白死。”", Left);
            }
            Page(p, "两军对峙。你可以用理、用势，也可以用刀兵。", Narr);
            List<SinglePlotChoiceData> ch = Choices();
            JumpChoice(ch, "以理服人：留其山门，收其心", plotBase + MainStoryIds.WendingSectFriendOffset(index));
            JumpChoice(ch, "以力破之：击溃其主力，夺其城", plotBase + MainStoryIds.WendingSectDefeatedOffset(index));
            Page(p, "楚军的鼓声停了。你向前一步——", Narr, ch);
            return p;
        }

        private static PlotData WendingSectTail(int id, int targetHeroId, int index, bool friend)
        {
            string place = MainStoryIds.WendingPlaceNames[index];
            string sect = MainStoryIds.WendingSectNames[index];
            string leader = MainStoryIds.WendingLeaders[index];
            PlotData p = NewPlot(id, "南境主线·问鼎·" + place + (friend ? "·收服" : "·击败"), targetHeroId);
            if (friend)
            {
                if (index == 0) Page(p, "你允诺典籍不毁、书院不废。道无名让开城楼，逍遥生亲自捧着一卷旧书走出来：“你们来得比我想的快，还好，书还在。”", Narr);
                else if (index == 1) Page(p, "你允诺道观不毁。张青蓬撤去阵法，带弟子退入后山：“无为者，知止。今日止于江陵，也算全了一段道缘。”", Narr);
                else if (index == 2) Page(p, "你下令不扰民、开仓放粮。朱断岳让开街口，郭淮把酒壶抛给你：“应天这路，今日让给一个懂江湖的人。”", Narr);
                else if (index == 3) Page(p, "你允诺谷中不驻兵、伤员皆可入谷。皇甫青衫收回毒阵，只留一句话：“今日之后，两边的伤兵，我都救。”", Narr);
                else if (index == 4) Page(p, "你以商路换合作。雷震天把火折子按灭：“成交。火药不炸楚军，但你也别指望我替楚王拼命。”", Narr);
                else Page(p, "赵胤宗出面说和，赵破虏收枪让路：“京畿门户让给楚军。可飞龙门的马，只认自己的主人。”", Narr);
                Page(p, "熊侣在军前勒马，声音不高不低：“好。能收其心，比夺其城更难。只是别以为，今日服你的人，明日就不会反你。”", Right);
            }
            else
            {
                if (index == 0) Page(p, "楚军破门而入。道无名被亲兵护着退向后山，半个书阁烧成了灰。逍遥生立在火里，笑得极冷：“你们来晚了，也来得太早了。”", Narr);
                else if (index == 1) Page(p, "武当阵法被撕开一道口子。张青蓬拂尘断成两截，被弟子搀下城头。江陵城头，第一次插上了南楚的旗。", Narr);
                else if (index == 2) Page(p, "巷战从午后杀到黄昏。朱断岳断了一条臂，仍堵在街口；郭淮带着最后一批弟子退入民巷。应天，是踩着尸骨拿下的。", Narr);
                else if (index == 3) Page(p, "药王谷被攻破。皇甫青衫被逼到药炉前，仍先给一个楚军伤兵止了血，才抬头看你：“你们赢了，可这谷里从此没有不杀人的药了。”", Narr);
                else if (index == 4) Page(p, "霹雳堂的火药库被点。雷震天在火光里大笑：“好！够狠！可你记住，火药这东西，炸了敌人，也会炸自己。”", Narr);
                else Page(p, "飞龙门骑兵冲阵，赵破虏一杆长枪连挑数名楚将。直到赵胤宗横马拦在他面前，他才勒住缰绳，退入京城。", Narr);
                Page(p, "熊侣看着城下的血，沉默了很久：“你替我拿下了城。可记着，今日血洗过的地方，来日要用人命和粮食去填。”", Right);
            }
            End(p, "军令更新：兵临京城。", Narr, "离开");
            return p;
        }

        private static PlotData WendingCapitalMain(int id, int targetHeroId, int plotBase)
        {
            PlotData p = NewPlot(id, "南境主线·京城观兵", targetHeroId);
            Page(p, "京城城门外，洛水故道，周庙旧鼎立于高台。飞龙门残部列阵于后，不战；周室只派出一位无名老臣。熊侣陈兵于野，始终没有进城。", Narr);
            Page(p, "周室使者：“鼎之轻重，在德不在鼎。”", Left);
            Page(p, "熊侣：“德在人心。可人心，是要用粮、用兵、用命去称的。寡人今日来，只想问一句：周的德，还称得起这鼎吗？”", Right);
            Page(p, "熊侣命养由基射鼎。弓弦响处，一箭正中鼎耳，铜屑迸落。养由基收弓：“箭无眼，臣替大王试一试这鼎的分量。”", Narr);
            Page(p, "熊侣：“鼎不移，兵不进。寡人问过了。”", Right);
            Page(p, "他转身看向你：“你曾问我，为什么不取京城。取了京城，我就要养整个北境；我的粮在十三行的船上，我的兵在南楚的田里。我问鼎，是问给天下看，也是问给自己看。”", Right);
            Page(p, "主角：“你把野心藏在克制里。”熊侣：“克制，才是最大的野心。等有一天，你能吞下北境——那才是该问鼎的人。”", Left);
            Page(p, "风吹过旧鼎。你站在楚军与周庙之间，心里有一个必须说出口的答案。", Narr);
            List<SinglePlotChoiceData> ch = Choices();
            JumpChoice(ch, "“天下终究要一统，晚痛不如早痛。”", plotBase + MainStoryIds.WendingUnify);
            JumpChoice(ch, "“在德不在鼎。你得先让北境的人认你。”", plotBase + MainStoryIds.WendingPeople);
            JumpChoice(ch, "“我只看着。”", plotBase + MainStoryIds.WendingWatch);
            JumpChoice(ch, "“以力问鼎，问得了一时，问不了一世。”", plotBase + MainStoryIds.WendingAgainst);
            Page(p, "熊侣看着你，等你的回答。", Right, ch);
            return p;
        }

        private static PlotData WendingCapitalTail(int id, int targetHeroId, string stance)
        {
            PlotData p = NewPlot(id, "南境主线·问鼎·答", targetHeroId);
            if (stance == "unify")
            {
                Page(p, "“天下终究要一统，晚痛不如早痛。”你说。", Left);
                Page(p, "熊侣笑了一下，那笑里有欣赏，也有警惕：“你像我。像得让我有点不放心。”", Right);
                Page(p, "“今日我替天下问过了。他日若有人来取鼎，希望你记得：取鼎不难，难的是让鼎底下的人肯种田。”", Right);
            }
            else if (stance == "people")
            {
                Page(p, "“在德不在鼎。你得先让北境的人认你。”你说。", Left);
                Page(p, "熊侣沉默片刻，缓缓点头：“你比我会收买人心。”", Right);
                Page(p, "“我今日退兵，不是不想取，是取了也守不住。要让人认，先得让人活。”", Right);
            }
            else if (stance == "watch")
            {
                Page(p, "“我只看着。”你说。", Left);
                Page(p, "熊侣看了你很久：“看着的人，往往最后才出手。好，寡人今日也看着。”", Right);
                Page(p, "他拨转马头，楚军如潮退去。你留在原地，把那尊鼎的样子记在了心里。", Narr);
            }
            else
            {
                Page(p, "“以力问鼎，问得了一时，问不了一世。”你说。", Left);
                Page(p, "熊侣的笑意淡了，却没有发怒：“你不同意我，却还跟我来问鼎。你比我想的复杂。”", Right);
                Page(p, "“那就看着。看是我对，还是你对。”", Right);
            }
            End(p, "楚军退兵。京城城头无人欢呼，京畿的田里却有人悄悄松了口气。", Narr, "离开");
            return p;
        }

        // ── 第五幕 · 贺州·钟离之影（含“止戈为武”定稿对白）────────────────

        private static PlotData HezhouMain(int id, int targetHeroId)
        {
            PlotData p = NewPlot(id, "南境主线·贺州之战", targetHeroId);
            Page(p, "北境十一家会盟，少林空闻挂帅，大隐阁起草檄文：“楚王僭问周鼎，无道。”联军号称十万，直扑南楚行都贺州。各派面上同仇敌忾，暗里各怀心思。", Narr);
            Page(p, "贺州城内，熊侣、熊雏、孙叔敖、屈原、子反、子重、养由基皆在；十三行的船队沿水路运粮，血影楼的暗线已出城。熊侣看着你：“你来了。今日不是我请你守城，是我请你来见证——我楚人，守不守得住这最后一口气。”", Right);
            Page(p, "第一波，飞龙骑兵冲阵，霹雳堂火器轰城，唐门暗器压得城头抬不起头。子反、子重、屈荡、潘尪分头守城；熊雏守粮台，孙叔敖亲自点粮。", Narr);
            Page(p, "第二波，少林中军压上，武当阵法、丐帮巷战、铸剑器械、阎罗殿死士、唐门毒一同压来。大隐阁的谋士看出联军“各怀鬼胎”，却已无法统合；药王谷的医者在阵后救伤。", Narr);
            Page(p, "第三波，养由基一箭射落联军帅旗。子反决水，天降大雨；霹雳堂火药受潮，飞龙骑兵陷在泥里。血影楼夜袭联军粮草，火光烧红了半边天。空闻见大势已去，收拢少林弟子退走；逍遥生早已“护送典籍”离开；蓬莱没有追。", Narr);
            Page(p, "南楚惨胜。城下尸横遍野，贺州城头没有欢呼。熊侣站在城楼上，望着北边：“我赢了。可我也追不动了。”", Narr);
            Page(p, "屈原：“赢了这一阵，明年呢？”孙叔敖：“粮台还能撑三个月。”熊雏：“王兄，回去歇一歇吧。”", Left);
            Page(p, "潘尪上前：“大王，城下尸骨如山，是否筑京观以震北境？”", Left);
            Page(p, "熊侣没有立刻回答。他扶着城垛，望着城下那片血泥，声音很轻：“潘尪，当年邲之战后，潘党也这样问过寡人。寡人说：夫文，止戈为武。”", Right);
            Page(p, "“武有七德：禁暴、戢兵、保大、定功、安民、和众、丰财。今我楚师，禁暴而未能戢兵，定功而未能安民，和众而未能丰财——若再筑京观，是以武为杀，非以武为止杀。”熊侣直起身，“传令：收拢两军尸骨，筑义冢；不许辱俘，不许焚村，不许再追。”", Right);
            Page(p, "你站在他身侧：“止戈为武，不是不战，是知道为何而战、何时而止。”", Left);
            Page(p, "熊侣看了你一眼，那目光比在京城问鼎时更沉：“贺州这一战，我赢了。可我不想再赢了。我求了一辈子南北归一，今日才知，归一不是把北境踩在脚下，是把刀收进鞘里。”", Right);
            Page(p, "屈原低声：“大王，这话若早十年说，贺州城下或许不用死这么多人。”", Left);
            Page(p, "熊侣：“所以我要天下人记住：止戈为武，不是弱者的借口，是胜者的克制。我南楚今日能止，才有资格谈归一。”", Right);
            Page(p, "他最后看向你，声音低得只有两人能听见：“若有一天，你带兵来取郢都，记得今日这句话。”", Right);
            End(p, "贺州城头，义冢前的香火被雨打湿，却还是点着了。南楚无力反攻，北境元气大伤——南北，继续对峙。", Narr, "以止戈为武，收兵安民");
            return p;
        }

        // ── 隐藏任务 · 南北归一 ──────────────────────────────────────────

        private static PlotData NanbeiIntro(int id, int targetHeroId)
        {
            PlotData p = NewPlot(id, "隐藏·南北归一·国书", targetHeroId);
            Page(p, "北方一统的捷报传遍天下。就在你准备南望时，郢都的国书与血影楼的刀，几乎同时到了。", Narr);
            Page(p, "优孟扮作熊定的模样，把国书递上，声音却不像在说笑话：“大王说，他当年在安南欠你一坛酒，在幽州欠你一句实话，在贺州欠你一条命——今日一起还。”", Left);
            Page(p, "国书：“当年你问我，为什么帮蓬莱。今日我问你：你为什么要统一北方？若你的答案是百姓，就来郢都，让我看看。若你的答案是天下，也来——我在郢都等你问鼎。”", Narr);
            Page(p, "随行的十三行使节在驿馆遇刺，血影楼留下半枚滴血匕首。施常广的船队同时封了南下的粮道：“北方的市面，我们做不了主；南方的市面，我们说了算。你要南下，先问过十三行的船。”", Narr);
            Page(p, "影的传话只有一句：“你统一了北方，很好。现在轮到南方了——我的楼，还想再做几年生意。”", Narr);
            Page(p, "你把国书合上，想起那年在安南的铜柱、幽州的酒、贺州城头的血。你对身边的人说：“既然他们都把话说到这份上，那就南下。”", Left);
            End(p, "你誓师南征。郢都城坚，十三行输血，血影楼暗网未清——你决定先围郢都而不攻，分兵扫清南境九城，断其粮道，清其暗网，最后合围。", Narr, "誓师南征");
            return p;
        }

        private static PlotData ThirteenMain(int id, int targetHeroId, int plotBase)
        {
            PlotData p = NewPlot(id, "隐藏·南北归一·十三行议事", targetHeroId);
            Page(p, "南海之滨，十三行总号。施常广与四大行副掌门列坐：潘振承主战，伍秉鉴主和，卢观恒骑墙，叶上林重商路。账册摊开，南楚的军粮、郢都的水门、沿海的船队，都在这张桌上。", Narr);
            Page(p, "施常广：“我们不做忠臣，也不做叛臣；我们做的是生意。谁的市面能开得久，我们跟谁。北王，你给个价。”", Right);
            Page(p, "潘振承：“家族基业在南楚，北人南下，谁保我们的船？”伍秉鉴：“南北打得越久，我们的船就越值钱；可船终究是要靠岸的。北王若开海、保商路，怡和行愿谈。”", Left);
            Page(p, "叶上林：“我们重的是不战而市。市舶一开，十三行的船不入战场，只入港口。”卢观恒看着两边，没有先开口。", Left);
            List<SinglePlotChoiceData> ch = Choices();
            JumpChoice(ch, "保留商权：开海、保商路，十三行开城纳降", plotBase + MainStoryIds.NanbeiThirteenKeep);
            JumpChoice(ch, "清算旧账：抄没十三行，充作南征军资", plotBase + MainStoryIds.NanbeiThirteenClear);
            JumpChoice(ch, "设市舶司：官督商办，十三行改组受节制", plotBase + MainStoryIds.NanbeiThirteenBoard);
            Page(p, "四票未决。施常广把茶盏推到你面前：“北王，这一盏茶，你打算怎么喝？”", Right, ch);
            return p;
        }

        private static PlotData ThirteenTail(int id, int targetHeroId, string disposal)
        {
            PlotData p = NewPlot(id, "隐藏·南北归一·十三行", targetHeroId);
            if (disposal == "keep")
            {
                Page(p, "你允诺开海、保商路、不夺其船。伍秉鉴与叶上林率先起身，卢观恒随势点头。施常广亲自打开水门：“十三行，愿奉新朝正朔。”", Narr);
                Page(p, "沿海市面未乱，南征的粮船反而多了一成。伍秉鉴低声道：“船终究是要靠岸的。今日，靠对了岸。”", Left);
            }
            else if (disposal == "clear")
            {
                Page(p, "你下令清算。府库被抄，账册封存，潘振承拒不开门；施常广在总号里坐了一夜，最后把掌门印放在桌上：“生意做到头，不过一场空。”", Narr);
                Page(p, "十三行的私兵被缴械，水门洞开。伍秉鉴、叶上林趁乱登船出海；潘振承被押入大牢。南征军资多了一笔巨款，南海的市面却冷了下去。", Narr);
            }
            else
            {
                Page(p, "你设市舶司，官督商办：十三行仍做买卖，船队、账册、水门却都要受新朝节制。施常广退居顾问，四行各自领了新的牌票。", Narr);
                Page(p, "施常广：“旧瓶新酒。也罢，只要船还能靠岸，酒就还能卖。”", Left);
            }
            End(p, "十三行的水门缓缓打开。郢都的第一道屏障，已经松动。", Narr, "离开");
            return p;
        }

        private static PlotData BloodMain(int id, int targetHeroId, int plotBase)
        {
            PlotData p = NewPlot(id, "隐藏·南北归一·血影楼", targetHeroId);
            Page(p, "郢都的雨夜，血影楼总坛灯火不灭。冯群叔早在巷口等你，递来一张密道图：“影换了我的位子，可楼里还有老人认我。今夜，要么收楼，要么烧楼。”", Left);
            Page(p, "你踏入总坛时，影正坐在灯下，面前摆着一卷厚厚的悬赏册。夺命立在暗处，追魂抱刀守在窗边。", Narr);
            Page(p, "影：“你统一了天下，然后呢？没有仇家，没有悬赏，没有害怕，我的楼喝西北风？”", Right);
            Page(p, "影：“南北归一，天下再没有悬赏，再没有暗网。你要砸的，是我半辈子的饭碗。”", Right);
            List<SinglePlotChoiceData> ch = Choices();
            JumpChoice(ch, "收编：改血影楼为新朝暗卫，给影新的招牌", plotBase + MainStoryIds.NanbeiBloodAbsorb);
            JumpChoice(ch, "剿灭：趁夜攻破总坛，拔掉暗网", plotBase + MainStoryIds.NanbeiBloodDestroy);
            JumpChoice(ch, "交易：放血影楼一条生路，换它从此收手", plotBase + MainStoryIds.NanbeiBloodDeal);
            Page(p, "雨打在窗纸上。影把悬赏册合上：“你选。今夜之后，郢都再无暗网，或者再无你我的太平。”", Right, ch);
            return p;
        }

        private static PlotData BloodTail(int id, int targetHeroId, string disposal)
        {
            PlotData p = NewPlot(id, "隐藏·南北归一·血影楼·终", targetHeroId);
            if (disposal == "absorb")
            {
                Page(p, "你留下悬赏册，却把“血影楼”的匾摘了下来。“从今日起，没有悬赏，只有暗察司。替新朝看着那些还没死心的人。”", Left);
                Page(p, "影沉默很久，把匕首收入鞘中：“我的刀，换了个鞘。可你记住——刀在鞘里，才最危险。”", Right);
                Page(p, "追魂、夺命收刀。冯群叔接管旧部名册。暗网没有消失，只是换了主人。", Narr);
            }
            else if (disposal == "destroy")
            {
                Page(p, "楼中火起。夺命带着死士断后，追魂被冯群叔的旧部围在窗边。影没有逃，他站在悬赏册堆成的山前，笑着把最后一页撕下：“好，干净。”", Narr);
                Page(p, "天亮时，血影楼只剩焦土。冯群叔从灰里捡出半块令牌，低声道：“暗桩散进江湖，新的悬赏榜，迟早还会在地下重开。”", Left);
            }
            else
            {
                Page(p, "你与影各退一步：血影楼从此不再接南北两边的单，楼众散去，远走海外。影带走那本悬赏册，什么也没留下。", Narr);
                Page(p, "“海上多一楼船，总比郢都多一座坟好。”影站在船头，“北王，愿你的太平，比我卖的梦长一点。”", Right);
            }
            End(p, "雨停了。郢都的第二道屏障，已经不再从背后出刀。", Narr, "离开");
            return p;
        }

        private static PlotData FinalMain(int id, int targetHeroId, int plotBase)
        {
            PlotData p = NewPlot(id, "隐藏·南北归一·郢都决战", targetHeroId);
            Page(p, "郢都。外城、宫门、王台。十三行的水门已定，血影楼的暗网已清；石防夏、子反、子重、屈荡、潘尪、伍参、鬻拳各守一段城墙。楚人退无可退，却也没有人退。", Narr);
            Page(p, "石防夏：“北王，老夫见过楚王夺位那日，也见过南楚最盛那日。今日城破，不是楚人不能战，是天下该换口气了。”", Left);
            Page(p, "养由基立于宫门旧址，弓弦拉满。他没有射你，只一箭射向宫墙上的旧鼎，箭尾嗡嗡作响：“这一箭，我射的是天命，不是人。剩下的，你们自己谈。”", Right);
            Page(p, "王台前，熊侣着玄黑朱红王服，身边站着熊雏、屈原、孙叔敖。熊雏的手按在剑上，屈原的袖中还藏着半卷竹简。", Narr);
            Page(p, "熊侣：“你早就知道我是谁，还陪我演到今天。”主角：“我不是陪你演，我是在学你。学你怎么把天下装进一盘棋——然后学会怎么把棋盘掀了。”", Left);
            Page(p, "熊侣：“学我什么？”主角：“学你的克制，也学你的狠心。可我不打算学你把太多事藏在酒里。”", Left);
            Page(p, "熊侣看了看城下的火光，又看向你：“贺州城下，你替我挡过一刀；今日你要来取我的鼎。这世道，真是公平。你教我的，我学会了——这句话，该我还你。”", Right);
            Page(p, "熊雏上前一步：“王兄，还有人在等你回家。”屈原没有说话，只把那卷竹简握紧了一点。", Narr);
            List<SinglePlotChoiceData> ch = Choices();
            JumpChoice(ch, "让鼎：留他一条活路，楚祀不绝", plotBase + MainStoryIds.BearLet);
            JumpChoice(ch, "共治：保留楚号，郢都设行台", plotBase + MainStoryIds.BearCo);
            JumpChoice(ch, "殉国：楚可以亡，楚王不可以降", plotBase + MainStoryIds.BearDie);
            Page(p, "鼎就在王台前。你走上最后一级台阶——", Narr, ch);
            return p;
        }

        private static PlotData BearTail(int id, int targetHeroId, string ending)
        {
            PlotData p = NewPlot(id, "隐藏·南北归一·终", targetHeroId);
            if (ending == "let")
            {
                Page(p, "你伸出手：“鼎我取，人我不取。楚祀可以留，你若不放心，就留在郢都，看着我怎么把这天下治下去。”", Left);
                Page(p, "熊侣怔了很久，终于把头上的王冠摘下，双手捧到你面前：“我问了一辈子鼎，最后是你来取。你说得对——鼎不是用来压人的。”", Right);
                Page(p, "熊侣退位。樊姬扶着他走下王台，熊雏跟在后面，回头看了你一眼，低声道：“多谢。”屈原把竹简展开，上面是未写完的《离骚》。", Narr);
                Page(p, "新朝仍留楚祀，屈原留任，孙叔敖致仕前上了最后一道治水策。伍举、苏从一留一隐；优孟留在宫中，只是再也不说笑话了。", Narr);
            }
            else if (ending == "co")
            {
                Page(p, "“鼎我取，楚号我留。你仍为南楚侯，郢都设行台，受新朝节制。”你说。", Left);
                Page(p, "熊侣笑了一下，那笑里有不甘：“我不服。可我认。你让我看着，看你怎么比我看得远。”", Right);
                Page(p, "熊侣保留王服，却不再临朝。每年问鼎之日，他仍会在宫台上摆一尊小鼎，问一句“今年天下如何”。", Narr);
                Page(p, "熊雏继领南楚旧部，屈原留任行台，孙叔敖在郢都养老。伍举、苏从容身而退；优孟仍说他的笑话，只是没人再敢笑。", Narr);
            }
            else
            {
                Page(p, "你没有伸手。熊侣自己退了一步，整了整王服：“楚可以亡，楚王不可以降。”", Left);
                Page(p, "他端起案上的酒，一饮而尽，把空杯轻轻放在鼎前：“我问了一辈子鼎，最后发现，鼎是烫手的。你拿稳了。”", Right);
                Page(p, "熊雏扑上去，被樊姬拦住。屈原立在宫门前，以身体挡住楚兵，问你：“你统一了天下，然后呢？你的统一，容不容得下楚的离骚？”", Narr);
                Page(p, "你走上前，没有让兵刃落下：“楚祀不灭，楚声不绝。你可以不仕，但《离骚》要留下来。”屈原沉默很久，把竹简递给了你。", Left);
                Page(p, "石防夏殉于宫门，子反、子重解甲，鬻拳自请死谏，屈荡、潘尪、伍参各归旧部。申公巫臣不知何时已逃出郢都；优孟在灵前说了一段笑话，自己却先哭了。", Narr);
            }
            End(p, "郢都城头，换了旗号。天下再无南北。而郢都的鼎，还在等一个愿意把它放回原处的人。", Narr, "离开");
            return p;
        }

        private static PlotData CityMain(int id, int targetHeroId, int areaId)
        {
            int index = MainStoryIds.CityIndexByArea(areaId);
            string name = index >= 0 ? MainStoryIds.CityNames[index] : "南境";
            PlotData p = NewPlot(id, "隐藏·南北归一·" + name, targetHeroId);
            Page(p, "你的大军兵临" + name + "。南楚的旗还插在城头，城里的百姓却已悄悄把门开了一条缝。", Narr);
            switch (areaId)
            {
                case 79:
                    Page(p, "灵渠的水不认南北，只认船。十三行的粮道被断，静江守将把印绶放在案上，推开了城门：“船工要吃饭，我们降。”", Narr);
                    Page(p, "船工们没有跪，只把纤绳收好。有人低声说：“灵渠的水，往后还是灵渠的水。”", Left);
                    break;
                case 80:
                    Page(p, "贺州城下，旧战场上的义冢还在。守城的老兵看见你的旗，沉默很久，问：“新朝会记得这城下埋的是谁吗？”", Narr);
                    Page(p, "你答：“会。我替你们把名字刻在碑上。”老兵让开了城门。", Left);
                    break;
                case 81:
                    Page(p, "苍梧渡口，丐帮旧部聚在码头。你当年在应天没有杀他们的人，今日他们把渡船并成一排，让开一条水路。", Narr);
                    Page(p, "“你当年在应天没杀我们的人，今天我们还你一条路。”", Left);
                    break;
                case 82:
                    Page(p, "端溪的砚工仍在磨石。守军已撤，城门半开。老砚工把一方未磨的砚石递到你面前：“石有魂，磨坏了回不来；城也是。你若要，就好好待它。”", Narr);
                    break;
                case 83:
                    Page(p, "南海商港，番舶连樯。十三行的船已按约让开水门，番商们站在码头看你的旗：“南海的潮水不认人，只认货。谁把船停得稳，谁就是主人。”", Narr);
                    Page(p, "你下令不得扰商。市舶司的牌票，当夜就送到了各船。", Narr);
                    break;
                case 84:
                    Page(p, "夷洲渡口入夜后，海面上升起一点孤灯。渔娘说：“灯没灭，船就回得来。你们打完了，记得把灯点上。”", Narr);
                    Page(p, "水师未战而降。你把灯重新点上，海路的号子响了一夜。", Narr);
                    break;
                case 85:
                    Page(p, "珠崖的采珠人把刚出水的珠子放在你掌心：“它亮，是借了天光。你们坐天下，也借一借百姓的光。”", Narr);
                    Page(p, "守军开城。珠崖的潮声，比战鼓更远。", Narr);
                    break;
                case 86:
                    Page(p, "安南。龙编渡口的铜柱还在，藤蔓又厚了一层。越人头人站在柱下：“楚人的官走了，北方的官来了。铜柱又换了一回主人。”", Narr);
                    Page(p, "你答：“这回不换主人，只换规矩：你们自己立。”", Left);
                    Page(p, "越人头人看了你很久，终于让人把城门打开。你想起那年在这里喝过的酒，没有多说什么。", Narr);
                    break;
                case 118:
                    Page(p, "雷州的雨来得急。守军已无战心，店家把一壶热酒放在桌上：“雷州的雨，能把心上的尘都洗干净。你们打完了，来听雨。”", Narr);
                    Page(p, "你收兵入城，没有纵火。雷州的雨下了一夜。", Narr);
                    break;
                default:
                    Page(p, "守军见大势已去，让开城门。", Narr);
                    break;
            }
            End(p, "南境九城，又下一城。", Narr, "入城安民");
            return p;
        }
    }
}
