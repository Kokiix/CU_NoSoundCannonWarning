using UnityEngine;

namespace NoSoundCannonWarning;

public class KokiDebug : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            UnityEngine.Debug.LogError("patching");
            NoSoundCannonWarningPlugin.Harmony.PatchAll();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            UnityEngine.Debug.LogError("unpatching");
            NoSoundCannonWarningPlugin.Harmony.UnpatchSelf();
        }
    }
}