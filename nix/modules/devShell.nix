{
  perSystem =
    { pkgs, self', ... }:
    {
      devShells.default = pkgs.mkShell {
        name = "dotnix";

        packages = with pkgs; [
          dotnet-sdk_10
          omnisharp-roslyn
          tree-sitter-grammars.tree-sitter-nix
        ];
        
        shellHook = ''
          echo "tree-sitter library: ${pkgs.tree-sitter-grammars.tree-sitter-nix}/parser"
        '';
      };
    };
}
