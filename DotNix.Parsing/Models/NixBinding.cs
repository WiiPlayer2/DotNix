using System;
using FunicularSwitch.Generators;
using LanguageExt;

namespace DotNix.Parsing.Models;

// TODO add case for inherit binding
[UnionType]
public partial record NixBinding
{
    public record AttrPath_(NixAttrPath AttrPath__, NixExpression Expression) : NixBinding;
    
    public record Inherit_(Lst<NixAttrPathSegment> Attrs) : NixBinding;
    
    public record InheritFrom_(NixExpression Expression, Lst<NixAttrPathSegment> Attrs) : NixBinding;
}