using System;
using LanguageExt;

namespace DotNix.Parsing.Models;

public record NixFunctionArgFormal(string Identifier, Option<NixExpression> Default = default);
