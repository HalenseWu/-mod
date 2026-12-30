using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using MelonLoader.Preferences;
using UnityEngine;
using UnityEngine.SceneManagement;

using Object = UnityEngine.Object;
using Random = System.Random;
using Type = System.Type;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
namespace DragonMapExpansion;

internal static class ExpansionGate
{
	internal const int WuMingModId = 31249;

	private static MelonPreferences_Entry<bool> _mode;

	private static MelonPreferences_Category _cat;

	private static object _lastTypeProbe;

	private static bool _resolved;

	private static Type _wmType;

	private static string _lastWorldNote = "";

	private static float _nextAutoCheck;

	private static bool _worldExpanded;

	private static bool _worldFree = true;

	private static int _lastProtectLogWorld;

	// v3.11.1 新游戏：StartNewGame 生成完原版世界后由 NewGameRuntime.Postfix 调用 WuMing
	// 增量注入器；此时世界还没出现南境区名，WorldLooksExpanded() 会误判为“未扩展旧档”，
	// 从而被我们自己的 AllowWuMingInjection() 拦下。这里提供一次性放行。
	private static bool _forceAllowInject;

	public static string LastStatus = "关闭";

	internal static bool Desired
	{
		get
		{
			if (_mode != null)
			{
				return _mode.Value;
			}
			return false;
		}
	}

	internal static bool Active
	{
		get
		{
			if (Desired && _worldExpanded)
			{
				return _worldFree;
			}
			return false;
		}
	}

	private static object Instance
	{
		get
		{
			try
			{
				ResolveWuMing();
				if (_wmType == null)
				{
					return null;
				}
				PropertyInfo property = _wmType.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (property != null)
				{
					return property.GetValue(null, null);
				}
				FieldInfo field = _wmType.GetField("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				return (field == null) ? null : field.GetValue(null);
			}
			catch
			{
				return null;
			}
		}
	}

	private static bool ModeAllowsExpansion()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		try
		{
			WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			if (val != null)
			{
				return (int)val.gameMode == 1;
			}
			StartMenuController instance = StartMenuController.Instance;
			if ((Object)(object)instance != (Object)null && (Object)(object)instance.startMenu != (Object)null && instance.startMenu.activeInHierarchy)
			{
				StartGameSettingController instance2 = StartGameSettingController.Instance;
				if ((Object)(object)instance2 != (Object)null)
				{
					return instance2.gameMode == 1;
				}
			}
		}
		catch
		{
		}
		return true;
	}

	internal static bool ModeAllowsExpansionNow()
	{
		return ModeAllowsExpansion();
	}

	public static void Init()
	{
		_cat = MelonPreferences.CreateCategory("DragonMapExpansionMode", "龙胤立志传 - 扩展地图开关");
		_mode = _cat.CreateEntry<bool>("ExpandedMapEnabled", false, (string)null, "主菜单右侧扩展地图开关（默认关闭）；只有开启后新建角色才接入扩展区域", false, false, (ValueValidator)null, (string)null);
		MelonLogger.Msg("[DragonMapGate] mode entry=" + ((MelonPreferences_Entry)_mode).Identifier + " default/current=" + _mode.Value);
	}

