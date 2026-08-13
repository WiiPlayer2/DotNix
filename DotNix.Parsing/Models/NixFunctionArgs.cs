using System;
using FunicularSwitch.Generators;
using LanguageExt;

namespace DotNix.Parsing.Models;

[UnionType]
public abstract partial record NixFunctionArgs
{
    public record Universal_(string Identifier) : NixFunctionArgs;
    
    public record Formals_(Lst<NixFunctionArgFormal> Args) : NixFunctionArgs;
    
    public record Both_(string Identifier, Lst<NixFunctionArgFormal> Args) : NixFunctionArgs;
}