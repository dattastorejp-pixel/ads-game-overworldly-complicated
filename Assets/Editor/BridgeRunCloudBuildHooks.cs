#if UNITY_EDITOR
using System;
using UnityEngine;

namespace Overworldly.EditorTools
{
    /// <summary>
    /// Unity Build Automation pre-export hook. Generates the prototype content
    /// after Editor compilation and fails the cloud build if scene validation fails.
    /// Configure this exact method name in the Android target's Advanced Settings:
    /// Overworldly.EditorTools.BridgeRunCloudBuildHooks.PreExport
    /// </summary>
    public static class BridgeRunCloudBuildHooks
    {
        public static void PreExport()
        {
            BridgeRunPrototypeBuilder.BuildForAutomation();

            if (!BridgeRunPrototypeValidator.ValidateForCI())
                throw new InvalidOperationException(
                    "Bridge Run prototype validation failed. See the Unity Build Automation log.");

            Debug.Log("Bridge Run prototype generation and validation completed for Unity Build Automation.");
        }
    }
}
#endif
