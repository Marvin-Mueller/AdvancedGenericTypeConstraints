namespace AdvancedGenericTypeConstraints;

/// <summary>
/// Forbids a generic type argument name from matching a configured prefix and/or suffix.
/// </summary>
/// <param name="prefix">An optional forbidden type name prefix.</param>
/// <param name="suffix">An optional forbidden type name suffix.</param>
[AttributeUsage(AttributeTargets.GenericParameter, AllowMultiple = true)]
public sealed class MustNotMatchTypeNameAttribute(string prefix = "", string suffix = "") : Attribute
{
    /// <summary>
    /// Gets the forbidden type name prefix.
    /// </summary>
    public string Prefix { get; } = prefix;

    /// <summary>
    /// Gets the forbidden type name suffix.
    /// </summary>
    public string Suffix { get; } = suffix;
}
