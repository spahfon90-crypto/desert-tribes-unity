using UnityEditor;
using UnityEngine;

namespace DesertTribes.Editor
{
    /// <summary>
    /// قبائل الصحراء — إعداد: عوض شامي — صاحب الفكرة
    /// Applies the official product name and Android defaults when the
    /// project is first opened, so the installed app is named correctly.
    /// </summary>
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        static ProjectSetup()
        {
            if (PlayerSettings.productName != "قبائل الصحراء")
            {
                PlayerSettings.companyName = "عوض شامي";
                PlayerSettings.productName = "قبائل الصحراء";
                PlayerSettings.SetApplicationIdentifier(
                    BuildTargetGroup.Android, "com.awad.deserttribes");
                PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
                PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
                PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
                Debug.Log("قبائل الصحراء: تم ضبط اسم التطبيق وإعدادات أندرويد الأساسية.");
            }
        }

        [MenuItem("قبائل الصحراء/ضبط إعدادات المشروع")]
        public static void ApplySettings()
        {
            PlayerSettings.companyName = "عوض شامي";
            PlayerSettings.productName = "قبائل الصحراء";
            PlayerSettings.SetApplicationIdentifier(
                BuildTargetGroup.Android, "com.awad.deserttribes");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            AssetDatabase.SaveAssets();
            Debug.Log("قبائل الصحراء: تم ضبط الإعدادات.");
        }
    }
}
