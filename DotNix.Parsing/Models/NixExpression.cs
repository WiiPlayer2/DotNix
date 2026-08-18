using FunicularSwitch.Generators;
using LanguageExt;

namespace DotNix.Parsing.Models;

[UnionType]
public abstract partial record NixExpression
{
    public record Variable_(string Name) : NixExpression;
    
    public record Integer_(long Value) : NixExpression;
    
    public record Float_(double Value) : NixExpression;

    public record String_(params Lst<NixStringFragment> Fragments) : NixExpression;
    
    public record Path_(params Lst<NixStringFragment> Fragments) : NixExpression;
    
    public record SPath_(string Identifier) : NixExpression;
    
    public record Attrs_(params Lst<NixBinding> Bindings) : NixExpression;
    
    public record RecAttrs_(params Lst<NixBinding> Bindings) : NixExpression;
    
    public record LetAttrs_(params Lst<NixBinding> Bindings) : NixExpression;
    
    public record List_(params Lst<NixExpression> Items) : NixExpression;
    
    public record Select_(NixExpression Expression, NixAttrPath AttrPath, Option<NixExpression> Default = default) : NixExpression;
    
    public record Apply_(NixExpression FnExpression, NixExpression ArgExpression) : NixExpression;

    public record HasAttr_(NixExpression Expression, NixAttrPath AttrPath) : NixExpression;

    public record Unary_(NixUnaryOperator Operator, NixExpression Expression) : NixExpression;
    
    public record Binary_(NixBinaryOperator Operator, NixExpression LeftExpression, NixExpression RightExpression) : NixExpression;
    
    public record If_(NixExpression Condition, NixExpression Then, NixExpression Else) : NixExpression;

    public record Assert_(NixExpression Condition, NixExpression Body) : NixExpression;

    public record With_(NixExpression Environment, NixExpression Body) : NixExpression;
    
    public record Let_(Lst<NixBinding> Bindings, NixExpression Body) : NixExpression;
    
    public record Function_(NixFunctionArgs Args, NixExpression Body) : NixExpression;
    
    public static NixExpression String(string text) => String(NixStringFragment.Text(text));
    
    public static NixExpression Path(string text) => Path(NixStringFragment.Text(text));
}