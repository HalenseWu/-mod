using System;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using Object = UnityEngine.Object;
using Random = System.Random;
using Type = System.Type;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
namespace DragonMapExpansion;

internal static class MapClickRuntime
{
	private static int _lastGroundFrame = -1;

	private static int _lastTargetFrame = -1;

	private static int _hitAreaId;

	private static string _hitAreaSignature;

	public static void NotifyGroundClick()
	{
		_lastGroundFrame = Time.frameCount;
	}

	public static void NotifyTargetClick()
	{
		_lastTargetFrame = Time.frameCount;
	}

	public static void PostfixGroundClick()
	{
		NotifyGroundClick();
	}

	public static void PrefixMapTargetClick()
	{
		NotifyTargetClick();
	}

	public static void EnsureHitArea(BigMapController bmc, GameObject bgGo, SpriteRenderer bgSr)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			BigMapSpriteController instance = BigMapSpriteController.Instance;
			GameObject val = (((Object)(object)instance != (Object)null) ? ((Component)instance).gameObject : bgGo);
			if ((Object)(object)val == (Object)null || (Object)(object)bgSr == (Object)null || (Object)(object)bgSr.sprite == (Object)null)
			{
				return;
			}
			Bounds bounds = bgSr.sprite.bounds;
			Il2CppArrayBase<BoxCollider> components = val.GetComponents<BoxCollider>();
			int num = components?.Length ?? 0;
			if (components != null)
			{
				for (int i = 0; i < components.Length; i++)
				{
					BoxCollider val2 = components[i];
					if (!((Object)(object)val2 == (Object)null))
					{
						MapLocalRect(bgSr, (Component)(object)val2, bounds, out var center, out var size);
						float z = val2.center.z;
						float z2 = val2.size.z;
						val2.center = new Vector3(center.x, center.y, z);
						val2.size = new Vector3(size.x, size.y, (Mathf.Abs(z2) > 0.0001f) ? z2 : 1f);
					}
				}
			}
			if (num == 0)
			{
				BoxCollider val3 = val.AddComponent<BoxCollider>();
				MapLocalRect(bgSr, (Component)(object)val3, bounds, out var center2, out var size2);
				val3.center = new Vector3(center2.x, center2.y, 0f);
				val3.size = new Vector3(size2.x, size2.y, 1f);
				num = 1;
			}
			int num2 = Mathf.Max(0, (val.GetComponents<Collider>()?.Length ?? 0) - num);
			int instanceID = ((Object)bmc).GetInstanceID();
			string text = num + "/" + num2;
			if (instanceID != _hitAreaId || text != _hitAreaSignature)
			{
				_hitAreaId = instanceID;
				_hitAreaSignature = text;
				MelonLogger.Msg("[DragonMapExpansion] ground-click hit area synced: host=" + ((Object)val).name + " boxes=" + num + " otherColliders=" + num2 + " sprite=" + bounds.size.x + "x" + bounds.size.y);
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] EnsureHitArea EX: " + ex.Message);
		}
	}

	private static void MapLocalRect(SpriteRenderer sr, Component col, Bounds sb, out Vector3 center, out Vector3 size)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)col != (Object)null && (Object)(object)col.transform == (Object)(object)((Component)sr).transform)
		{
			center = sb.center;
			size = sb.size;
			return;
		}
		Transform val = (((Object)(object)col != (Object)null) ? col.transform : ((Component)sr).transform);
		Vector3 val2 = ((Component)sr).transform.TransformPoint(sb.center);
		center = val.InverseTransformPoint(val2);
		Vector3 lossyScale = ((Component)sr).transform.lossyScale;
		Vector3 lossyScale2 = val.lossyScale;
		size = new Vector3((Mathf.Abs(lossyScale2.x) > 0.0001f) ? (sb.size.x * Mathf.Abs(lossyScale.x / lossyScale2.x)) : sb.size.x, (Mathf.Abs(lossyScale2.y) > 0.0001f) ? (sb.size.y * Mathf.Abs(lossyScale.y / lossyScale2.y)) : sb.size.y, sb.size.z);
	}

	public static void Tick(BigMapController bmc)
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!ExpansionGate.Active || !MapRuntime.MainMapExpanded || (Object)(object)bmc == (Object)null || !bmc.CanDrag())
			{
				return;
			}
			GameController instance = GameController.Instance;
			if ((Object)(object)instance == (Object)null || instance.worldData == null || instance.HaveSpeUI(true) || MapOverlayUI.CurrentMode != 0 || !Input.GetMouseButtonDown(0))
			{
				return;
			}
			int frameCount = Time.frameCount;
			if (_lastGroundFrame == frameCount || _lastTargetFrame == frameCount)
			{
				return;
			}
			BigMapSpriteController instance2 = BigMapSpriteController.Instance;
			GameObject bigmapSprite = bmc.bigmapSprite;
			SpriteRenderer val = (((Object)(object)bigmapSprite == (Object)null) ? null : bigmapSprite.GetComponent<SpriteRenderer>());
			Camera main = Camera.main;
			if (!((Object)(object)instance2 == (Object)null) && !((Object)(object)val == (Object)null) && !((Object)(object)val.sprite == (Object)null) && !((Object)(object)main == (Object)null) && bigmapSprite.activeInHierarchy && ((Renderer)val).enabled)
			{
				Vector3 val2 = main.ScreenToWorldPoint(Input.mousePosition);
				val2.z = bigmapSprite.transform.position.z;
				Vector3 val3 = bigmapSprite.transform.InverseTransformPoint(val2);
				Bounds bounds = val.sprite.bounds;
				float x = val3.x;
				float y = val3.y;
				Bounds bounds2 = val.sprite.bounds;
				if (bounds.Contains(new Vector3(x, y, bounds2.center.z)) && !PointerOverInteractiveUi(bigmapSprite))
				{
					instance2.OnClick();
				}
			}
		}
		catch (Exception ex)
		{
			if (_lastGroundFrame != -999)
			{
				_lastGroundFrame = -999;
				MelonLogger.Warning("[DragonMapExpansion] ground click EX: " + ex.Message);
			}
		}
	}

	private static bool PointerOverInteractiveUi(GameObject ground)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			EventSystem current = EventSystem.current;
			if ((Object)(object)current == (Object)null)
			{
				return false;
			}
			PointerEventData val = new PointerEventData(current);
			val.position = (Vector2)Input.mousePosition;
			List<RaycastResult> val2 = new List<RaycastResult>();
			current.RaycastAll(val, val2);
			for (int i = 0; i < val2.Count; i++)
			{
				GameObject gameObject = val2[i].gameObject;
				if ((Object)(object)gameObject == (Object)null)
				{
					continue;
				}
				Transform val3 = gameObject.transform;
				while ((Object)(object)val3 != (Object)null)
				{
					if ((Object)(object)((Component)val3).gameObject == (Object)(object)ground || (Object)(object)((Component)val3).GetComponent<BigMapSpriteController>() != (Object)null)
					{
						return false;
					}
					if (IsMapTarget(((Component)val3).gameObject))
					{
						return true;
					}
					if ((Object)(object)((Component)val3).GetComponent<Selectable>() != (Object)null)
					{
						return true;
					}
					val3 = val3.parent;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool IsMapTarget(GameObject go)
	{
		if (!((Object)(object)go.GetComponent<AreaIconController>() != (Object)null) && !((Object)(object)go.GetComponent<InnIconController>() != (Object)null) && !((Object)(object)go.GetComponent<ResourcePointController>() != (Object)null) && !((Object)(object)go.GetComponent<BigmapNpcController>() != (Object)null))
		{
			return (Object)(object)go.GetComponent<BigMapRandomEventController>() != (Object)null;
		}
		return true;
	}

	public static void Reset()
	{
		_lastGroundFrame = -1;
		_lastTargetFrame = -1;
		_hitAreaId = 0;
		_hitAreaSignature = null;
	}
}
