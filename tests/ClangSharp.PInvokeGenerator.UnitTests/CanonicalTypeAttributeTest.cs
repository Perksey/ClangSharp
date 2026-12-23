// Copyright (c) .NET Foundation and Contributors. All Rights Reserved. Licensed under the MIT License (MIT). See License.md in the repository root for more information.

using System.Threading.Tasks;
using ClangSharp.UnitTests.Baseline;
using NUnit.Framework;

namespace ClangSharp.UnitTests;

/// <summary>
/// Under <c>generate-canonical-type-attribute</c>, a <c>[CanonicalType("...")]</c> attribute is emitted
/// alongside <c>[NativeTypeName("...")]</c> with the fully desugared type, when that differs from the
/// native type name. Without the option, the output is unchanged.
/// </summary>
public sealed class CanonicalTypeAttributeTest : StandaloneBaselineTest
{
    protected override string Area => "CanonicalTypeAttribute";

    private const string InputContents = @"typedef unsigned int MyUInt;
typedef MyUInt MyFlags;
typedef int* MyIntPtr;

struct MyStruct
{
    MyFlags flags;
    MyIntPtr pointer;
    int value;
    MyUInt bits : 4;
};

typedef MyStruct MyStructAlias;

enum MyEnum : MyUInt
{
    MyEnum_Value0,
};

typedef MyFlags (*MyCallback)(MyIntPtr value);

extern ""C"" MyFlags MyFunction(MyStructAlias* s, MyUInt count, int plain);
";

    [Test]
    public Task CanonicalTypeAttributeTest_Enabled()
        => ValidateGeneratedCSharpLatestUnixBaselineAsync(InputContents, additionalConfigOptions: PInvokeGeneratorConfigurationOptions.GenerateCanonicalTypeAttribute);

    [Test]
    public Task CanonicalTypeAttributeTest_Disabled()
        => ValidateGeneratedCSharpLatestUnixBaselineAsync(InputContents);
}
