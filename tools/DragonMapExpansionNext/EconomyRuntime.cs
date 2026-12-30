using System;
using System.IO;
using System.Reflection;
using System.Text;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

using Object = UnityEngine.Object;
using Random = System.Random;
using Type = System.Type;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
namespace DragonMapExpansion;

internal static class EconomyRuntime
{
	private sealed class Wallet
	{
		public int Amount;

		public System.Collections.Generic.HashSet<int> Rewarded = new System.Collections.Generic.HashSet<int>();
	}

	public sealed class BountyRow
	{
		public int Rank;

		public HeroData Hero;

		public int HeroID;

		public string Name;

		public string ForceName;

		public string Title;

		public float BadFame;

		public int NativePrice;

		public int DarkSourceReward;

		public bool Rewarded;
	}

	public const int Force13Id = 31289;

	public const int ForceBloodId = 31290;

	private const string WalletAmountKey = "dragonmap_dark_wallet_amount";

	private const string WalletRewardedKey = "dragonmap_dark_wallet_rewarded";

	public static bool FeaturesEnabled = true;

	public static float TraitPercent = 0.3f;

	public static float PortPercentPerLevel = 0.03f;

	public static float ExtraSilverMultiplier = 2f;

	private static System.Collections.Generic.Dictionary<string, Wallet> _wallets = new System.Collections.Generic.Dictionary<string, Wallet>();

	private static Wallet _wallet = new Wallet();

	private static string _saveKey = "";

	private static string _statePath;

	private static bool _inited;

	private static bool _inReward;

	private static float _lastBoostCheck;

	private static int _lastWorldId;

	private static int _lastSaveSlotKey = int.MinValue;

	private static bool _boostLogged;

	private static int _errors;

	private static readonly System.Collections.Generic.List<BountyRow> _boardCache = new System.Collections.Generic.List<BountyRow>();

	private static float _boardCacheAt = -99f;

	private static int _boardCacheWorld;

	private static int _capturedHeroId = -1;

	private static int _capturedRank = -1;

	private static int _capturedPrice;

	public static int DarkSource => _wallet.Amount;

	public static System.Collections.Generic.IReadOnlyCollection<int> RewardedIds => _wallet.Rewarded;

