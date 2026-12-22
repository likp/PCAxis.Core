using PCAxis.Paxiom;
using PCAxis.Paxiom.Localization;
using PCAxis.Paxiom.Operations;
using PCAxis.Paxiom.Extensions;
using System.Reflection;

namespace PCAxis.Core.Tests;

[TestClass]
public class LegacyContractTests
{
    [TestMethod]
    public void Named_parameterized_properties_preserve_their_CLR_property_contract()
    {
        AssertNamedIndexedProperty(
            typeof(DataFormatter),
            "DataSymbols",
            "index",
            typeof(string),
            typeof(int));
        AssertNamedIndexedProperty(
            typeof(Settings.DataSymbols),
            "Symbol",
            "index",
            typeof(string),
            typeof(int));
        AssertNamedIndexedProperty(
            typeof(PXKeywords),
            "Keywords",
            "keyword",
            typeof(PXKeywords.KeywordInfo),
            typeof(string));
    }

    [TestMethod]
    public void Data_formatter_named_property_reads_and_writes_the_selected_symbol()
    {
        var model = new PXModel();
        model.Meta.Decimals = 0;
        var formatter = new DataFormatter(model);
        var property = typeof(DataFormatter).GetProperty("DataSymbols");

        Assert.IsNotNull(property);
        property.SetValue(formatter, "custom-symbol", new object[] { 1 });

        Assert.AreEqual("custom-symbol", property.GetValue(formatter, new object[] { 1 }));
    }

    [TestMethod]
    public void Keyword_property_returns_known_keywords_and_null_for_unknown_keywords()
    {
        var property = typeof(PXKeywords).GetProperty("Keywords");

        Assert.IsNotNull(property);
        var known = (PXKeywords.KeywordInfo?)property.GetValue(null, new object[] { PXKeywords.MATRIX });
        var unknown = property.GetValue(null, new object[] { "UNKNOWN-KEYWORD" });

        Assert.IsNotNull(known);
        Assert.IsTrue(known.IsMandantory);
        Assert.IsNull(unknown);
    }

    [TestMethod]
    public void Language_item_is_a_default_indexed_property()
    {
        var language = new Language();
        var sentence = new Sentence("title", "Title");
        language.Add(sentence);

        Assert.AreSame(sentence, language["title"]);

        var property = typeof(Language).GetProperty("Item");
        Assert.IsNotNull(property);
        Assert.AreEqual("sentenceName", property.GetIndexParameters()[0].Name);
        Assert.AreEqual("Item", typeof(Language).GetCustomAttribute<DefaultMemberAttribute>()?.MemberName);
    }

    [TestMethod]
    public void Metadata_string_property_preserves_null_and_empty_string_separately()
    {
        var meta = new PXModel().Meta;

        meta.Title = null!;
        Assert.IsNull(meta.Title);

        meta.Title = string.Empty;
        Assert.AreEqual(string.Empty, meta.Title);
    }

    [TestMethod]
    public void Assembly_identity_and_language_schema_resource_are_preserved()
    {
        var assembly = typeof(PXModel).Assembly;
        var assemblyName = assembly.GetName();

        Assert.AreEqual("PCAxis.Core", assemblyName.Name);
        Assert.AreEqual(string.Empty, assemblyName.CultureName);
        var publicKeyToken = assemblyName.GetPublicKeyToken();
        Assert.IsTrue(publicKeyToken is null || publicKeyToken.Length == 0);
#if DEBUG
        Assert.AreEqual(new Version(1, 0, 0, 0), assemblyName.Version);
#else
        Assert.AreEqual(new Version(0, 0, 0, 0), assemblyName.Version);
#endif
        CollectionAssert.Contains(assembly.GetManifestResourceNames(), "LanguageSchema.xsd");
        using var schema = assembly.GetManifestResourceStream("LanguageSchema.xsd");
        Assert.IsNotNull(schema);
        Assert.IsTrue(schema.Length > 0);
    }

    [TestMethod]
    public void Value_property_uses_the_selected_implementation_name()
    {
        var value = new Value();
#if PCAxisCoreLanguageCSharp
        value.ValueString = "text";
        var property = typeof(Value).GetProperty("ValueString");
        Assert.IsNull(typeof(Value).GetProperty("Value"));
#else
        value.Value = "text";
        var property = typeof(Value).GetProperty("Value");
#endif

        Assert.IsNotNull(property);
        Assert.AreEqual("text", property.GetValue(value));
    }

    [TestMethod]
    public void Pivot_preserves_matrix_order_when_swapping_stub_and_heading()
    {
        var model = new PXModel();
        var stub = new Variable("Stub", PlacementType.Stub);
        stub.Values.Add(new Value("A"));
        stub.Values.Add(new Value("B"));
        var heading = new Variable("Heading", PlacementType.Heading);
        heading.Values.Add(new Value("X"));
        heading.Values.Add(new Value("Y"));
        model.Meta.AddVariable(stub);
        model.Meta.AddVariable(heading);
        model.Data.SetMatrixSize(2, 2);

        for (var index = 0; index < 4; index++)
        {
            model.Data.WriteElement(index, index);
        }

        var result = new Pivot().Execute(model, new[]
        {
            new PivotDescription("Stub", PlacementType.Heading),
            new PivotDescription("Heading", PlacementType.Stub)
        });

        CollectionAssert.AreEqual(new[] { 0d, 2d, 1d, 3d }, Enumerable.Range(0, 4)
            .Select(index => result.Data.ReadElement(index))
            .ToArray());
    }

    [TestMethod]
    public void Px_date_extension_preserves_valid_and_invalid_input_results()
    {
        Assert.IsTrue("20231231 23:59".IsPxDate());
        Assert.IsFalse("".IsPxDate());
        Assert.AreEqual(DateTime.MaxValue, "not-a-date".PxDateStringToDateTime());
    }

    private static void AssertNamedIndexedProperty(
        Type declaringType,
        string propertyName,
        string indexParameterName,
        Type propertyType,
        params Type[] indexParameterTypes)
    {
        var property = declaringType.GetProperty(
            propertyName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);

        Assert.IsNotNull(property, $"{declaringType.FullName}.{propertyName} was not found.");
        Assert.AreEqual(propertyType, property.PropertyType);
        Assert.AreEqual(indexParameterName, property.GetIndexParameters()[0].Name);
        Assert.IsNull(
            declaringType.GetCustomAttribute<DefaultMemberAttribute>(),
            $"{declaringType.FullName} unexpectedly has a default member.");

        var getter = property.GetMethod;
        Assert.IsNotNull(getter);
        CollectionAssert.AreEqual(
            indexParameterTypes,
            getter.GetParameters().Select(parameter => parameter.ParameterType).ToArray());
        CollectionAssert.AreEqual(
            new[] { indexParameterName },
            getter.GetParameters().Select(parameter => parameter.Name).ToArray());

        if (property.SetMethod is { } setter)
        {
            CollectionAssert.AreEqual(
                indexParameterTypes.Append(propertyType).ToArray(),
                setter.GetParameters().Select(parameter => parameter.ParameterType).ToArray());
            CollectionAssert.AreEqual(
                new[] { indexParameterName, "value" },
                setter.GetParameters().Select(parameter => parameter.Name).ToArray());
        }
    }
}
