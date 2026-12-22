using Mono.Cecil;

if (args.Length == 0)
{
    throw new ArgumentException("Supply at least one assembly path.");
}

foreach (var assemblyPath in args.Distinct(StringComparer.Ordinal))
{
    if (!File.Exists(assemblyPath))
    {
        continue;
    }

    RewriteAssembly(assemblyPath);
}

static void RewriteAssembly(string assemblyPath)
{
    using var assembly = AssemblyDefinition.ReadAssembly(
        assemblyPath,
        new ReaderParameters { InMemory = true });

    AddNamedIndexer(
        assembly.MainModule.GetType("PCAxis.Paxiom.DataFormatter")
            ?? throw new InvalidOperationException("DataFormatter type was not found."),
        "DataSymbols",
        "get_DataSymbols",
        "set_DataSymbols");

    var settings = assembly.MainModule.GetType("PCAxis.Paxiom.Settings")
        ?? throw new InvalidOperationException("Settings type was not found.");
    var dataSymbols = settings.NestedTypes.Single(type => type.Name == "DataSymbols");
    AddNamedIndexer(dataSymbols, "Symbol", "get_Symbol", "set_Symbol");

    AddNamedIndexer(
        assembly.MainModule.GetType("PCAxis.Paxiom.PXKeywords")
            ?? throw new InvalidOperationException("PXKeywords type was not found."),
        "Keywords",
        "get_Keywords",
        null);

    RestoreIteratorStateMachineName(assembly.MainModule);
    RestorePropertySetterParameterNames(assembly.MainModule);
    RestoreAllDelegateParameterNames(assembly.MainModule);

    var tempPath = assemblyPath + ".rewrite.tmp";
    assembly.Write(tempPath);
    File.Move(tempPath, assemblyPath, true);
}

static void RestoreIteratorStateMachineName(ModuleDefinition module)
{
    var declaringType = module.GetType("IniFile")
        ?? throw new InvalidOperationException("IniFile type was not found.");
    const string baselineName = "VB$StateMachine_7_ReadLines";
    var stateMachine = declaringType.NestedTypes.Single(type =>
        type.Name.StartsWith("<ReadLines>d__", StringComparison.Ordinal)
        || type.Name == baselineName);
    var generatedName = stateMachine.Name;
    stateMachine.Name = baselineName;

    foreach (var typeReference in module.GetTypeReferences())
    {
        if (typeReference.Name == generatedName)
        {
            typeReference.Name = baselineName;
        }
    }

    var method = declaringType.Methods.Single(candidate => candidate.Name == "ReadLines");
    var attribute = method.CustomAttributes.Single(candidate =>
        candidate.AttributeType.FullName == "System.Runtime.CompilerServices.IteratorStateMachineAttribute");
    var argument = attribute.ConstructorArguments[0];
    attribute.ConstructorArguments[0] = new CustomAttributeArgument(argument.Type, stateMachine);
}

static void RestorePropertySetterParameterNames(ModuleDefinition module)
{
    SetParameterName(module, "PCAxis.Paxiom.IDataStorage", "set_CurrentIndex", 0, "Value");
    SetParameterName(module, "PCAxis.Paxiom.IPXModelBuilder", "set_ReadAllLanguages", 0, "Value");
    SetParameterName(module, "PCAxis.Paxiom.IPXModelBuilder", "set_DoNotApplyCurrentValueSet", 0, "Value");
}

static void RestoreAllDelegateParameterNames(ModuleDefinition module)
{
    RestoreSingleDelegateParameterNames(
        module,
        "PCAxis.Paxiom.IPXModelParser/DataHandler",
        "DelegateAsyncResult");
    RestoreSingleDelegateParameterNames(
        module,
        "PCAxis.Paxiom.IPXModelParser/MetaHandler",
        "DelegateAsyncResult");
}

static void RestoreSingleDelegateParameterNames(
    ModuleDefinition module,
    string delegateTypeName,
    string asyncResultParameterName)
{
    SetParameterName(module, delegateTypeName, ".ctor", 0, "TargetObject");
    SetParameterName(module, delegateTypeName, ".ctor", 1, "TargetMethod");
    SetParameterName(module, delegateTypeName, "BeginInvoke", 4, "DelegateCallback");
    SetParameterName(module, delegateTypeName, "BeginInvoke", 5, "DelegateAsyncState");

    var endInvokeParameterIndex = delegateTypeName.EndsWith("/DataHandler", StringComparison.Ordinal) ? 1 : 0;
    SetParameterName(module, delegateTypeName, "EndInvoke", endInvokeParameterIndex, asyncResultParameterName);
}

static void SetParameterName(
    ModuleDefinition module,
    string declaringTypeName,
    string methodName,
    int parameterIndex,
    string parameterName)
{
    var declaringType = module.GetType(declaringTypeName)
        ?? throw new InvalidOperationException($"{declaringTypeName} type was not found.");
    var method = declaringType.Methods.Single(candidate => candidate.Name == methodName);
    method.Parameters[parameterIndex].Name = parameterName;
}

static void AddNamedIndexer(
    TypeDefinition declaringType,
    string propertyName,
    string getterName,
    string? setterName)
{
    var getter = declaringType.Methods.Single(method =>
        method.Name == getterName && method.IsPublic);
    var setter = setterName is null
        ? null
        : declaringType.Methods.Single(method =>
            method.Name == setterName && method.IsPublic);

    var existing = declaringType.Properties.SingleOrDefault(property =>
        property.Name == propertyName);
    if (existing is not null)
    {
        return;
    }

    getter.IsSpecialName = true;
    getter.SemanticsAttributes |= MethodSemanticsAttributes.Getter;
    if (setter is not null)
    {
        setter.IsSpecialName = true;
        setter.SemanticsAttributes |= MethodSemanticsAttributes.Setter;
    }

    var property = new PropertyDefinition(
        propertyName,
        PropertyAttributes.None,
        getter.ReturnType)
    {
        GetMethod = getter,
        SetMethod = setter,
        HasThis = !getter.IsStatic
    };

    var indexParameterCount = getter.Parameters.Count;
    if (setter is not null)
    {
        indexParameterCount--;
    }

    for (var index = 0; index < indexParameterCount; index++)
    {
        var parameter = getter.Parameters[index];
        property.Parameters.Add(new ParameterDefinition(
            parameter.Name,
            parameter.Attributes,
            parameter.ParameterType));
    }

    declaringType.Properties.Add(property);
}
