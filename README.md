# AdvancedGenericTypeConstraints

[![NuGet](https://img.shields.io/nuget/v/AdvancedGenericTypeConstraints.Analyzers)](https://www.nuget.org/packages/AdvancedGenericTypeConstraints.Analyzers/)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![GitHub Build](https://github.com/MarvinMuellerGER/AdvancedGenericTypeConstraints/actions/workflows/publish.yml/badge.svg)](https://github.com/MarvinMuellerGER/AdvancedGenericTypeConstraints/actions/workflows/publish.yml)

AdvancedGenericTypeConstraints enables compile-time-like validation for generic type rules in C# by combining lightweight
attributes with a Roslyn analyzer.

## Why this exists

Native C# generic constraints cannot express rules like:

- the supplied type must implement `IHandleMessages<T>` for some `T`
- the supplied type must carry a specific attribute
- one generic type argument must come from an assembly whose name is derived from another type argument's assembly

This project closes that gap with:

- a small abstractions package that exposes declarative attributes
- a Roslyn analyzer package that validates supplied type arguments at compile time

## Packages

Install both packages in the consuming project:

```xml
<ItemGroup>
  <PackageReference Include="AdvancedGenericTypeConstraints.Abstractions" Version="0.5.0" />
  <PackageReference Include="AdvancedGenericTypeConstraints.Analyzers" Version="0.5.0" PrivateAssets="all" />
</ItemGroup>
```

## Example

```csharp
using AdvancedGenericTypeConstraints;

[AttributeUsage(AttributeTargets.Class)]
public sealed class ServiceAttribute : Attribute;

public interface IHandleMessages<TMessage>;

public interface IFeatureRegistry
{
    void RegisterMessageHandler<
        [MustImplementOpenGeneric(typeof(IHandleMessages<>))]
        [MustHaveAttribute(typeof(ServiceAttribute))]
        TMessageHandler>();

    void RegisterServiceContract<
        [MustMatchAssemblyNameOf(nameof(TImplementation), suffix: ".Contracts")]
        TService,
        TImplementation>();
}
```

## Available checks

The current API supports:

- `MustImplementOpenGenericAttribute`
- `MustImplementOpenGenericAttribute(Type openGenericType, bool exactlyOne)`
- `MustNotImplementOpenGenericAttribute`
- `MustHaveAttributeAttribute`
- `MustNotHaveAttributeAttribute`
- `MustMatchAssemblyNameOfAttribute`
- `MustNotMatchAssemblyNameOfAttribute`
- `MustMatchTypeNameAttribute`
- `MustNotMatchTypeNameAttribute`
- `MustBeOpenGenericTypeAttribute`
- `MustBeReferenceTypeAttribute`
- `MustBeValueTypeAttribute`
- `MustBeAssignableToAttribute`
- `MustNotBeAssignableToAttribute`

## Diagnostic IDs

The analyzer currently emits these diagnostics:

- `AGTC001`: required open generic type is missing
- `AGTC002`: forbidden open generic type is present
- `AGTC003`: required open generic type is not matched exactly once
- `AGTC004`: invalid `MustImplementOpenGeneric` configuration on a generic parameter
- `AGTC005`: required attribute is missing
- `AGTC006`: assembly naming rule between two related types is violated
- `AGTC007`: `MustMatchAssemblyNameOf` references an invalid related parameter
- `AGTC008`: a `Type` argument is not an open generic type definition
- `AGTC009`: a `Type` argument is not a reference type
- `AGTC010`: a `Type` argument is not assignable to another related `Type` argument
- `AGTC011`: `MustBeAssignableTo` references an invalid related parameter
- `AGTC012`: a generic `Type` argument name does not match the configured prefix/suffix
- `AGTC013`: `MustMatchTypeName` is configured without prefix and suffix
- `AGTC014`: assembly naming rule forbidden by `MustNotMatchAssemblyNameOf` is matched
- `AGTC015`: `MustNotMatchAssemblyNameOf` references an invalid related parameter
- `AGTC016`: a forbidden attribute is present
- `AGTC017`: a generic `Type` argument name matches the forbidden prefix/suffix
- `AGTC018`: `MustNotMatchTypeName` is configured without prefix and suffix
- `AGTC019`: a `Type` argument is assignable to another related `Type` argument it must not be assignable to
- `AGTC020`: `MustNotBeAssignableTo` references an invalid related parameter
- `AGTC021`: a `Type` argument is not a value type

## Matching semantics

The analyzer validates both concrete type arguments and forwarded generic type parameters.

### Open generic checks

The analyzer compares open generic type definitions, not closed constructed types.

A type counts as a match when the configured open generic type definition appears on:

- the concrete type argument itself
- any base type in its inheritance chain
- any implemented interface

If a generic method or type forwards one of its own type parameters into another constrained generic API, the
forwarded type parameter also counts as a match when it already declares an equivalent or stricter
`MustImplementOpenGenericAttribute` constraint.

### Attribute checks

`MustHaveAttributeAttribute` checks whether the supplied type argument is directly annotated with the configured
attribute type. Derived attributes also satisfy the rule.

Forwarded generic type parameters are also accepted when they already declare the same
`MustHaveAttributeAttribute` constraint.

`MustNotHaveAttributeAttribute` is the counterpart: the supplied type argument must not be annotated with the
configured attribute, and derived attributes are forbidden as well.

Forwarded generic type parameters must declare the same `MustNotHaveAttributeAttribute` constraint (or one for a base
attribute type), because a type parameter's attributes say nothing about the type that is finally supplied.

### Type name checks

`MustMatchTypeNameAttribute` checks generic type argument names against an optional `prefix` and/or `suffix`.

Example:

```csharp
void RegisterService<[MustMatchTypeName(prefix: "I", suffix: "Service")] TService>();
```

This accepts names like `IPaymentService` and rejects names like `PaymentHandler`.

Forwarded generic type parameters are also accepted when they already declare an equivalent or stricter
`MustMatchTypeNameAttribute` constraint.

`MustNotMatchTypeNameAttribute` is the counterpart: a name is rejected only when it matches the prefix and the suffix
at the same time.

```csharp
void RegisterImplementation<[MustNotMatchTypeName(prefix: "I", suffix: "Service")] TImplementation>();
```

This rejects `IPaymentService` and accepts `IPaymentHandler` and `PaymentService`. At least one of `prefix` and
`suffix` is required (`AGTC018`). Forwarded generic type parameters must declare an equivalent or stricter
`MustNotMatchTypeNameAttribute` constraint, that is one with a shorter or equal prefix and suffix.

### Assembly naming checks

`MustMatchAssemblyNameOfAttribute` compares simple assembly names.

You can apply it to:

- a generic type parameter
- a method parameter of type `System.Type`

For a declaration like:

```csharp
void RegisterServiceContract<
    [MustMatchAssemblyNameOf(nameof(TImplementation), suffix: ".Contracts")]
    TService,
    TImplementation>();
```

the analyzer requires `TService` to come from an assembly named:

```text
{AssemblyOf(TImplementation)} + ".Contracts"
```

The same rule also works for `Type`-based overloads when the call site passes statically analyzable values such as
`typeof(SomeType)`:

```csharp
void RegisterInProcessApi(
    [MustMatchAssemblyNameOf(nameof(implementationType), suffix: ".Contracts")] Type serviceType,
    Type implementationType);
```

```csharp
registry.RegisterInProcessApi(typeof(Feature.Contracts.IService), typeof(Feature.ServiceImplementation));
```

You can also configure:

- `prefix`
- `suffix`
- `AllowedTypes` as an explicit whitelist for legacy exceptions

Forwarded generic type parameters are also accepted when they already declare an equivalent or stricter
`MustMatchAssemblyNameOfAttribute` constraint. This allows delegating overloads and explicit interface
implementations to pass constrained generic parameters through without needing `#pragma warning disable AGTC006`.

The same applies when a generic overload forwards into a `Type`-based overload via `typeof(TService)` and
`typeof(TImplementation)`.

#### Forbidden assembly names

`MustNotMatchAssemblyNameOfAttribute` is the counterpart of `MustMatchAssemblyNameOfAttribute`. It takes the same
`otherTypeParameterName`, `prefix` and `suffix` and reports `AGTC014` when the simple assembly name of the constrained
type equals the derived name. It applies to generic type parameters and to `System.Type` method parameters, and an
unknown related parameter is reported as `AGTC015`.

The attribute can be applied more than once. Each instance is checked on its own, so the contract type of a
registration can be kept out of the implementation's assembly and out of its `.Contracts` assembly:

```csharp
void RegisterContract<
    [MustNotMatchAssemblyNameOf(nameof(TImplementation))]
    [MustNotMatchAssemblyNameOf(nameof(TImplementation), suffix: ".Contracts")]
    TContract,
    TImplementation>();
```

```csharp
void RegisterContract(
    [MustNotMatchAssemblyNameOf(nameof(implementationType))] Type contractType,
    Type implementationType);
```

A forwarded generic type parameter, or a forwarded `Type` parameter, is accepted when it declares the same
`MustNotMatchAssemblyNameOfAttribute` constraint with the same related parameter, `prefix` and `suffix`. The assembly of
a type parameter is not known, so forwarding without the constraint is reported. The same applies when a generic
overload forwards into a `Type`-based overload via `typeof(TContract)` and `typeof(TImplementation)`.

There is no `AllowedTypes` whitelist.

### Open generic `Type` checks

`MustBeOpenGenericTypeAttribute` applies to method parameters of type `System.Type`.

It requires statically analyzable call sites to pass an open generic type definition such as `typeof(IFoo<>)` or
`typeof(Foo<>)`.

Example:

```csharp
void RegisterInProcessApi(
    [MustBeOpenGenericType] Type serviceType,
    [MustBeOpenGenericType] Type implementationType);
```

```csharp
featureRegistry.RegisterInProcessApi(
    serviceType: typeof(IProcessArcaneRequestService<>),
    implementationType: typeof(ProcessArcaneRequestService<>));
```

### Reference-type and assignability `Type` checks

`MustBeReferenceTypeAttribute` and `MustBeAssignableToAttribute` also apply to method parameters of type `System.Type`.

They let `Type`-based APIs express the same intent as:

```csharp
where TService : class
where TImplementation : class, TService
```

Example:

```csharp
void RegisterInProcessApi(
    [MustBeOpenGenericType]
    [MustBeReferenceType]
    Type serviceType,
    [MustBeOpenGenericType]
    [MustBeReferenceType]
    [MustBeAssignableTo(nameof(serviceType))]
    Type implementationType);
```

```csharp
featureRegistry.RegisterInProcessApi(
    serviceType: typeof(ICoordinateSkyportShipmentService<>),
    implementationType: typeof(CoordinateSkyportShipmentService<>));
```

`MustNotBeAssignableToAttribute` is the counterpart of `MustBeAssignableToAttribute`. It reports `AGTC019` when the
statically analyzable `Type` argument is assignable to the related `Type` argument, and `AGTC020` for an invalid related
parameter name:

```csharp
void Register(
    Type serviceType,
    [MustNotBeAssignableTo(nameof(serviceType))] Type implementationType);
```

A forwarded `Type` parameter is accepted when it declares the same `MustNotBeAssignableTo` constraint. Arguments of
the form `typeof(T)` with a type parameter `T` are not evaluated.

`MustBeValueTypeAttribute` is the counterpart of `MustBeReferenceTypeAttribute` and also applies to `System.Type`
parameters. It reports `AGTC021` unless the statically analyzable `Type` argument is a value type, which includes
structs, enums and nullable value types such as `typeof(int?)`. A forwarded `Type` parameter is accepted when it
declares `MustBeValueType` as well.

Example:

```csharp
void RegisterServiceContract<
    [MustMatchAssemblyNameOf(
        nameof(TImplementation),
        suffix: ".Contracts",
        AllowedTypes = new Type[] { typeof(ICelestialPostService), typeof(IOrbitalEchoStore) })]
    TService,
    TImplementation>();
```

Forwarding example:

```csharp
public interface IFeatureRegistry
{
    IFeatureRegistry RegisterInProcessApi<
        [MustMatchAssemblyNameOf(nameof(TImplementation), suffix: ".Contracts")] TService,
        TImplementation>()
        where TService : class
        where TImplementation : class, TService;
}

public sealed class ConfiguredFeatureRegistry : IFeatureRegistry
{
    public ConfiguredFeatureRegistry RegisterInProcessApi<
        [MustMatchAssemblyNameOf(nameof(TImplementation), suffix: ".Contracts")] TService,
        TImplementation>()
        where TService : class
        where TImplementation : class, TService
    {
        return this;
    }

    IFeatureRegistry IFeatureRegistry.RegisterInProcessApi<
        [MustMatchAssemblyNameOf(nameof(TImplementation), suffix: ".Contracts")] TService,
        TImplementation>()
    {
        return RegisterInProcessApi<TService, TImplementation>();
    }
}
```

## Non-goals

- no changes to the C# type system
- no runtime validation
- no replacement for native generic constraints

The solution is intentionally based on static analysis only.
