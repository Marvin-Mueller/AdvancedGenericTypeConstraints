namespace AdvancedGenericTypeConstraints;

/// <summary>
/// Forbids a generic type argument from being annotated with a specific attribute.
/// </summary>
/// <param name="attributeType">The attribute type that must not be applied to the supplied type argument.</param>
[AttributeUsage(AttributeTargets.GenericParameter, AllowMultiple = true)]
public sealed class MustNotHaveAttributeAttribute(Type attributeType) : Attribute
{
    /// <summary>
    /// Gets the forbidden attribute type.
    /// </summary>
    public Type AttributeType { get; } = ValidateAttributeType(attributeType);

    private static Type ValidateAttributeType(Type attributeType)
    {
        if (attributeType is null)
            throw new ArgumentNullException(nameof(attributeType));

        if (!typeof(Attribute).IsAssignableFrom(attributeType))
            throw new ArgumentException("The supplied type must derive from System.Attribute.",
                nameof(attributeType));

        return attributeType;
    }
}