	private static void ResolveWuMing()
	{
		if (_resolved)
		{
			return;
		}
		try
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				try
				{
					string name = assembly.GetName().Name;
					if (name != null && name.IndexOf("WuMing", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						Type type = assembly.GetType("WuMingResourceManager.Resource.RuntimeResourceManager", throwOnError: false);
						if (type != null)
						{
							_wmType = type;
							break;
						}
					}
				}
				catch
				{
				}
			}
			if (_wmType == null)
			{
				_wmType = AccessTools.TypeByName("WuMingResourceManager.Resource.RuntimeResourceManager");
			}
			_resolved = _wmType != null;
		}
		catch
		{
		}
	}

	private static object FindCollection(object rt)
	{
		try
		{
			FieldInfo field = rt.GetType().GetField("_modCollections", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			IEnumerable enumerable = ((field == null) ? null : (field.GetValue(rt) as IEnumerable));
			if (enumerable == null)
			{
				return null;
			}
			foreach (object item in enumerable)
			{
				if (item == null)
				{
					continue;
				}
				PropertyInfo property = item.GetType().GetProperty("ModID", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (!(property == null))
				{
					int num = 0;
					try
					{
						num = Convert.ToInt32(property.GetValue(item, null));
					}
					catch
					{
					}
					if (num == 31249)
					{
						return item;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static bool QueryWuMingEnabled(object rt, out object collection)
	{
		collection = FindCollection(rt);
		if (collection == null)
		{
			return false;
		}
		try
		{
			PropertyInfo property = collection.GetType().GetProperty("IsEnabled", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (property != null)
			{
				return Convert.ToBoolean(property.GetValue(collection, null));
			}
			FieldInfo field = collection.GetType().GetField("IsEnabled", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			return field != null && Convert.ToBoolean(field.GetValue(collection));
		}
		catch
		{
			return false;
		}
	}

	private static bool InvokeWuMing(object rt, string method)
	{
		try
		{
			MethodInfo method2 = _wmType.GetMethod(method, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(int) }, null);
			if (method2 == null)
			{
				MelonLogger.Warning("[DragonMapGate] WuMing method missing: " + method);
				return false;
			}
			object obj = method2.Invoke(rt, new object[1] { 31249 });
			return obj is bool && (bool)obj;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapGate] " + method + " EX: " + (ex.InnerException ?? ex).Message);
			return false;
		}
	}

	private static string InfoPath()
	{
		try
		{
			return Path.Combine(Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(ExpansionGate).Assembly.Location), "..")), "WuMing", "Mods", "mods_info.json");
		}
		catch
		{
			return null;
		}
	}

	private static void PersistInfo(bool enabled)
	{
		try
		{
			string text = InfoPath();
			if (text != null && File.Exists(text))
			{
				string text2 = File.ReadAllText(text);
				string pattern = "(\"Mod_7A11\"\\s*:\\s*\\{[^{}]*?\"Enabled\"\\s*:\\s*)(true|false)";
				string replacement = "${1}" + (enabled ? "true" : "false");
				string text3 = Regex.Replace(text2, pattern, replacement, RegexOptions.Singleline);
				if (text3 != text2)
				{
					File.WriteAllText(text, text3, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				}
				MelonLogger.Msg("[DragonMapGate] persist " + enabled + " path=" + text + " changed=" + (text3 != text2));
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapGate] persist mods_info: " + ex.Message);
		}
	}

	private static bool WorldLooksExpanded()
	{
		try
		{
			WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			if (val == null || val.Areas == null || val.Areas.Count == 0)
			{
				return false;
			}
			for (int i = 0; i < val.Areas.Count; i++)
			{
				AreaData val2 = val.Areas[i];
				if (val2 == null)
				{
					continue;
				}
				if (val2.areaName == "十三行" || val2.areaName == "血影楼")
				{
					return true;
				}
				for (int j = 0; j < MapRuntime.V2Areas.Length; j++)
				{
					if (val2.areaName == MapRuntime.V2Areas[j].Name)
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public static void SetMode(bool value, string reason)
	{
		if (_mode == null)
		{
			return;
		}
		bool value2 = _mode.Value;
		_mode.Value = value;
		try
		{
			MelonPreferences.Save();
		}
		catch
		{
		}
		LastStatus = (value ? "开启" : "关闭");
		if (value2 != value || !string.IsNullOrEmpty(reason))
		{
			MelonLogger.Msg("[DragonMapGate] mode " + (value ? "ON" : "OFF") + " (" + reason + ")");
		}
		try
		{
			PersistInfo(value);
		}
		catch
		{
		}
		if (!value)
		{
			try
			{
				MapRuntime.DeactivateForGate();
			}
			catch
			{
			}
			try
			{
				QuickTravelRuntime.DeactivateForGate();
			}
			catch
			{
			}
		}
		_nextAutoCheck = 0f;
	}

	public static void ToggleFromMenu()
	{
		SetMode(!Desired, "main-menu toggle");
		ApplyWuMingNow();
	}

	private static void ApplyWuMingNow()
	{
		object instance = Instance;
		if (instance == null)
		{
			return;
		}
		object collection;
		bool flag = QueryWuMingEnabled(instance, out collection);
		if (collection == null)
		{
			return;
		}
		bool flag2 = Desired && ModeAllowsExpansion();
		if (flag != flag2)
		{
			bool flag3 = InvokeWuMing(instance, flag2 ? "EnableModById" : "DisableModById");
			MelonLogger.Msg("[DragonMapGate] WuMing " + (flag2 ? "Enable" : "Disable") + " ModID=" + 31249 + " -> " + flag3);
			if (flag3)
			{
				PersistInfo(flag2);
			}
		}
	}

	public static void Tick()
	{
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (_mode == null)
			{
				return;
			}
			bool flag = ModeAllowsExpansion();
			bool worldFree = _worldFree;
			_worldFree = flag;
			if (worldFree != flag)
			{
				MelonLogger.Msg("[DragonMapGate] game mode allows expansion=" + flag + " (only 自由模式/Free)");
			}
			bool flag2 = WorldLooksExpanded() && flag;
			if (flag2 != _worldExpanded)
			{
				_worldExpanded = flag2;
				MelonLogger.Msg("[DragonMapGate] world expanded=" + flag2 + " desired=" + Desired);
				if (!flag2)
				{
					try
					{
						MapRuntime.DeactivateForGate();
					}
					catch
					{
					}
					try
					{
						QuickTravelRuntime.DeactivateForGate();
					}
					catch
					{
					}
				}
			}
			if (flag2 && !Desired && Time.unscaledTime >= _nextAutoCheck)
			{
				SetMode(value: true, "loading a save that already contains the expanded southern regions");
				ApplyWuMingNow();
			}
			if (flag2 && Desired && Time.unscaledTime >= _nextAutoCheck)
			{
				_nextAutoCheck = Time.unscaledTime + 0.25f;
			}
			if (!flag2 && Desired)
			{
				try
				{
					WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
					if (val != null && val.Areas != null && val.Areas.Count > 0 && _lastProtectLogWorld != val.GetHashCode())
					{
						_lastProtectLogWorld = val.GetHashCode();
						MelonLogger.Msg("[DragonMapGate] old vanilla save protected: areas=" + val.Areas.Count + " even though menu switch is ON");
					}
				}
				catch
				{
				}
			}
			ApplyWuMingNow();
			try
			{
				Scene activeScene = SceneManager.GetActiveScene();
				string name = activeScene.name;
				if (name != _lastWorldNote)
				{
					_lastWorldNote = name;
					MelonLogger.Msg("[DragonMapGate] scene=" + name + " active=" + Active + " wuMingResolved=" + _resolved);
				}
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapGate] Tick: " + ex.Message);
		}
	}

	internal static bool AllowWuMingInjection()
	{
		if (_forceAllowInject)
		{
			_worldExpanded = true;
			_worldFree = true;
			return true;
		}
		bool num = WorldLooksExpanded();
		bool flag = (_worldFree = ModeAllowsExpansion());
		if (num && flag)
		{
			_worldExpanded = true;
		}
		return num && flag;
	}

	internal static void BeginNewGameInject()
	{
		_forceAllowInject = true;
		_worldExpanded = true;
		_worldFree = true;
	}

	internal static void EndNewGameInject()
	{
		_forceAllowInject = false;
	}
}
