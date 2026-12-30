using System;
using System.IO;
using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

using Object = UnityEngine.Object;
using Random = System.Random;
using Type = System.Type;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
namespace DragonMapExpansion;

internal static class FactionIcons
{
	private static Sprite _coin;

	private static Sprite _dagger;

	private static Sprite _phoenix;

	private static Texture2D _coinTex;

	private static Texture2D _daggerTex;

	private static Texture2D _phoenixTex;

	private static byte[] _coinPng;

	private static byte[] _daggerPng;

	private static byte[] _phoenixPng;

	private static GameObject _keeper;

	public static void Init()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		try
		{
			_keeper = new GameObject("DragonMapExpansion_FactionIconKeeper");
			Object.DontDestroyOnLoad((Object)(object)_keeper);
			((Object)_keeper).hideFlags = (HideFlags)61;
			_coinPng = ReadRes("DragonMapExpansion.Assets.faction_13hang_coin.png");
			_daggerPng = ReadRes("DragonMapExpansion.Assets.faction_xueying_dagger.png");
			_phoenixPng = ReadRes("DragonMapExpansion.Assets.faction_nanchu_phoenix.png");
			Reload();
			MelonLogger.Msg("[DragonMapExpansion] faction emblems: 十三行=" + (((Object)(object)_coin != (Object)null) ? "铜钱" : "missing") + " 血影楼=" + (((Object)(object)_dagger != (Object)null) ? "滴血匕首" : "missing") + " 南楚=" + (((Object)(object)_phoenix != (Object)null) ? "火凤" : "missing"));
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] FactionIcons.Init EX: " + ex.Message);
		}
	}

	private static byte[] ReadRes(string resource)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		byte[] array = null;
		using (Stream stream = executingAssembly.GetManifestResourceStream(resource))
		{
			if (stream == null)
			{
				return null;
			}
			array = new byte[stream.Length];
			int num;
			for (int i = 0; i < array.Length; i += num)
			{
				num = stream.Read(array, i, array.Length - i);
				if (num <= 0)
				{
					break;
				}
			}
		}
		return array;
	}

	private static void Reload()
	{
		if ((Object)(object)_coin == (Object)null || (Object)(object)_coinTex == (Object)null)
		{
			_coin = Load(_coinPng, "faction_13hang_coin");
			_coinTex = (((Object)(object)_coin == (Object)null) ? null : _coin.texture);
		}
		if ((Object)(object)_dagger == (Object)null || (Object)(object)_daggerTex == (Object)null)
		{
			_dagger = Load(_daggerPng, "faction_xueying_dagger");
			_daggerTex = (((Object)(object)_dagger == (Object)null) ? null : _dagger.texture);
		}
		if ((Object)(object)_phoenix == (Object)null || (Object)(object)_phoenixTex == (Object)null)
		{
			_phoenix = Load(_phoenixPng, "faction_nanchu_phoenix");
			_phoenixTex = (((Object)(object)_phoenix == (Object)null) ? null : _phoenix.texture);
		}
	}

	private static Sprite Load(byte[] png, string name)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (png == null)
		{
			return null;
		}
		Texture2D val = new Texture2D(2, 2, (TextureFormat)4, false);
		((Object)val).name = "DragonFaction_" + name;
		((Object)val).hideFlags = (HideFlags)61;
		((Texture)val).wrapMode = (TextureWrapMode)1;
		((Texture)val).filterMode = (FilterMode)1;
			if (!ImageConversion.LoadImage(val, png, false))
		{
			return null;
		}
		val.Apply(false, false);
		Sprite obj = Sprite.Create(val, new Rect(0f, 0f, (float)((Texture)val).width, (float)((Texture)val).height), new Vector2(0.5f, 0.5f), 100f, 0u, (SpriteMeshType)0);
		((Object)obj).name = "DragonFaction_" + name + "_Sprite";
		((Object)obj).hideFlags = (HideFlags)61;
		return obj;
	}

	public static Sprite ForForce(int forceId)
	{
		if ((forceId == 31289 || forceId == 31290 || forceId == 31291) && ((Object)(object)_coin == (Object)null || (Object)(object)_dagger == (Object)null || (Object)(object)_phoenix == (Object)null))
		{
			Reload();
		}
		return (Sprite)(forceId switch
		{
			31289 => _coin, 
			31290 => _dagger, 
			31291 => _phoenix, 
			_ => null, 
		});
	}
}
