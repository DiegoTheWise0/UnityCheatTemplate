using UnityCheatTemplate.Enums;
using UnityCheatTemplate.Interfaces;
using UnityEngine;

namespace UnityCheatTemplate.Modules.Cheats;

/// <summary>
/// Targets the object closest to the crosshair while the trigger key is active.
/// </summary>
internal sealed class TriggerCheat : ISingleton
{
    private const float DefaultMaxAngle = 1.2f;
    private const float MinMaxAngle = 0.5f;

    private static readonly CustomInput TriggerInput = new(VKey.MButton);

    private static MonoBehaviour? triggerObject;

    /// <summary>
    /// Returns the candidate components. Return a cached array here; don't search the scene on every call.
    /// </summary>
    private static MonoBehaviour[] GetMonoBehaviours()
    {
        return [];
    }

    internal void Update()
    {
        triggerObject = null;

        if (!TriggerInput.IsKeyDown) return;

        var monos = GetMonoBehaviours();
        if (monos.Length == 0) return;

        var camera = Camera.main;
        if (camera == null) return;

        triggerObject = FindTarget(monos, camera.transform);
        if (triggerObject != null) Trigger(triggerObject);
    }

    private static MonoBehaviour? FindTarget(MonoBehaviour[] monos, Transform view)
    {
        Vector3 origin = view.position;
        Vector3 forward = view.forward;

        float closestAngle = float.MaxValue;
        MonoBehaviour? closest = null;

        foreach (var mono in monos)
        {
            if (mono == null) continue;

            GetTargetInfo(mono, out Vector3 position, out float maxAngle);

            float angle = Vector3.Angle(forward, position - origin);
            if (angle >= closestAngle || angle >= Mathf.Max(maxAngle, MinMaxAngle)) continue;

            closestAngle = angle;
            closest = mono;
        }

        return closest;
    }

    private static void GetTargetInfo(MonoBehaviour mono, out Vector3 position, out float maxAngle)
    {
        // Add per component logic here.
        position = mono.transform.position;
        maxAngle = DefaultMaxAngle;
    }

    private static void Trigger(MonoBehaviour target)
    {
        // Add the interaction here.
    }

    /// <summary>
    /// Widens the angle tolerance for heavier and faster objects (up to 3x the default).
    /// </summary>
    private static float GetRigidbodyAngle(Rigidbody rb)
    {
        float massFactor = Mathf.Clamp(rb.mass, 0.1f, 10f) / 10f;
#pragma warning disable CS0618 // Type or member is obsolete
        float velocityFactor = Mathf.Min(rb.velocity.magnitude, 10f) / 10f;
#pragma warning restore CS0618
        return DefaultMaxAngle * (1f + massFactor + velocityFactor);
    }
}