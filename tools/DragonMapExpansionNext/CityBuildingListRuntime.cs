using System;
using Il2Cpp;
using MelonLoader;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DragonMapExpansion;

internal static class CityBuildingListRuntime
{
	private static float _next;

	private static bool _warned;

	public static void Tick()
	{
		float now = Time.unscaledTime;
		if (now < _next)
		{
			return;
		}
		_next = now + 0.3f;
		try
		{
			AreaController ac = AreaController.Instance;
			if ((Object)(object)ac == (Object)null || ac.areaData == null || ac.areaData.areaID != 117 || ac.buildingQuickButtonPanel == null)
			{
				return;
			}
			Transform grid = ac.buildingQuickButtonPanel.transform.Find("BuildQuickButtonGrid");
			if (grid == null || grid.childCount <= 25)
			{
				return;
			}
			System.Collections.Generic.List<BuildQuickButtonController> list = new System.Collections.Generic.List<BuildQuickButtonController>();
			System.Collections.Generic.List<BuildQuickButtonController> list2 = new System.Collections.Generic.List<BuildQuickButtonController>();
			System.Collections.Generic.List<BuildQuickButtonController> list3 = new System.Collections.Generic.List<BuildQuickButtonController>();
			for (int i = 0; i < grid.childCount; i++)
			{
				Transform child = grid.GetChild(i);
				if (child == null)
				{
					continue;
				}
				BuildQuickButtonController comp = child.GetComponent<BuildQuickButtonController>();
				if ((Object)(object)comp == (Object)null)
				{
					continue;
				}
				if (comp.targetBuildingData == null)
				{
					if (child.name == "9999" || comp.gameObject.name.StartsWith("9999"))
					{
						list3.Add(comp);
					}
					continue;
				}
				int buildingID = comp.targetBuildingData.buildingID;
				if (buildingID < 0)
				{
					list3.Add(comp);
				}
				else if (buildingID <= 9)
				{
					list.Add(comp);
				}
				else
				{
					list2.Add(comp);
				}
			}
			if (list.Count == 0 || list2.Count == 0)
			{
				return;
			}
			Transform transform = list[0].transform;
			float num = transform.localPosition.x;
			float num2 = transform.localPosition.y;
			float num3 = 34f;
			if (list.Count > 1)
			{
				float num4 = Mathf.Abs(list[0].transform.localPosition.y - list[1].transform.localPosition.y);
				if (num4 > 1f && num4 < 120f)
				{
					num3 = num4;
				}
			}
			RectTransform component = list[0].GetComponent<RectTransform>();
			Canvas component2 = grid.GetComponentInParent<Canvas>();
			float num5 = 1f;
			Camera cam = null;
			if ((Object)(object)component2 != (Object)null)
			{
				num5 = component2.scaleFactor;
				if ((int)component2.renderMode != 0)
				{
					cam = component2.worldCamera;
				}
			}
			if (num5 <= 0.001f)
			{
				num5 = 1f;
			}
			float num6 = 0f;
			if ((Object)(object)component != (Object)null)
			{
				Vector2 val = RectTransformUtility.WorldToScreenPoint(cam, component.position);
				float num7 = (float)Screen.width * 0.9f;
				num6 = (num7 - val.x) / num5;
			}
			if (Mathf.Abs(num6) < 1f)
			{
				num6 = Mathf.Max(300f, (float)Screen.width * 0.5f);
			}
			float num8 = Mathf.Max(0.06f * (float)Screen.width / num5, 120f);
			int count = list.Count;
			for (int j = 0; j < count; j++)
			{
				Vector3 localPosition = list[j].transform.localPosition;
				list[j].transform.localPosition = new Vector3(num, num2 - (float)j * num3, localPosition.z);
			}
			int count2 = list3.Count;
			for (int k = 0; k < count2; k++)
			{
				Vector3 localPosition2 = list3[k].transform.localPosition;
				list3[k].transform.localPosition = new Vector3(num, num2 - (float)(count + k) * num3, localPosition2.z);
			}
			int num9 = 24;
			int count3 = list2.Count;
			for (int l = 0; l < count3; l++)
			{
				int num10 = l / num9;
				int num11 = l % num9;
				if (num10 >= 3)
				{
					break;
				}
				Vector3 localPosition3 = list2[l].transform.localPosition;
				list2[l].transform.localPosition = new Vector3(num + num6 - (float)num10 * num8, num2 - (float)num11 * num3, localPosition3.z);
			}
		}
		catch (Exception ex)
		{
			if (!_warned)
			{
				_warned = true;
				MelonLogger.Warning("[DragonMapExpansion] 郢都建筑分栏排版 EX: " + ex.Message);
			}
		}
	}
}
