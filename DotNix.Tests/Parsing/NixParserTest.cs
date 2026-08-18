using System.Security.Cryptography;
using AwesomeAssertions;
using AwesomeAssertions.Execution;
using DotNix.Parsing;
using DotNix.Parsing.Models;
using LanguageExt.Traits.Domain;
using static DotNix.Parsing.Models.NixExpression;
using static DotNix.Parsing.Models.NixStringFragment;

namespace DotNix.Tests.Parsing;

[TestClass]
public class NixParserTest
{
    // ReSharper disable once AutoPropertyCanBeMadeGetOnly.Global
    // ReSharper disable once MemberCanBePrivate.Global
    public TestContext TestContext { get; set; } = null!;

    private CancellationToken CancellationToken => TestContext.CancellationTokenSource.Token;
    
    [DataTestMethod]
    [DynamicData(nameof(TestCases))]
    public void ParseCode(string code, ParserResult<NixExpression> expectedExpression)
    {
        // Arrange

        // Act
        var result = NixParser.Parse(code, CancellationToken);

        // Assert
        using (new AssertionScope())
        {
            result.GetValueOrDefault().Should().Be(expectedExpression.GetValueOrDefault());
            result.GetErrorOrDefault().Should().Be(expectedExpression.GetErrorOrDefault());
        }
    }

    [TestMethod, TestCategory("Manual")]
    public async Task ParseNixpkgs()
    {
        // nix-prefetch-url --unpack --print-path https://github.com/NixOS/nixpkgs/archive/refs/tags/26.05.zip
        // /nix/store/qjfkkigg6jcnank0z9c2m5aph2l91nbs-26.05.zip

        var nixFiles = new DirectoryInfo("/nix/store/qjfkkigg6jcnank0z9c2m5aph2l91nbs-26.05.zip")
            .EnumerateFiles("*.nix", SearchOption.AllDirectories);

        var results = await nixFiles
            .ToAsyncEnumerable()
            .Select(async (file, ct) =>
            {
                var code = await File.ReadAllTextAsync(file.FullName, ct);
                return NixParser.Parse(code, ct);
            })
            .ToListAsync(CancellationToken);
    }

    public static IEnumerable<object[]> TestCases => TestCasesTyped.Select(x => new object[] { x.Item1, x.Item2 });

