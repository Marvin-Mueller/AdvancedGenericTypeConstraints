using Microsoft.CodeAnalysis;

namespace AdvancedGenericTypeConstraints.Analyzers;

internal readonly struct ConstraintAttributeSymbols(
    INamedTypeSymbol? mustImplementAttribute,
    INamedTypeSymbol? mustNotImplementAttribute,
    INamedTypeSymbol? mustHaveAttribute,
    INamedTypeSymbol? mustMatchAssemblyNameOfAttribute,
    INamedTypeSymbol? mustMatchTypeNameAttribute,
    INamedTypeSymbol? mustBeOpenGenericTypeAttribute,
    INamedTypeSymbol? mustBeReferenceTypeAttribute,
    INamedTypeSymbol? mustBeAssignableToAttribute,
    INamedTypeSymbol? mustNotHaveAttribute,
    INamedTypeSymbol? mustNotMatchAssemblyNameOfAttribute,
    INamedTypeSymbol? mustNotMatchTypeNameAttribute,
    INamedTypeSymbol? mustNotBeAssignableToAttribute,
    INamedTypeSymbol? mustBeValueTypeAttribute)
{
    public INamedTypeSymbol? MustImplementAttribute { get; } = mustImplementAttribute;

    public INamedTypeSymbol? MustNotImplementAttribute { get; } = mustNotImplementAttribute;

    public INamedTypeSymbol? MustHaveAttribute { get; } = mustHaveAttribute;

    public INamedTypeSymbol? MustMatchAssemblyNameOfAttribute { get; } = mustMatchAssemblyNameOfAttribute;

    public INamedTypeSymbol? MustMatchTypeNameAttribute { get; } = mustMatchTypeNameAttribute;

    public INamedTypeSymbol? MustBeOpenGenericTypeAttribute { get; } = mustBeOpenGenericTypeAttribute;

    public INamedTypeSymbol? MustBeReferenceTypeAttribute { get; } = mustBeReferenceTypeAttribute;

    public INamedTypeSymbol? MustBeAssignableToAttribute { get; } = mustBeAssignableToAttribute;

    public INamedTypeSymbol? MustNotHaveAttribute { get; } = mustNotHaveAttribute;

    public INamedTypeSymbol? MustNotMatchAssemblyNameOfAttribute { get; } = mustNotMatchAssemblyNameOfAttribute;

    public INamedTypeSymbol? MustNotMatchTypeNameAttribute { get; } = mustNotMatchTypeNameAttribute;

    public INamedTypeSymbol? MustNotBeAssignableToAttribute { get; } = mustNotBeAssignableToAttribute;

    public INamedTypeSymbol? MustBeValueTypeAttribute { get; } = mustBeValueTypeAttribute;

    public bool HasAny =>
        MustImplementAttribute is not null ||
        MustNotImplementAttribute is not null ||
        MustHaveAttribute is not null ||
        MustMatchAssemblyNameOfAttribute is not null ||
        MustMatchTypeNameAttribute is not null ||
        MustBeOpenGenericTypeAttribute is not null ||
        MustBeReferenceTypeAttribute is not null ||
        MustBeAssignableToAttribute is not null ||
        MustNotHaveAttribute is not null ||
        MustNotMatchAssemblyNameOfAttribute is not null ||
        MustNotMatchTypeNameAttribute is not null ||
        MustNotBeAssignableToAttribute is not null ||
        MustBeValueTypeAttribute is not null;

    public static ConstraintAttributeSymbols Create(Compilation compilation) =>
        new(
            compilation.GetTypeByMetadataName("AdvancedGenericTypeConstraints.MustImplementOpenGenericAttribute"),
            compilation.GetTypeByMetadataName("AdvancedGenericTypeConstraints.MustNotImplementOpenGenericAttribute"),
            compilation.GetTypeByMetadataName("AdvancedGenericTypeConstraints.MustHaveAttributeAttribute"),
            compilation.GetTypeByMetadataName("AdvancedGenericTypeConstraints.MustMatchAssemblyNameOfAttribute"),
            compilation.GetTypeByMetadataName("AdvancedGenericTypeConstraints.MustMatchTypeNameAttribute"),
            compilation.GetTypeByMetadataName("AdvancedGenericTypeConstraints.MustBeOpenGenericTypeAttribute"),
            compilation.GetTypeByMetadataName("AdvancedGenericTypeConstraints.MustBeReferenceTypeAttribute"),
            compilation.GetTypeByMetadataName("AdvancedGenericTypeConstraints.MustBeAssignableToAttribute"),
            compilation.GetTypeByMetadataName("AdvancedGenericTypeConstraints.MustNotHaveAttributeAttribute"),
            compilation.GetTypeByMetadataName("AdvancedGenericTypeConstraints.MustNotMatchAssemblyNameOfAttribute"),
            compilation.GetTypeByMetadataName("AdvancedGenericTypeConstraints.MustNotMatchTypeNameAttribute"),
            compilation.GetTypeByMetadataName("AdvancedGenericTypeConstraints.MustNotBeAssignableToAttribute"),
            compilation.GetTypeByMetadataName("AdvancedGenericTypeConstraints.MustBeValueTypeAttribute"));
}
