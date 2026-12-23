using HarmonyLib;
using System;
using System.Reflection;
using Tweaks55.Util;
using UnityEngine;

namespace Tweaks55.HarmonyPatches {
	[HarmonyPatch]
	static class BurnMark {
		[HarmonyPriority(int.MaxValue)]
		static bool Prefix(MonoBehaviour __instance) {
			if(!Config.Instance.disableBurnMarks)
				return true;

			__instance.enabled = false;
			return false;
		}

		static MethodBase TargetMethod() => AccessTools.DeclaredMethod(typeof(SaberBurnMarkArea), "LateUpdate", Type.EmptyTypes);
		static Exception Cleanup(Exception ex) => Plugin.PatchFailed(ex);
	}
}
