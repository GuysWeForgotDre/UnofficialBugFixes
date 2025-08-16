#if Il2Cpp
using Il2CppScheduleOne.Employees;
using Il2CppScheduleOne.Property;
#elif Mono
using ScheduleOne.Employees;
using ScheduleOne.Property;
#endif
using HarmonyLib;
using MelonLoader;
using UnityEngine;

namespace UnofficialBugFixes
{
    public class Core : MelonMod
    {
        public const string ModName = "Unofficial Bug Fixes";
        public const string Version = "1.0.0";
        public const string ModDesc = "Various bug fixes for Schedule I";
        public static Vector3 Idle = new Vector3(177.62f, -0.09f, -11.00f);

        private static bool Initialized = false;
        private static MelonPreferences_Category PrefsCategory;
        private static MelonPreferences_Entry<float> PrefsMoveDistance;
        private static MelonPreferences_Entry<float> PrefsSafeDistance;

        public override void OnLateInitializeMelon()
        {
            if (!Initialized)
            {
                PrefsCategory = MelonPreferences.CreateCategory(ModName.Replace(" ", ""), ModName);
                PrefsMoveDistance = PrefsCategory.CreateEntry("1.MoveDistance", default_value: 5.0f, "How far to move barn employees from original spot [default 5.0]");
                PrefsSafeDistance = PrefsCategory.CreateEntry("2.SafeDistance", default_value: 3.0f, "Min distance from Loading Bay midpoint required to move [3.0]");
                Initialized = true;
            }
        }

        public static float GetMove() => PrefsMoveDistance.Value;
        public static float GetSafe() => PrefsSafeDistance.Value;
    }

    [HarmonyPatch(typeof(Employee), "AssignProperty")]
    public class EmployeeAssignPropertyPatch
    {
        static void Postfix(Employee __instance, Property prop)
        {
            if (prop is null || !prop.PropertyName.ToLower().Contains("barn")) return;
            Vector3 v = __instance.WaitOutside.IdlePoint?.position ?? Vector3.zero;

            if (prop.LoadingDocks?.Length > 1) 
                Core.Idle = Vector3.Lerp(prop.LoadingDocks[0].transform.position, prop.LoadingDocks[1].transform.position, 0.50f);
            MelonLogger.Msg($"{__instance.fullName} at {v} distance {Vector3.Distance(v, Core.Idle)}");
            if (v == Vector3.zero || Vector3.Distance(v, Core.Idle) < Core.GetSafe()) return;

            __instance.WaitOutside.IdlePoint.position = new Vector3(v.x, v.y, v.z - Core.GetMove());
            __instance.Movement.Warp(__instance.WaitOutside.IdlePoint);
        }
    }
}