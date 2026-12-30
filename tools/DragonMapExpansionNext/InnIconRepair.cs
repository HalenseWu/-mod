using System;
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

internal static class InnIconRepair
{
	private const int FirstNewInnId = 31001;

	private const int LastNewInnId = 31011;

	private static int _lastId;

	private static int _lastReportMask;

	private static int _lastReportedBmc;

	private static readonly string[] VanillaNames = new string[8] { "有间客栈", "河洛客栈", "兴隆客栈", "悦来客栈", "龙门客栈", "高升客栈", "仙居客栈", "同福客栈" };

	public static void Ensure(BigMapController bmc)
	{
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		if (!ExpansionGate.Active || (Object)(object)bmc == (Object)null || bmc.innIcons == null)
		{
			return;
		}
		try
		{
			int instanceID = ((Object)bmc).GetInstanceID();
			if (instanceID != _lastId)
			{
				_lastId = instanceID;
				_lastReportMask = 0;
				_lastReportedBmc = 0;
			}
			WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			if (val == null || val.Inns == null)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			for (int i = 0; i < val.Inns.Count; i++)
			{
				InnData val2 = val.Inns[i];
				if (val2 == null || val2.id < 31001 || val2.id > 31011)
				{
					continue;
				}
				int num4 = val2.id - 31001;
				num2 |= 1 << (num4 & 0x1F);
				GameObject val3 = null;
				if (!bmc.innIcons.TryGetValue(val2.id, out val3) || (Object)(object)val3 == (Object)null)
				{
					try
					{
						Il2CppArrayBase<InnIconController> val4 = Object.FindObjectsOfType<InnIconController>();
						for (int j = 0; j < val4.Length; j++)
						{
							InnIconController val5 = val4[j];
							if ((Object)(object)val5 != (Object)null && val5.innData != null && val5.innData.id == val2.id)
							{
								val3 = ((Component)val5).gameObject;
								break;
							}
						}
					}
					catch
					{
					}
					if ((Object)(object)val3 != (Object)null)
					{
						bmc.innIcons[val2.id] = val3;
						num++;
					}
				}
				if ((Object)(object)val3 == (Object)null)
				{
					continue;
				}
				InnIconController val6 = val3.GetComponent<InnIconController>();
				bool flag = false;
				if ((Object)(object)val6 == (Object)null)
				{
					val6 = val3.AddComponent<InnIconController>();
					flag = true;
					num++;
				}
				if (val6.innData == null || val6.innData.id != val2.id)
				{
					val6.innData = val2;
					flag = true;
					num++;
				}
				if (!((Behaviour)val6).enabled)
				{
					((Behaviour)val6).enabled = true;
					num++;
				}
				if (!val3.activeSelf)
				{
					val3.SetActive(true);
					num++;
				}
				if (flag)
				{
					try
					{
						val6.Init();
					}
					catch (Exception ex)
					{
						MelonLogger.Warning("[DragonMapExpansion] InnIconController.Init " + val2.innName + ": " + ex.Message);
					}
				}
				Transform val7 = val3.transform.Find("Sprite");
				SpriteRenderer val8 = (((Object)(object)val7 == (Object)null) ? null : ((Component)val7).GetComponent<SpriteRenderer>());
				if ((Object)(object)val8 == (Object)null)
				{
					try
					{
						val8 = val3.GetComponentInChildren<SpriteRenderer>();
					}
					catch
					{
					}
				}
				if ((Object)(object)val8 != (Object)null && (Object)(object)val8.sprite == (Object)null)
				{
					Sprite val9 = VanillaInnSprite(bmc, num3);
					if ((Object)(object)val9 != (Object)null)
					{
						val8.sprite = val9;
						((Renderer)val8).enabled = true;
						num++;
					}
				}
				num3++;
			}
			if (num <= 0 && (num2 == 0 || _lastReportedBmc == instanceID))
			{
				return;
			}
			_lastReportedBmc = instanceID;
			_lastReportMask = num2;
			MelonLogger.Msg("[DragonMapExpansion] v27 new-inn InnIconController repair: changed=" + num + " slots=0x" + num2.ToString("X") + " (native OnClick kept)");
			for (int k = 0; k < val.Inns.Count; k++)
			{
				InnData val10 = val.Inns[k];
				if (val10 != null && val10.id >= 31001 && val10.id <= 31011)
				{
					GameObject val11 = null;
					bmc.innIcons.TryGetValue(val10.id, out val11);
					InnIconController val12 = (((Object)(object)val11 == (Object)null) ? null : val11.GetComponent<InnIconController>());
					SpriteRenderer val13 = (((Object)(object)val11 == (Object)null || (Object)(object)val11.transform.Find("Sprite") == (Object)null) ? null : ((Component)val11.transform.Find("Sprite")).GetComponent<SpriteRenderer>());
					string[] obj3 = new string[14]
					{
						"[DragonMapExpansion] v27 innIcon id=",
						val10.id.ToString(),
						" name=",
						val10.innName,
						" go=",
						((Object)(object)val11 == (Object)null) ? "MISSING" : "ok",
						" ctl=",
						((Object)(object)val12 == (Object)null) ? "MISSING" : "ok",
						" ctl.innData=",
						((Object)(object)val12 == (Object)null || val12.innData == null) ? "NULL" : val12.innData.id.ToString(),
						" sprite=",
						((Object)(object)val13 == (Object)null || (Object)(object)val13.sprite == (Object)null) ? "NULL" : ((Object)val13.sprite).name,
						" spriteRect=",
						null
					};
					object obj4;
					if (!((Object)(object)val13 == (Object)null) && !((Object)(object)val13.sprite == (Object)null))
					{
						Rect rect = val13.sprite.rect;
						string text = rect.width.ToString();
						rect = val13.sprite.rect;
						obj4 = text + "x" + rect.height;
					}
					else
					{
						obj4 = "-";
					}
					obj3[13] = (string)obj4;
					MelonLogger.Msg(string.Concat(obj3));
				}
			}
		}
		catch (Exception ex2)
		{
			if (_lastReportedBmc != -1)
			{
				_lastReportedBmc = -1;
				MelonLogger.Warning("[DragonMapExpansion] InnIconRepair EX: " + ex2);
			}
		}
	}

	private static Sprite VanillaInnSprite(BigMapController bmc, int idx)
	{
		try
		{
			int num = idx % 8;
			GameObject val = null;
			if (bmc.innIcons.TryGetValue(num, out val) && (Object)(object)val != (Object)null)
			{
				Transform val2 = val.transform.Find("Sprite");
				SpriteRenderer val3 = (((Object)(object)val2 == (Object)null) ? null : ((Component)val2).GetComponent<SpriteRenderer>());
				if ((Object)(object)val3 != (Object)null && (Object)(object)val3.sprite != (Object)null)
				{
					return val3.sprite;
				}
			}
		}
		catch
		{
		}
		try
		{
			TextureController instance = TextureController.Instance;
			if ((Object)(object)instance != (Object)null)
			{
				return instance.LoadAtlasSprite("AreaIconAtlas", VanillaNames[idx % VanillaNames.Length]);
			}
		}
		catch
		{
		}
		return null;
	}

	public static void Reset()
	{
		_lastId = 0;
		_lastReportMask = 0;
		_lastReportedBmc = 0;
	}
}
