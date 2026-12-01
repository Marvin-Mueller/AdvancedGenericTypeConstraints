namespace AdvancedGenericTypeConstraints;

/// <summary>
/// Requires a <see cref="Type"/> parameter value to represent a value type.
/// </summary>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class MustBeValueTypeAttribute : Attribute;
