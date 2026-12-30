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

internal static class MapOverlayUI
{
	public enum Mode
	{
		None,
		Bounty,
		Darknet,
		Aogang,
		Academy
	}

	private static Mode _mode;

	private static Font _font;

	private static GUIStyle _title;

	private static GUIStyle _label;

	private static GUIStyle _small;

	private static GUIStyle _rowName;

	private static GUIStyle _button;

	private static GUIStyle _header;

	private static GUIStyle _center;

	private static Font _inkFont;

	private static GUIStyle _inkTitle;

	private static GUIStyle _inkLabel;

	private static GUIStyle _inkSmall;

	private static GUIStyle _inkHeader;

	private static GUIStyle _inkName;

	private static GUIStyle _inkCenter;

	private static GUIStyle _inkButton;

	private static Texture2D _panelTex;

	private static Texture2D _rowTex;

	private static Texture2D _accentTex;

	private static Texture2D _darkTex;

	private static Vector2 _scroll;

	private static Vector2 _scroll2;

	private static Vector2 _academyScroll;

	private static string _toast;

	private static float _toastUntil;

	private static bool _stylesReady;

	private static bool _styleError;

	private static float _lastBoardRefresh;

	private static System.Collections.Generic.List<ItemData> _goodsCache;

	private static int _buyMessageUntil;

	public static bool AnyOpen => _mode != Mode.None;

	public static Mode CurrentMode => _mode;

	public static Font UiFont
	{
		get
		{
			EnsureStyles();
			return _font;
		}
	}

