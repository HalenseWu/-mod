using System;
using Il2Cpp;
using MelonLoader;
using UnityEngine;
using UnityEngine.SceneManagement;

using Object = UnityEngine.Object;
using Random = System.Random;
using Type = System.Type;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
namespace DragonMapExpansion;

internal static class MainMenuToggleUI
{
	private static GUIStyle _style;

	private static Texture2D _offTex;

	private static Texture2D _hoverTex;

	private static Texture2D _onTex;

	private static Texture2D _onHoverTex;

	private static Texture2D _edgeOff;

	private static Texture2D _edgeOn;

	private static Texture2D _shadow;

	private static bool _stylesReady;

	private static string _lastScene = "";

	private static Texture2D Solid(int r, int g, int b, int a)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		Texture2D val = new Texture2D(1, 1, (TextureFormat)4, false);
		val.SetPixel(0, 0, new Color((float)r / 255f, (float)g / 255f, (float)b / 255f, (float)a / 255f));
		val.Apply();
		return val;
	}

	private static void EnsureStyles()
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected O, but got Unknown
		if (_stylesReady)
		{
			return;
		}
		try
		{
			Font uiFont = MapOverlayUI.UiFont;
			if (!((Object)(object)uiFont == (Object)null))
			{
				_offTex = Solid(27, 34, 38, 232);
				_hoverTex = Solid(43, 53, 57, 242);
				_onTex = Solid(88, 43, 20, 246);
				_onHoverTex = Solid(113, 55, 24, 250);
				_edgeOff = Solid(140, 129, 98, 235);
				_edgeOn = Solid(224, 157, 66, 255);
				_shadow = Solid(0, 0, 0, 150);
				_style = new GUIStyle(GUI.skin.button);
				_style.font = uiFont;
				_style.fontSize = 34;
				_style.fontStyle = (FontStyle)1;
				_style.alignment = (TextAnchor)4;
				_style.padding = new RectOffset(8, 8, 4, 4);
				_style.border = new RectOffset(0, 0, 0, 0);
				_stylesReady = true;
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapGate] toggle styles: " + ex.Message);
		}
	}

	private static bool IsMainMenu()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			try
			{
				StartMenuController instance = StartMenuController.Instance;
				if ((Object)(object)instance != (Object)null && (Object)(object)instance.startMenu != (Object)null && instance.startMenu.activeInHierarchy)
				{
					return false;
				}
				SettingMenuController instance2 = SettingMenuController.Instance;
				if ((Object)(object)instance2 != (Object)null && (Object)(object)instance2.settingMenu != (Object)null && instance2.settingMenu.activeInHierarchy)
				{
					return false;
				}
				SaveLoadMenuController instance3 = SaveLoadMenuController.Instance;
				if ((Object)(object)instance3 != (Object)null && (Object)(object)instance3.saveLoadMenu != (Object)null && instance3.saveLoadMenu.activeInHierarchy)
				{
					return false;
				}
			}
			catch
			{
			}
			Scene activeScene = SceneManager.GetActiveScene();
			string name = activeScene.name;
			if (name != _lastScene)
			{
				_lastScene = name;
				MelonLogger.Msg("[DragonMapGate] UI scene=" + name);
			}
			return name.IndexOf("MainMenu", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("TitleScene", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("主菜单", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		catch
		{
			return false;
		}
	}

	private static void Fill(Rect r, Color c)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Color color = GUI.color;
		GUI.color = c;
		GUI.DrawTexture(r, (Texture)(object)Texture2D.whiteTexture, (ScaleMode)0);
		GUI.color = color;
	}

	public static void Draw()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		if (!IsMainMenu())
		{
			return;
		}
		EnsureStyles();
		if (_stylesReady)
		{
			float num = Mathf.Clamp((float)Screen.width * 0.155f, 250f, 380f);
			float num2 = Mathf.Clamp((float)Screen.height * 0.066f, 62f, 96f);
			float num3 = (float)Screen.width - num - Mathf.Max(16f, (float)Screen.width * 0.012f);
			float num4 = (float)Screen.height * 0.7535f - num2 * 0.5f;
			Rect r = default(Rect);
			r = new Rect(num3, num4, num, num2);
			bool desired = ExpansionGate.Desired;
			bool flag = r.Contains(Event.current.mousePosition);
			Color color = GUI.color;
			Fill(new Rect(num3 + 7f, num4 + 8f, num, num2), new Color(0f, 0f, 0f, 0.58f));
			Fill(r, desired ? new Color(0.88f, 0.62f, 0.26f, 1f) : new Color(0.59f, 0.54f, 0.4f, 0.94f));
			Rect val = new Rect(num3 + 2f, num4 + 2f, num - 4f, num2 - 4f);
			Color c = ((!desired) ? (flag ? new Color(0.18f, 0.22f, 0.23f, 0.97f) : new Color(0.11f, 0.14f, 0.16f, 0.94f)) : (flag ? new Color(0.53f, 0.25f, 0.08f, 1f) : new Color(0.34f, 0.16f, 0.07f, 1f)));
			Fill(val, c);
			Color c2 = (desired ? new Color(1f, 0.73f, 0.36f, 1f) : new Color(0.7f, 0.65f, 0.5f, 0.9f));
			Fill(new Rect(num3 + 10f, num4 + 9f, num - 20f, 1.5f), c2);
			Fill(new Rect(num3 + 10f, num4 + num2 - 10f, num - 20f, 1.5f), c2);
			GUIStyleState normal = _style.normal;
			GUIStyleState hover = _style.hover;
			Color val3 = (_style.active.textColor = (desired ? new Color(1f, 0.76f, 0.36f, 1f) : new Color(0.89f, 0.86f, 0.74f, 1f)));
			Color textColor = (hover.textColor = val3);
			normal.textColor = textColor;
			GUIStyleState normal2 = _style.normal;
			GUIStyleState hover2 = _style.hover;
			Texture2D val6 = (_style.active.background = null);
			Texture2D background = (hover2.background = val6);
			normal2.background = background;
			GUI.color = Color.white;
			if (GUI.Button(val, "扩展地图", _style))
			{
				ExpansionGate.ToggleFromMenu();
				MelonLogger.Msg("[DragonMapGate] menu click -> " + (ExpansionGate.Desired ? "ON" : "OFF"));
			}
			GUI.color = color;
		}
	}
}