    private static IEnumerable<(string, ParserResult<NixExpression>)> TestCasesTyped =>
    [
        (
            /*lang=nix*/"""
                        true
                        """,
            Variable("true")
        ),
        (
            /*lang=nix*/"""
                        1337
                        """,
            Integer(1337)
        ),
        (
            /*lang=nix*/"""
                        1337.42
                        """,
            Float(1337.42)
        ),
        (
            /*lang=nix*/"""
                        "hi"
                        """,
            String("hi")
        ),
        (
            /*lang=nix*/"""
                        "answer: ${"42"}"
                        """,
            String([
                Text("answer: "),
                Interpolation(String("42")),
            ])
        ),
        (
            /*lang=nix*/"""
                        "answer: \${\"42\"}"
                        """,
            String("answer: ${\"42\"}")
        ),
        (
            /*lang=nix*/"""
                        ''
                        hi
                        ''
                        """,
            String("hi\n")
        ),
        (
            /*lang=nix*/"""
                        ''
                        answer: ${''
                        42
                        ''}
                        ''
                        """,
            String([
                Text("answer: "),
                Interpolation(String("42\n")),
                Text("\n"),
            ])
        ),
        (
            /*lang=nix*/"""
                        ''
                        answer: ''${'''
                        42
                        '''}
                        ''
                        """,
            String("answer: ${''\n42\n''}\n")
        ),
        (
            /*lang=nix*/"""
                        ./test
                        """,
            Path("./test")
        ),
        (
            /*lang=nix*/"""
                        /test
                        """,
            Path("/test")
        ),
        (
            /*lang=nix*/"""
                        ./${"test"}
                        """,
            Path([
                Text("./"),
                Interpolation(String("test")),
            ])
        ),
        (
            /*lang=nix*/"""
                        (1312)
                        """,
            Integer(1312)
        ),
        (
            /*lang=nix*/"""
                        { x = 420; }
                        """,
            Attrs([
                NixBinding.AttrPath(
                    new NixAttrPath([NixAttrPathSegment.Identifier("x")]),
                    Integer(420)
                ),
            ])
        ),
        (
            /*lang=nix*/"""
                        {
                            x = 420;
                            y = "69";
                        }
                        """,
            Attrs([
                NixBinding.AttrPath(
                    new NixAttrPath([NixAttrPathSegment.Identifier("x")]),
                    Integer(420)
                ),
                NixBinding.AttrPath(
                    new NixAttrPath([NixAttrPathSegment.Identifier("y")]),
                    String("69")
                ),
            ])
        ),
        (
            /*lang=nix*/"""
                        {
                            x.y.z = 420;
                            "o-m-e-g-a" = "69";
                            ${null} = false;
                        }
                        """,
            Attrs([
                NixBinding.AttrPath(
                    new NixAttrPath([
                        NixAttrPathSegment.Identifier("x"),
                        NixAttrPathSegment.Identifier("y"),
                        NixAttrPathSegment.Identifier("z"),
                    ]),
                    Integer(420)
                ),
                NixBinding.AttrPath(
                    new NixAttrPath([NixAttrPathSegment.Interpolation(String("o-m-e-g-a"))]),
                    String("69")
                ),
                NixBinding.AttrPath(
                    new NixAttrPath([NixAttrPathSegment.Interpolation(Variable("null"))]),
                    Variable("false")
                ),
            ])
        ),
        (
            /*lang=nix*/"""
                        [
                            123
                            "xx"
                        ]
                        """,
            List([
                Integer(123),
                String("xx"),
            ])
        ),
        (
            /*lang=nix*/"""
                        rec {
                            x = 420;
                            y = x;
                        }
                        """,
            RecAttrs([
                NixBinding.AttrPath(
                    new NixAttrPath([NixAttrPathSegment.Identifier("x")]),
                    Integer(420)
                ),
                NixBinding.AttrPath(
                    new NixAttrPath([NixAttrPathSegment.Identifier("y")]),
                    Variable("x")
                ),
            ])
        ),
        (
            /*lang=nix*/"""
                        let {
                            x = 420;
                            y = x;
                        }
                        """,
            LetAttrs([
                NixBinding.AttrPath(
                    new NixAttrPath([NixAttrPathSegment.Identifier("x")]),
                    Integer(420)
                ),
                NixBinding.AttrPath(
                    new NixAttrPath([NixAttrPathSegment.Identifier("y")]),
                    Variable("x")
                ),
            ])
        ),
        (
            /*lang=nix*/"""
                        x.y
                        """,
            Select(Variable("x"), new NixAttrPath(NixAttrPathSegment.Identifier("y")))
        ),
        (
            /*lang=nix*/"""
                        x.y or 42
                        """,
            Select(Variable("x"), new NixAttrPath(NixAttrPathSegment.Identifier("y")), Integer(42))
        ),
        (
            /*lang=nix*/"""
                        toString 1312
                        """,
            Apply(Variable("toString"), Integer(1312))
        ),
        (
            /*lang=nix*/"""
                        x ? y
                        """,
            HasAttr(Variable("x"), new NixAttrPath(NixAttrPathSegment.Identifier("y")))
        ),
        (
            /*lang=nix*/"""
                        !false
                        """,
            Unary(NixUnaryOperator.Not, Variable("false"))
        ),
        (
            /*lang=nix*/"""
                        1 + 2
                        """,
            Binary(NixBinaryOperator.Plus, Integer(1), Integer(2))
        ),
        (
            /*lang=nix*/"""
                        if x then y else z
                        """,
            If(Variable("x"), Variable("y"), Variable("z"))
        ),
        (
            /*lang=nix*/"""
                        assert true; 1312
                        """,
            Assert(Variable("true"), Integer(1312))
        ),
        (
            /*lang=nix*/"""
                        with pkgs; bash
                        """,
            With(Variable("pkgs"), Variable("bash"))
        ),
        (
            /*lang=nix*/"""
                        let x = 42; in x
                        """,
            Let([
                NixBinding.AttrPath(
                    new NixAttrPath([NixAttrPathSegment.Identifier("x")]),
                    Integer(42)
                ),
            ], Variable("x"))
        ),
        (
            /*lang=nix*/"""
                        x: 42
                        """,
            Function(
                NixFunctionArgs.Universal("x"),
                Integer(42)
            )
        ),
        (
            /*lang=nix*/"""
                        { x, }: 42
                        """,
            Function(
                NixFunctionArgs.Formals([
                    new NixFunctionArgFormal("x"),
                ]),
                Integer(42)
            )
        ),
        (
            /*lang=nix*/"""
                        { x ? 32, }: 42
                        """,
            Function(
                NixFunctionArgs.Formals([
                    new NixFunctionArgFormal("x", Integer(32)),
                ]),
                Integer(42)
            )
        ),
        (
            /*lang=nix*/"""
                        { x ? 32, } @ y: 42
                        """,
            Function(
                NixFunctionArgs.Both("y", [
                    new NixFunctionArgFormal("x", Integer(32)),
                ]),
                Integer(42)
            )
        ),
        (
            /*lang=nix*/"""
                        y @ { x ? 32, }: 42
                        """,
            Function(
                NixFunctionArgs.Both("y", [
                    new NixFunctionArgFormal("x", Integer(32)),
                ]),
                Integer(42)
            )
        ),
        (
            /*lang=nix*/"""
                        { inherit x y z; }
                        """,
            Attrs([
                NixBinding.Inherit([
                    NixAttrPathSegment.Identifier("x"),
                    NixAttrPathSegment.Identifier("y"),
                    NixAttrPathSegment.Identifier("z"),
                ]),
            ])
        ),
        (
            /*lang=nix*/"""
                        { inherit (x) y z; }
                        """,
            Attrs([
                NixBinding.InheritFrom(Variable("x"), [
                    NixAttrPathSegment.Identifier("y"),
                    NixAttrPathSegment.Identifier("z"),
                ]),
            ])
        ),
    ];
}