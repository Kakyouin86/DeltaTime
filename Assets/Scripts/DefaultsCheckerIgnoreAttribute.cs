using System;

/// <summary>
/// Serialized fields (or whole MonoBehaviour types) marked with this are skipped by
/// SceneDefaultsCheckerRuntime (runtime-tuned values, view presets, Opening scale bake, etc.).
/// </summary>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Class)]
public sealed class DefaultsCheckerIgnoreAttribute : Attribute
{
}