	public static void ToggleBounty()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		int num;
		if (_mode != Mode.Bounty)
		{
			num = 1;
			if (num != 0)
			{
				HideQuickTravelIfOpen();
			}
		}
		else
		{
			num = 0;
		}
		_mode = (Mode)num;
		_scroll = Vector2.zero;
		if (_mode == Mode.Bounty)
		{
			EconomyRuntime.GetBountyBoard(forceRefresh: true);
		}
	}

	public static void ToggleDarknet()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		int num;
		if (_mode != Mode.Darknet)
		{
			num = 2;
			if (num != 0)
			{
				HideQuickTravelIfOpen();
			}
		}
		else
		{
			num = 0;
		}
		_mode = (Mode)num;
		_scroll2 = Vector2.zero;
		if (_mode == Mode.Darknet)
		{
			RefreshGoods();
		}
	}

	public static void ShowAogang()
	{
		_mode = Mode.Aogang;
	}

	public static void OpenDarknet()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		HideQuickTravelIfOpen();
		_mode = Mode.Darknet;
		_scroll2 = Vector2.zero;
		RefreshGoods();
	}

	public static void OpenAcademy()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		HideQuickTravelIfOpen();
		_mode = Mode.Academy;
		_academyScroll = Vector2.zero;
	}

	public static void Close()
	{
		_mode = Mode.None;
	}

	private static void HideQuickTravelIfOpen()
	{
		try
		{
			QuickTravelUIController instance = QuickTravelUIController.Instance;
			if ((Object)(object)instance != (Object)null && (Object)(object)instance.quickTravelUI != (Object)null)
			{
				instance.HideQuickTravelUI();
			}
		}
		catch
		{
		}
	}

	public static void PushToast(string s)
	{
		_toast = s;
		_toastUntil = Time.unscaledTime + 6f;
	}

	private static void RefreshGoods()
	{
		try
		{
			_goodsCache = CustomBuildingRuntime.GetDarknetGoods();
		}
		catch (Exception ex)
		{
			_goodsCache = new System.Collections.Generic.List<ItemData>();
			MelonLogger.Error("[DragonMapExpansion] GetDarknetGoods EX: " + ex.Message);
		}
	}

	private static Texture2D MakeTex(byte r, byte g, byte b, byte a)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		Texture2D val = new Texture2D(1, 1, (TextureFormat)4, false);
		val.SetPixel(0, 0, new Color((float)(int)r / 255f, (float)(int)g / 255f, (float)(int)b / 255f, (float)(int)a / 255f));
		val.Apply();
		return val;
	}

	private static void EnsureStyles()
	{
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Expected O, but got Unknown
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Expected O, but got Unknown
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Expected O, but got Unknown
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Expected O, but got Unknown
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Expected O, but got Unknown
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Expected O, but got Unknown
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Expected O, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected O, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Expected O, but got Unknown
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Expected O, but got Unknown
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Expected O, but got Unknown
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Expected O, but got Unknown
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		if (_stylesReady || _styleError)
		{
			return;
		}
		try
		{
			string[] array = new string[4] { "Microsoft YaHei UI", "Microsoft YaHei", "SimHei", "SimSun" };
			for (int i = 0; i < array.Length; i++)
			{
				if (!((Object)(object)_font == (Object)null))
				{
					break;
				}
				try
				{
					_font = Font.CreateDynamicFontFromOSFont(array[i], 20);
				}
				catch
				{
					_font = null;
				}
			}
			if ((Object)(object)_font == (Object)null)
			{
				_font = GUI.skin.font;
			}
			if ((Object)(object)_font == (Object)null)
			{
				_styleError = true;
				return;
			}
			_panelTex = MakeTex(31, 36, 40, 246);
			_rowTex = MakeTex(59, 67, 66, 180);
			_accentTex = MakeTex(192, 152, 80, byte.MaxValue);
			_darkTex = MakeTex(20, 22, 27, 250);
			_title = new GUIStyle(GUI.skin.label);
			_title.font = _font;
			_title.fontSize = 26;
			_title.fontStyle = (FontStyle)1;
			_title.normal.textColor = new Color(0.98f, 0.86f, 0.57f);
			_label = new GUIStyle(GUI.skin.label);
			_label.font = _font;
			_label.fontSize = 18;
			_label.normal.textColor = new Color(0.92f, 0.92f, 0.86f);
			_label.wordWrap = true;
			_small = new GUIStyle(_label);
			_small.fontSize = 15;
			_small.normal.textColor = new Color(0.76f, 0.79f, 0.76f);
			_rowName = new GUIStyle(_label);
			_rowName.fontSize = 18;
			_header = new GUIStyle(_label);
			_header.fontSize = 15;
			_header.normal.textColor = new Color(0.76f, 0.74f, 0.61f);
			_center = new GUIStyle(_label);
			_center.alignment = (TextAnchor)4;
			_button = new GUIStyle(GUI.skin.button);
			_button.font = _font;
			_button.fontSize = 17;
			_button.normal.textColor = Color.black;
			_button.hover.textColor = Color.black;
			_button.active.textColor = Color.black;
			_stylesReady = true;
			try
			{
				Color pixel = _panelTex.GetPixel(0, 0);
				MelonLogger.Msg("[DragonMapExpansion] overlay styles ready: panel=" + ((Object)(object)_panelTex != (Object)null) + " size=" + ((Texture)_panelTex).width + "x" + ((Texture)_panelTex).height + " pixel=" + pixel.r.ToString("0.###") + "," + pixel.g.ToString("0.###") + "," + pixel.b.ToString("0.###") + "," + pixel.a.ToString("0.###"));
			}
			catch (Exception ex)
			{
				MelonLogger.Msg("[DragonMapExpansion] overlay texture probe EX: " + ex.Message);
			}
			try
			{
				string[] array2 = new string[4] { "KaiTi", "STKaiti", "FangSong", "SimSun" };
				for (int j = 0; j < array2.Length; j++)
				{
					if (!((Object)(object)_inkFont == (Object)null))
					{
						break;
					}
					try
					{
						_inkFont = Font.CreateDynamicFontFromOSFont(array2[j], 26);
					}
					catch
					{
						_inkFont = null;
					}
				}
				if ((Object)(object)_inkFont == (Object)null)
				{
					_inkFont = _font;
				}
				Color textColor = default(Color);
				textColor = new Color(0.17f, 0.125f, 0.085f);
				_inkTitle = new GUIStyle(_title);
				_inkTitle.font = _inkFont;
				_inkTitle.fontSize = 34;
				_inkTitle.fontStyle = (FontStyle)1;
				_inkTitle.normal.textColor = textColor;
				_inkLabel = new GUIStyle(_label);
				_inkLabel.font = _inkFont;
				_inkLabel.fontSize = 21;
				_inkLabel.normal.textColor = textColor;
				_inkLabel.wordWrap = true;
				_inkName = new GUIStyle(_inkLabel);
				_inkName.fontSize = 20;
				_inkSmall = new GUIStyle(_inkLabel);
				_inkSmall.fontSize = 16;
				_inkSmall.normal.textColor = new Color(0.33f, 0.27f, 0.19f);
				_inkHeader = new GUIStyle(_inkSmall);
				_inkHeader.fontSize = 17;
				_inkHeader.fontStyle = (FontStyle)1;
				_inkHeader.normal.textColor = new Color(0.29f, 0.21f, 0.13f);
				_inkCenter = new GUIStyle(_inkLabel);
				_inkCenter.alignment = (TextAnchor)4;
				_inkButton = new GUIStyle(_button);
				_inkButton.font = _inkFont;
				_inkButton.fontSize = 20;
			}
			catch (Exception ex2)
			{
				MelonLogger.Warning("[DragonMapExpansion] ink styles EX: " + ex2.Message);
				_inkTitle = _title;
				_inkLabel = _label;
				_inkName = _rowName;
				_inkSmall = _small;
				_inkHeader = _header;
				_inkCenter = _center;
				_inkButton = _button;
			}
		}
		catch (Exception ex3)
		{
			_styleError = true;
			MelonLogger.Error("[DragonMapExpansion] GUI style EX: " + ex3.Message);
		}
	}

	private static void Box(Rect r, Color c, Texture2D tex)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		Color color = GUI.color;
		Color white = Color.white;
		if ((Object)(object)tex == (Object)(object)_panelTex)
		{
			white = new Color(0.12156863f, 12f / 85f, 8f / 51f, 82f / 85f);
		}
		else if ((Object)(object)tex == (Object)(object)_rowTex)
		{
			white = new Color(0.23137255f, 0.2627451f, 22f / 85f, 0.7058824f);
		}
		else if ((Object)(object)tex == (Object)(object)_accentTex)
		{
			white = new Color(64f / 85f, 0.59607846f, 16f / 51f, 1f);
		}
		else if ((Object)(object)tex == (Object)(object)_darkTex)
		{
			white = new Color(4f / 51f, 0.08627451f, 9f / 85f, 50f / 51f);
		}
		GUI.color = new Color(c.r * white.r, c.g * white.g, c.b * white.b, c.a * white.a);
		GUI.DrawTexture(r, (Texture)(object)Texture2D.whiteTexture);
		GUI.color = color;
	}

	public static void Draw()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		if (_toast != null && Time.unscaledTime < _toastUntil)
		{
			EnsureStyles();
			if (_stylesReady)
			{
				float num = Mathf.Min(900f, (float)Screen.width - 80f);
				Rect val = default(Rect);
				val = new Rect(((float)Screen.width - num) * 0.5f, (float)Screen.height - 145f, num, 46f);
				Box(new Rect(val.x - 3f, val.y - 3f, val.width + 6f, val.height + 6f), Color.white, _accentTex);
				Box(val, Color.white, _darkTex);
				GUIStyle val2 = new GUIStyle(_center);
				val2.normal.textColor = new Color(1f, 0.88f, 0.55f);
				GUI.Label(val, "  " + _toast, val2);
			}
		}
		if (_mode == Mode.None)
		{
			return;
		}
		EnsureStyles();
		if (!_stylesReady)
		{
			return;
		}
		try
		{
			if (_mode == Mode.Bounty)
			{
				DrawBounty();
			}
			else if (_mode == Mode.Darknet)
			{
				DrawDarknet();
			}
			else if (_mode == Mode.Academy)
			{
				DrawAcademy();
			}
			else
			{
				DrawAogang();
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] OnGUI EX: " + ex.Message);
			_mode = Mode.None;
		}
	}

	private static Rect Frame(float w, float h, string title)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		w = Mathf.Min(w, (float)Screen.width - 60f);
		h = Mathf.Min(h, (float)Screen.height - 70f);
		Rect val = default(Rect);
		val = new Rect(((float)Screen.width - w) * 0.5f, ((float)Screen.height - h) * 0.5f - 10f, w, h);
		Box(new Rect(val.x - 3f, val.y - 3f, val.width + 6f, val.height + 6f), Color.white, _accentTex);
		Box(val, Color.white, _panelTex);
		Box(new Rect(val.x + 20f, val.y + 58f, val.width - 40f, 2f), Color.white, _accentTex);
		GUI.Label(new Rect(val.x + 24f, val.y + 13f, val.width - 160f, 42f), title, _title);
		if (GUI.Button(new Rect(val.x + val.width - 115f, val.y + 14f, 92f, 34f), "关闭", _button))
		{
			_mode = Mode.None;
		}
		return val;
	}

	private static void TintRect(Rect r, Color c)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Color color = GUI.color;
		GUI.color = c;
		GUI.DrawTexture(r, (Texture)(object)Texture2D.whiteTexture);
		GUI.color = color;
	}

	private static Rect PaperFrame(float w, float h, string title)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		w = Mathf.Min(w, (float)Screen.width - 60f);
		h = Mathf.Min(h, (float)Screen.height - 70f);
		Rect val = default(Rect);
		val = new Rect(((float)Screen.width - w) * 0.5f, ((float)Screen.height - h) * 0.5f - 10f, w, h);
		TintRect(new Rect(val.x - 7f, val.y - 5f, val.width + 14f, val.height + 16f), new Color(0.14f, 0.1f, 0.07f, 0.38f));
		TintRect(new Rect(val.x - 3f, val.y - 3f, val.width + 6f, val.height + 6f), new Color(0.3f, 0.235f, 0.16f, 1f));
		TintRect(val, new Color(0.965f, 0.938f, 0.862f, 0.985f));
		TintRect(new Rect(val.x + 2f, val.y + 2f, val.width - 4f, val.height - 4f), new Color(0.985f, 0.964f, 0.905f, 0.65f));
		TintRect(new Rect(val.x + 16f, val.y + 12f, val.width - 32f, 2f), new Color(0.62f, 0.46f, 0.25f, 0.95f));
		TintRect(new Rect(val.x + 16f, val.y + val.height - 14f, val.width - 32f, 2f), new Color(0.62f, 0.46f, 0.25f, 0.95f));
		TintRect(new Rect(val.x + 34f, val.y + 76f, val.width - 68f, 1.5f), new Color(0.45f, 0.33f, 0.2f, 0.75f));
		TintRect(new Rect(val.x + 30f, val.y + 20f, 38f, 40f), new Color(0.58f, 0.13f, 0.1f, 0.94f));
		GUI.Label(new Rect(val.x + 30f, val.y + 20f, 38f, 40f), "赏", (_inkCenter != null) ? MakeSealStyle() : _inkCenter);
		GUI.Label(new Rect(val.x + 84f, val.y + 15f, val.width - 240f, 50f), title, _inkTitle);
		if (GUI.Button(new Rect(val.x + val.width - 112f, val.y + 16f, 88f, 34f), "关闭", _inkButton))
		{
			_mode = Mode.None;
		}
		return val;
	}

	private static GUIStyle MakeSealStyle()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		GUIStyle val = new GUIStyle(_inkCenter)
		{
			fontSize = 28,
			fontStyle = (FontStyle)1
		};
		val.normal.textColor = new Color(0.98f, 0.9f, 0.72f);
		return val;
	}

	private static void DrawBounty()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Expected O, but got Unknown
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		float num = 1080f;
		float h = 800f;
		Rect val = PaperFrame(num, h, "血影楼 · 悬赏榜");
		if (Time.unscaledTime - _lastBoardRefresh > 1.5f)
		{
			_lastBoardRefresh = Time.unscaledTime;
			EconomyRuntime.GetBountyBoard(forceRefresh: true);
		}
		System.Collections.Generic.List<EconomyRuntime.BountyRow> bountyBoard = EconomyRuntime.GetBountyBoard();
		Color val2 = default(Color);
		val2 = new Color(0.19f, 0.14f, 0.09f);
		new Color(0.58f, 0.16f, 0.1f);
		GUI.Label(new Rect(val.x + 34f, val.y + 83f, num - 240f, 28f), "暗源余额：" + EconomyRuntime.DarkSource + " 点      ·      按恶名降序，仅列天下前二十", _inkLabel);
		GUI.Label(new Rect(val.x + num - 245f, val.y + 83f, 210f, 28f), "F8 / ESC    关闭", _inkSmall);
		float num2 = val.y + 121f;
		float num3 = val.height - 168f;
		float num4 = num - 58f;
		float num5 = 32f;
		Rect val3 = new Rect(val.x + 22f, num2, num - 44f, num3);
		Rect val4 = default(Rect);
		val4 = new Rect(0f, 0f, num4, num5 * (float)(bountyBoard.Count + 1) + 8f);
		_scroll = GUI.BeginScrollView(val3, _scroll, val4);
		float[] array = new float[6] { 8f, 63f, 262f, 470f, 650f, 785f };
		string[] array2 = new string[6] { "名次", "角色", "门派 / 称号", "恶名值", "原生赏银", "暗源奖励" };
		for (int i = 0; i < array2.Length; i++)
		{
			GUI.Label(new Rect(array[i], 2f, (float)((i == 2) ? 210 : 150), 26f), array2[i], _inkHeader);
		}
		for (int j = 0; j < bountyBoard.Count; j++)
		{
			EconomyRuntime.BountyRow bountyRow = bountyBoard[j];
			float num6 = num5 * (float)(j + 1) + 4f;
			if (j % 2 == 0)
			{
				TintRect(new Rect(2f, num6 - 3f, num4 - 8f, num5 - 1f), new Color(0.45f, 0.34f, 0.2f, 0.12f));
			}
			Color textColor = (Color)((bountyRow.Rank == 1) ? new Color(0.66f, 0.14f, 0.09f) : ((bountyRow.Rank <= 3) ? new Color(0.56f, 0.23f, 0.1f) : ((bountyRow.Rank <= 10) ? new Color(0.54f, 0.36f, 0.12f) : val2)));
			GUIStyle val5 = new GUIStyle(_inkLabel);
			val5.fontSize = 20;
			val5.normal.textColor = textColor;
			GUI.Label(new Rect(array[0], num6, 55f, 28f), "#" + bountyRow.Rank, val5);
			GUI.Label(new Rect(array[1], num6, 195f, 28f), bountyRow.Name + (bountyRow.Rewarded ? "  [已领赏]" : ""), _inkName);
			string text = bountyRow.ForceName + (string.IsNullOrEmpty(bountyRow.Title) ? "" : (" · " + bountyRow.Title));
			GUI.Label(new Rect(array[2], num6, 210f, 28f), text, _inkName);
			GUI.Label(new Rect(array[3], num6, 150f, 28f), bountyRow.BadFame.ToString("0.#"), val5);
			GUI.Label(new Rect(array[4], num6, 130f, 28f), (bountyRow.NativePrice > 0) ? bountyRow.NativePrice.ToString() : "恶名不足", _inkName);
			GUI.Label(new Rect(array[5], num6, 150f, 28f), "+" + bountyRow.DarkSourceReward + " 暗源", val5);
		}
		GUI.EndScrollView();
		GUI.Label(new Rect(val.x + 34f, val.y + val.height - 44f, num - 68f, 28f), "捉拿归案时自动结算：额外赏银为原生赏银的两倍，并记入对应暗源奖励。", _inkSmall);
	}

	private static void DrawDarknet()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Expected O, but got Unknown
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		float num = 1040f;
		float h = 800f;
		Rect val = Frame(num, h, "血影楼 · 暗网  （四阶以上金/红材料 · 1 暗源 = 1000 银两价值）");
		if (_goodsCache == null)
		{
			RefreshGoods();
		}
		GUI.Label(new Rect(val.x + 28f, val.y + 68f, num - 220f, 28f), "暗源余额：" + EconomyRuntime.DarkSource + " 点      ·      F9 打开/关闭暗网，ESC 关闭", _label);
		GUI.Label(new Rect(val.x + num - 300f, val.y + 68f, 270f, 28f), "价格 = 物品价值 ÷ 1000（四舍五入）", _small);
		float num2 = val.y + 104f;
		float num3 = val.height - 148f;
		float num4 = num - 58f;
		float num5 = 35f;
		int num6 = ((_goodsCache != null) ? _goodsCache.Count : 0);
		Rect val2 = new Rect(val.x + 22f, num2, num - 44f, num3);
		Rect val3 = default(Rect);
		val3 = new Rect(0f, 0f, num4, num5 * (float)(num6 + 1) + 6f);
		_scroll2 = GUI.BeginScrollView(val2, _scroll2, val3);
		float[] array = new float[5] { 10f, 360f, 520f, 615f, 760f };
		string[] array2 = new string[5] { "材料名称", "色阶", "价值(银两)", "暗源价格", "" };
		for (int i = 0; i < array2.Length; i++)
		{
			GUI.Label(new Rect(array[i], 2f, (float)((i == 3) ? 135 : 200), 26f), array2[i], _header);
		}
		for (int j = 0; j < num6; j++)
		{
			ItemData val4 = _goodsCache[j];
			if (val4 != null)
			{
				float num7 = num5 * (float)(j + 1) + 4f;
				int num8 = CustomBuildingRuntime.DarknetCost(val4);
				if (j % 2 == 0)
				{
					Box(new Rect(2f, num7 - 3f, num4 - 8f, num5 - 1f), new Color(1f, 1f, 1f, 0.1f), _rowTex);
				}
				GUIStyle val5 = new GUIStyle(_label);
				val5.fontSize = 18;
				val5.normal.textColor = CustomBuildingRuntime.TierColor(val4.rareLv);
				GUI.Label(new Rect(array[0], num7, 340f, 29f), val4.name, val5);
				GUI.Label(new Rect(array[1], num7, 150f, 29f), CustomBuildingRuntime.TierName(val4.rareLv), val5);
				GUI.Label(new Rect(array[2], num7, 95f, 29f), val4.value.ToString(), _label);
				GUI.Label(new Rect(array[3], num7, 110f, 29f), num8 + " 点", val5);
				if (GUI.Button(new Rect(array[4], num7 - 1f, 108f, 29f), "兑换", _button))
				{
					PushToast(CustomBuildingRuntime.BuyDarknetItem(val4));
					_lastBoardRefresh = -1f;
				}
			}
		}
		GUI.EndScrollView();
		GUI.Label(new Rect(val.x + 26f, val.y + val.height - 38f, num - 52f, 26f), "暗网只兑换四阶以上的金色 / 红色材料。兑换成功立即放入主角背包；暗源不足时不可兑换。", _small);
	}

	private static void DrawAogang()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		float num = 700f;
		float num2 = 380f;
		Rect val = Frame(num, num2, "十三行 · 澳港");
		int aogangLevel = CustomBuildingRuntime.GetAogangLevel(31289);
		float num3 = (float)Mathf.Clamp(aogangLevel, 0, 10) * EconomyRuntime.PortPercentPerLevel * 100f;
		GUI.Label(new Rect(val.x + 32f, val.y + 85f, num - 64f, 32f), "当前等级：" + aogangLevel + " / 10", _title);
		GUI.Label(new Rect(val.x + 32f, val.y + 132f, num - 64f, 32f), "澳港交易加成：+" + num3.ToString("0.#") + "%（每级 3%，10级封顶 30%）", _label);
		GUI.Label(new Rect(val.x + 32f, val.y + 174f, num - 64f, 90f), "十三行门派特性：买入价格 -30%，卖出价格 +30%。\n\nF8 打开血影楼悬赏榜；F9 打开暗网兑换。", _label);
		GUI.Label(new Rect(val.x + 32f, val.y + num2 - 56f, num - 64f, 28f), "澳港的等级来自十三行总坛中的实体建筑等级。", _small);
	}

	private static Color NanChuTierColor(int rare)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (rare >= 5)
		{
			return new Color(1f, 0.32f, 0.3f);
		}
		return (Color)(rare switch
		{
			4 => new Color(1f, 0.66f, 0.22f), 
			2 => new Color(0.34f, 0.72f, 1f), 
			1 => new Color(0.57f, 0.88f, 0.55f), 
			_ => new Color(0.78f, 0.8f, 0.8f), 
		});
	}

	private static string NanChuTierName(int rare)
	{
		if (rare < 5)
		{
			return rare switch
			{
				1 => "绿", 
				2 => "蓝", 
				4 => "顶级", 
				_ => "基础", 
			};
		}
		return "绝世";
	}

	private static string NanChuTypeName(int type)
	{
		return type switch
		{
			0 => "内功", 
			1 => "轻功", 
			2 => "绝技", 
			3 => "拳掌", 
			4 => "剑法", 
			5 => "刀法", 
			6 => "长兵", 
			7 => "奇门", 
			_ => "射术", 
		};
	}

	private static int NanChuBookPrice(int rare)
	{
		if (rare >= 5)
		{
			return 5000;
		}
		return rare switch
		{
			4 => 2000, 
			2 => 800, 
			1 => 300, 
			_ => 100, 
		};
	}

	private static void DrawAcademy()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Expected O, but got Unknown
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		float num = 1120f;
		float h = 800f;
		Rect val = Frame(num, h, "崖山书院 · 南境藏书阁（南楚百部功法）");
		int num2 = 0;
		try
		{
			WorldData val2 = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			if (val2 != null)
			{
				HeroData val3 = val2.Player();
				if (val3 != null && val3.itemListData != null)
				{
					num2 = val3.itemListData.money;
				}
			}
		}
		catch
		{
		}
		GUI.Label(new Rect(val.x + 28f, val.y + 68f, num - 380f, 28f), "随身银两：" + num2 + "      ·      点击地图上的崖山书院可再次打开本页", _label);
		GUI.Label(new Rect(val.x + num - 360f, val.y + 68f, 330f, 28f), "每部南楚秘籍均可买入背包后研读学习", _small);
		float num3 = val.y + 104f;
		float num4 = val.height - 148f;
		float num5 = num - 58f;
		float num6 = 35f;
		NanChuSkillData.Def[] defs = NanChuSkillData.Defs;
		int num7 = defs.Length;
		Rect val4 = new Rect(val.x + 22f, num3, num - 44f, num4);
		Rect val5 = default(Rect);
		val5 = new Rect(0f, 0f, num5, num6 * (float)(num7 + 1) + 6f);
		_academyScroll = GUI.BeginScrollView(val4, _academyScroll, val5);
		float[] array = new float[8] { 10f, 265f, 385f, 485f, 570f, 715f, 835f, 960f };
		string[] array2 = new string[8] { "秘籍名称", "品阶", "类别", "属性", "价格(银两)", "主要特效", "", "" };
		for (int i = 0; i < array2.Length; i++)
		{
			GUI.Label(new Rect(array[i], 2f, (float)(i switch
			{
				5 => 185, 
				0 => 250, 
				_ => 130, 
			}), 26f), array2[i], _header);
		}
		for (int j = 0; j < num7; j++)
		{
			NanChuSkillData.Def def = defs[j];
			float num8 = num6 * (float)(j + 1) + 4f;
			if (j % 2 == 0)
			{
				Box(new Rect(2f, num8 - 3f, num5 - 8f, num6 - 1f), new Color(1f, 1f, 1f, 0.1f), _rowTex);
			}
			Color textColor = NanChuTierColor(def.Rare);
			GUIStyle val6 = new GUIStyle(_label);
			val6.fontSize = 18;
			val6.normal.textColor = textColor;
			GUI.Label(new Rect(array[0], num8, 250f, 29f), def.Name, val6);
			GUI.Label(new Rect(array[1], num8, 110f, 29f), NanChuTierName(def.Rare), val6);
			GUI.Label(new Rect(array[2], num8, 95f, 29f), NanChuTypeName(def.Type), _label);
			GUI.Label(new Rect(array[3], num8, 80f, 29f), def.Element, val6);
			GUI.Label(new Rect(array[4], num8, 145f, 29f), NanChuBookPrice(def.Rare).ToString(), _label);
			GUI.Label(new Rect(array[5], num8, 185f, 29f), string.Join("·", NanChuSkillData.EffectsFor(def.Element, def.Rare)), _small);
			if (GUI.Button(new Rect(array[7], num8 - 1f, 108f, 29f), "购书", _button))
			{
				PushToast(NanChuRuntime.BuyBook(def.Id, NanChuBookPrice(def.Rare)));
			}
		}
		GUI.EndScrollView();
		GUI.Label(new Rect(val.x + 26f, val.y + val.height - 38f, num - 52f, 26f), "购得的秘籍进入主角背包，可照常研读、传授或收藏。", _small);
	}
}
