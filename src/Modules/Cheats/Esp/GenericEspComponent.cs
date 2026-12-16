using UnityCheatTemplate.Data;
using UnityCheatTemplate.Mono;
using UnityEngine;

namespace UnityCheatTemplate.Modules.Cheats.Esp;

internal sealed class GenericEspComponent : EspComponent<MonoBehaviour>
{
    internal override void RenderEsp(MonoBehaviour comp)
    {
        if (!Singleton<DataManager>.Instance.SettingsFile.b_Esp)
            return;

        RenderEspElement(comp.gameObject.transform.position, new(1f, 1f), "",
            Color.white, Singleton<DataManager>.Instance.SettingsFile.f_EspRange, Singleton<DataManager>.Instance.SettingsFile.b_Tracer);
    }
}