	public static void Init()
	{
		try
		{
			_statePath = Path.Combine(Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "..")), "UserData", "DragonMapExpansion_state.txt");
			LoadWallets();
			_inited = true;
		}
		catch (Exception ex)
		{
			Err("Init state EX: " + ex.Message);
		}
	}

	private static void Err(string s)
	{
		if (_errors++ < 8)
		{
			MelonLogger.Error("[DragonMapExpansion] " + s);
		}
	}

	private static void LoadWallets()
	{
		_wallets = new System.Collections.Generic.Dictionary<string, Wallet>();
		if (!File.Exists(_statePath))
		{
			return;
		}
		string[] array = File.ReadAllLines(_statePath, Encoding.UTF8);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length == 0 || text.StartsWith("#"))
			{
				continue;
			}
			string[] array2 = text.Split('\t');
			if (array2.Length < 2 || !int.TryParse(array2[1], out var result))
			{
				continue;
			}
			Wallet wallet = new Wallet
			{
				Amount = Math.Max(0, result)
			};
			if (array2.Length >= 3 && array2[2].Length > 0)
			{
				string[] array3 = array2[2].Split(',');
				for (int j = 0; j < array3.Length; j++)
				{
					if (int.TryParse(array3[j], out var result2))
					{
						wallet.Rewarded.Add(result2);
					}
				}
			}
			_wallets[array2[0]] = wallet;
		}
	}

	private static PlotEventLogData CurrentLog()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		try
		{
			WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			if (val == null)
			{
				return null;
			}
			if (val.PlotEventLog == null)
			{
				val.PlotEventLog = new PlotEventLogData();
			}
			PlotEventLogData plotEventLog = val.PlotEventLog;
			if (plotEventLog.plotEventLogData == null)
			{
				plotEventLog.plotEventLogData = new Dictionary<string, string>();
			}
			return plotEventLog;
		}
		catch
		{
			return null;
		}
	}

	private static void WriteWalletToLog(PlotEventLogData log, Wallet w, WorldData wd)
	{
		if (log == null || w == null)
		{
			return;
		}
		try
		{
			log.Set("dragonmap_dark_wallet_amount", w.Amount.ToString());
			StringBuilder stringBuilder = new StringBuilder();
			foreach (int item in w.Rewarded)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append(item);
			}
			log.Set("dragonmap_dark_wallet_rewarded", stringBuilder.ToString());
			if (wd != null)
			{
				wd.PlotEventLog = log;
			}
		}
		catch (Exception ex)
		{
			Err("WriteWalletToLog EX: " + ex.Message);
		}
	}

	private static void SaveWallets()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("# DragonMapExpansion v2 dark-source wallets. One line per save key:");
			stringBuilder.AppendLine("# savekey<TAB>darkSource<TAB>rewardedHeroIDs(comma)");
			foreach (System.Collections.Generic.KeyValuePair<string, Wallet> wallet in _wallets)
			{
				stringBuilder.Append(wallet.Key).Append('\t').Append(wallet.Value.Amount)
					.Append('\t');
				bool flag = true;
				foreach (int item in wallet.Value.Rewarded)
				{
					if (!flag)
					{
						stringBuilder.Append(',');
					}
					stringBuilder.Append(item);
					flag = false;
				}
				stringBuilder.AppendLine();
			}
			File.WriteAllText(_statePath, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch (Exception ex)
		{
			Err("SaveWallet EX: " + ex.Message);
		}
		try
		{
			WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			PlotEventLogData val2 = CurrentLog();
			if (val2 != null && val != null)
			{
				WriteWalletToLog(val2, _wallet, val);
			}
		}
		catch (Exception ex2)
		{
			Err("SaveWalletToLog EX: " + ex2.Message);
		}
	}

	private static string CurrentSaveKey(GameDataController gc)
	{
		try
		{
			GameSaveData val = (((Object)(object)gc == (Object)null) ? null : gc.gameSaveData);
			if (val != null && !string.IsNullOrEmpty(val.key))
			{
				return val.key.Replace('\t', '_').Replace('\r', '_').Replace('\n', '_');
			}
		}
		catch
		{
		}
		try
		{
			WorldData val2 = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			HeroData val3 = ((val2 == null) ? null : val2.Player());
			string text = ((val3 == null) ? "unknown" : (val3.heroName ?? "player"));
			return "fallback_" + text + "_" + ((val2 != null) ? val2.GetHashCode() : 0);
		}
		catch
		{
			return "fallback_unknown";
		}
	}

	private static void EnsureWallet(GameDataController gc)
	{
		string text = CurrentSaveKey(gc);
		if (text == _saveKey)
		{
			return;
		}
		_saveKey = text;
		WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
		PlotEventLogData val2 = CurrentLog();
		bool flag = false;
		Wallet value = null;
		try
		{
			if (val2 != null && val2.HaveKey("dragonmap_dark_wallet_amount"))
			{
				flag = true;
				value = new Wallet();
				if (int.TryParse(val2.Get("dragonmap_dark_wallet_amount"), out var result))
				{
					value.Amount = Math.Max(0, result);
				}
				if (val2.HaveKey("dragonmap_dark_wallet_rewarded"))
				{
					string text2 = val2.Get("dragonmap_dark_wallet_rewarded");
					if (!string.IsNullOrEmpty(text2))
					{
						string[] array = text2.Split(',');
						for (int i = 0; i < array.Length; i++)
						{
							if (int.TryParse(array[i], out var result2))
							{
								value.Rewarded.Add(result2);
							}
						}
					}
				}
				_wallets[text] = value;
			}
		}
		catch (Exception ex)
		{
			Err("read wallet from PlotEventLog EX: " + ex.Message);
		}
		if (!flag && !_wallets.TryGetValue(text, out value))
		{
			value = new Wallet();
			_wallets[text] = value;
		}
		_wallet = value;
		if (val2 != null && val != null)
		{
			WriteWalletToLog(val2, _wallet, val);
		}
		if (flag)
		{
			try
			{
				SaveWallets();
			}
			catch
			{
			}
		}
		_boardCacheAt = -99f;
		if (_boostLogged)
		{
			_boostLogged = false;
		}
		MelonLogger.Msg("[DragonMapExpansion] dark-source wallet key=" + text + " amount=" + value.Amount + " rewarded=" + value.Rewarded.Count + " source=" + (flag ? "PlotEventLog" : "legacyFile/migrated"));
	}

	public static void Tick()
	{
		if (!_inited || !FeaturesEnabled)
		{
			return;
		}
		try
		{
			GameDataController instance = GameDataController.Instance;
			if ((Object)(object)instance == (Object)null)
			{
				return;
			}
			WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			if (val != null)
			{
				EnsureWallet(instance);
				int hashCode = val.GetHashCode();
				if (hashCode != _lastWorldId)
				{
					_lastWorldId = hashCode;
					_boardCacheAt = -99f;
					_boostLogged = false;
				}
				if (Time.unscaledTime - _lastBoostCheck > 1f)
				{
					_lastBoostCheck = Time.unscaledTime;
					TryBoostForces(val);
				}
				if (Input.GetKeyDown((KeyCode)289))
				{
					MapOverlayUI.ToggleBounty();
				}
				if (Input.GetKeyDown((KeyCode)290))
				{
					MapOverlayUI.ToggleDarknet();
				}
				if (Input.GetKeyDown((KeyCode)27) && MapOverlayUI.AnyOpen)
				{
					MapOverlayUI.Close();
				}
			}
		}
		catch (Exception ex)
		{
			Err("Tick EX: " + ex.Message);
		}
	}

	private static void TryBoostForces(WorldData wd)
	{
		try
		{
			List<ForceData> forces = wd.Forces;
			if (forces == null)
			{
				return;
			}
			ForceData val = null;
			ForceData val2 = null;
			int num = 0;
			double[] array = new double[6];
			double[] array2 = new double[6];
			int[] array3 = new int[6];
			double[] array4 = new double[6];
			double[] array5 = new double[6];
			int[] array6 = new int[6];
			for (int i = 0; i < forces.Count; i++)
			{
				ForceData val3 = forces[i];
				if (val3 == null)
				{
					continue;
				}
				if (val3.forceID == 31289)
				{
					val = val3;
				}
				else if (val3.forceID == 31290)
				{
					val2 = val3;
				}
				else
				{
					if (val3.resourceStore == null || val3.resourceStoreMax == null)
					{
						continue;
					}
					num++;
					for (int j = 0; j < 6 && j < val3.resourceStore.Count && j < val3.resourceStoreMax.Count; j++)
					{
						array[j] += val3.resourceStore[j];
						array2[j] += val3.resourceStoreMax[j];
						array3[j]++;
						if (val3.bigForce)
						{
							array4[j] += val3.resourceStore[j];
							array5[j] += val3.resourceStoreMax[j];
							array6[j]++;
						}
					}
				}
			}
			if (val == null && val2 == null)
			{
				return;
			}
			bool flag = false;
			if (val != null && val.resourceStore != null && val.resourceStoreMax != null && num >= 10)
			{
				bool flag2 = false;
				for (int k = 0; k < 6 && k < val.resourceStore.Count; k++)
				{
					if ((double)val.resourceStore[k] < avg(array, array3, k) * 1.8)
					{
						flag2 = true;
					}
				}
				if (flag2)
				{
					StringBuilder stringBuilder = new StringBuilder();
					for (int l = 0; l < 6 && l < val.resourceStore.Count && l < val.resourceStoreMax.Count; l++)
					{
						float num2 = (float)(avg(array, array3, l) * 4.0);
						float num3 = (float)(avg(array2, array3, l) * 4.0);
						if (!(num2 <= 0f))
						{
							if (val.resourceStore[l] < num2)
							{
								val.resourceStore[l] = num2;
							}
							if (val.resourceStoreMax[l] < num3)
							{
								val.resourceStoreMax[l] = num3;
							}
							stringBuilder.Append((l == 0) ? "" : ",").Append(Math.Round(num2));
						}
					}
					flag = true;
					if (!_boostLogged)
					{
						MelonLogger.Msg("[DragonMapExpansion] 十三行 resource boost ×4 others avg -> [" + stringBuilder?.ToString() + "]");
					}
				}
			}
			if (val2 != null && val2.resourceStore != null && val2.resourceStoreMax != null && array6[0] >= 5)
			{
				bool flag3 = false;
				for (int m = 0; m < 6 && m < val2.resourceStore.Count; m++)
				{
					if ((double)val2.resourceStore[m] < avg(array4, array6, m) * 0.55)
					{
						flag3 = true;
					}
				}
				if (flag3)
				{
					for (int n = 0; n < 6 && n < val2.resourceStore.Count && n < val2.resourceStoreMax.Count; n++)
					{
						float num4 = (float)avg(array4, array6, n);
						float num5 = (float)avg(array5, array6, n);
						if (!(num4 <= 0f))
						{
							if (val2.resourceStore[n] < num4)
							{
								val2.resourceStore[n] = num4;
							}
							if (val2.resourceStoreMax[n] < num5)
							{
								val2.resourceStoreMax[n] = num5;
							}
						}
					}
					flag = true;
					if (!_boostLogged)
					{
						MelonLogger.Msg("[DragonMapExpansion] 血影楼 resource aligned to big-force average");
					}
				}
			}
			if (flag || !_boostLogged)
			{
				_boostLogged = true;
			}
		}
		catch (Exception ex)
		{
			Err("Boost EX: " + ex.Message);
		}
	}

	private static double avg(double[] a, int[] c, int k)
	{
		if (c[k] != 0)
		{
			return a[k] / (double)c[k];
		}
		return 0.0;
	}

	public static void PostTradeValueRate(HeroData hero, bool buy, ref float result)
	{
		try
		{
			if (FeaturesEnabled && hero != null && !(result <= 0f) && hero.belongForceID == 31289)
			{
				float num = TraitPercent + GetAogangBonus(hero.belongForceID);
				if (buy)
				{
					result *= Mathf.Max(0.05f, 1f - num);
				}
				else
				{
					result *= 1f + num;
				}
			}
		}
		catch (Exception ex)
		{
			Err("PostTrade EX: " + ex.Message);
		}
	}

	public static float GetAogangBonus(int forceId)
	{
		if (forceId != 31289)
		{
			return 0f;
		}
		int aogangLevel = CustomBuildingRuntime.GetAogangLevel(31289);
		if (aogangLevel <= 0)
		{
			return 0f;
		}
		return (float)Mathf.Clamp(aogangLevel, 1, 10) * PortPercentPerLevel;
	}

	public static int RewardForRank(int rank)
	{
		if (rank == 1)
		{
			return 100;
		}
		if (rank == 2)
		{
			return 50;
		}
		if (rank == 3)
		{
			return 30;
		}
		if (rank <= 5)
		{
			return 20;
		}
		if (rank <= 10)
		{
			return 10;
		}
		if (rank <= 20)
		{
			return 5;
		}
		return 0;
	}

	public static System.Collections.Generic.List<BountyRow> GetBountyBoard(bool forceRefresh = false)
	{
		float unscaledTime = Time.unscaledTime;
		int lastWorldId = _lastWorldId;
		if (!forceRefresh && _boardCache.Count > 0 && _boardCacheAt > 0f && lastWorldId == _boardCacheWorld && unscaledTime - _boardCacheAt < 0.75f)
		{
			return _boardCache;
		}
		_boardCache.Clear();
		_boardCacheAt = unscaledTime;
		_boardCacheWorld = lastWorldId;
		try
		{
			WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			if (val == null)
			{
				return _boardCache;
			}
			System.Collections.Generic.List<HeroData> list = new System.Collections.Generic.List<HeroData>();
			System.Collections.Generic.HashSet<int> hashSet = new System.Collections.Generic.HashSet<int>();
			if (val.Heros != null)
			{
				for (int i = 0; i < val.Heros.Count; i++)
				{
					HeroData val2 = val.Heros[i];
					if (val2 != null && val2.heroID != 0 && !val2.hide && val2.badFame > 0f && hashSet.Add(val2.heroID))
					{
						list.Add(val2);
					}
				}
			}
			if (val.TempHeros != null)
			{
				for (int j = 0; j < val.TempHeros.Count; j++)
				{
					HeroData val3 = val.TempHeros[j];
					if (val3 != null && val3.heroID != 0 && !val3.hide && val3.badFame > 0f && hashSet.Add(val3.heroID))
					{
						list.Add(val3);
					}
				}
			}
			list.Sort(delegate(HeroData a, HeroData b)
			{
				int num2 = b.badFame.CompareTo(a.badFame);
				return (num2 != 0) ? num2 : a.heroID.CompareTo(b.heroID);
			});
			int num = Math.Min(20, list.Count);
			for (int k = 0; k < num; k++)
			{
				HeroData val4 = list[k];
				string forceName = "";
				try
				{
					ForceData force = val4.GetForce(false);
					if (force != null)
					{
						forceName = force.forceName;
					}
				}
				catch
				{
				}
				int nativePrice = 0;
				try
				{
					nativePrice = val4.GetBountyPirce();
				}
				catch
				{
				}
				_boardCache.Add(new BountyRow
				{
					Rank = k + 1,
					Hero = val4,
					HeroID = val4.heroID,
					Name = val4.heroName,
					ForceName = forceName,
					Title = val4.heroNickName,
					BadFame = val4.badFame,
					NativePrice = nativePrice,
					DarkSourceReward = RewardForRank(k + 1),
					Rewarded = _wallet.Rewarded.Contains(val4.heroID)
				});
			}
		}
		catch (Exception ex)
		{
			Err("BountyBoard EX: " + ex.Message);
		}
		return _boardCache;
	}

	public static void PostGetBounty(HeroData captor, int num, HeroData target, bool showInfo)
	{
		if (!FeaturesEnabled || _inReward || captor == null || target == null || num <= 0 || captor.heroID != 0)
		{
			return;
		}
		_inReward = true;
		int heroID = target.heroID;
		try
		{
			int num2 = -1;
			if (_capturedHeroId == heroID && _capturedPrice == num)
			{
				num2 = _capturedRank;
			}
			_capturedHeroId = -1;
			_capturedRank = -1;
			_capturedPrice = 0;
			if (num2 >= 0 && !_wallet.Rewarded.Contains(heroID))
			{
				int num3 = RewardForRank(num2);
				int num4 = (int)Math.Round((double)num * (double)ExtraSilverMultiplier);
				_wallet.Rewarded.Add(heroID);
				_wallet.Amount += num3;
				try
				{
					captor.ChangeMoney(num4, true);
				}
				catch (Exception ex)
				{
					Err("extra bounty money EX: " + ex.Message);
				}
				SaveWallets();
				_boardCacheAt = -99f;
				MelonLogger.Msg("[DragonMapExpansion] 悬赏榜第" + num2 + "名 " + target.heroName + " 捉拿归案：暗源+" + num3 + "，额外赏银+" + num4 + "，当前暗源=" + _wallet.Amount);
				MapOverlayUI.PushToast("捉拿归案 · 悬赏榜第" + num2 + "名 " + target.heroName + "：暗源 +" + num3 + "，额外赏银 +" + num4 + " 两");
			}
		}
		catch (Exception ex2)
		{
			Err("GetBounty reward EX: " + ex2.Message);
		}
		finally
		{
			_inReward = false;
		}
	}

	public static void PrefixGetBounty(HeroData captor, int num, HeroData target)
	{
		_capturedHeroId = -1;
		_capturedRank = -1;
		_capturedPrice = 0;
		if (!FeaturesEnabled || captor == null || target == null || captor.heroID != 0 || num <= 0)
		{
			return;
		}
		try
		{
			System.Collections.Generic.List<BountyRow> bountyBoard = GetBountyBoard(forceRefresh: true);
			int num2 = -1;
			for (int i = 0; i < bountyBoard.Count; i++)
			{
				if (bountyBoard[i].HeroID == target.heroID)
				{
					num2 = bountyBoard[i].Rank;
					break;
				}
			}
			if (num2 > 0)
			{
				_capturedHeroId = target.heroID;
				_capturedRank = num2;
				_capturedPrice = num;
			}
		}
		catch (Exception ex)
		{
			Err("PrefixGetBounty EX: " + ex.Message);
		}
	}

	public static void SpendDarkSource(int cost, out bool ok)
	{
		ok = false;
		if (cost > 0 && _wallet.Amount >= cost)
		{
			_wallet.Amount -= cost;
			ok = true;
			SaveWallets();
		}
	}

	public static void RefundDarkSource(int amount)
	{
		if (amount > 0)
		{
			_wallet.Amount += amount;
			SaveWallets();
		}
	}

	public static void Flush()
	{
		if (_inited)
		{
			SaveWallets();
		}
	}
}
