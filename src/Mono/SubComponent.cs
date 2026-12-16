using UnityEngine;

namespace UnityCheatTemplate.Mono;

/// <summary>
/// Base class for components that attach to another component on the same
/// <see cref="GameObject"/> and are tracked in a shared lookup.
/// </summary>
internal abstract class SubComponent : MonoBehaviour
{
}

/// <summary>
/// A <see cref="SubComponent"/> that is uniquely associated with a single host
/// component of type <typeparamref name="TC"/> and tracked per host.
/// </summary>
/// <typeparam name="T">The concrete sub-component type.</typeparam>
/// <typeparam name="TC">The host component type this sub-component attaches to.</typeparam>
internal abstract class SubComponent<T, TC> : SubComponent
    where T : SubComponent
    where TC : Component
{
    /// <summary>
    /// Gets all currently tracked instances of <typeparamref name="T"/>.
    /// </summary>
    internal static IEnumerable<T> AllComponents => lookup.Values.AsEnumerable();

    /// <summary>
    /// Maps each host component to its associated <typeparamref name="T"/> instance.
    /// </summary>
    private static readonly Dictionary<TC?, T> lookup = [];

    /// <summary>
    /// The host component this sub-component is attached to.
    /// </summary>
    internal TC Base = null!;

    /// <summary>
    /// Returns the existing <typeparamref name="T"/> for <paramref name="baseComp"/>,
    /// creating and attaching one if none exists yet.
    /// </summary>
    /// <param name="baseComp">The host component to attach to.</param>
    /// <returns>The sub-component associated with <paramref name="baseComp"/>.</returns>
    internal static T AddComponent(TC baseComp)
    {
        if (!lookup.TryGetValue(baseComp, out var sub))
        {
            lookup[baseComp] = sub = baseComp.gameObject.AddComponent<T>();
        }

        return sub;
    }

    /// <summary>
    /// Drops the tracking entry when <see cref="Base"/> is unset, then invokes <see cref="OnUpdate"/>.
    /// </summary>
    private void Update()
    {
        if (Base == null)
        {
            lookup.Remove(Base);
        }

        OnUpdate();
    }

    /// <summary>
    /// Called every frame from <see cref="Update"/>.
    /// </summary>
    protected virtual void OnUpdate() { }

    /// <summary>
    /// Removes the tracking entry and invokes <see cref="OnDestroyed"/>.
    /// </summary>
    private void OnDestroy()
    {
        lookup.Remove(Base);
        OnDestroyed();
    }

    /// <summary>
    /// Called when this sub-component is destroyed.
    /// </summary>
    protected virtual void OnDestroyed() { }
}