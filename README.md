# C-Sharp-LSP-Unity-Test
 basic unity scene and code to test the csharp-language-server

The only important file for testing the LSP is just the `Assets/MovingSphere.cs` all the rest is just default Unity fluff 

# Important Notes
## Note 1
I have left in the Unity generated csproject files this should allow you to test the lsp on `MovingSphere.cs` without needing to install unity. although this is considered bad practice compared to letting your machine generate them for you with your own unity install.
## Note 2
If you do wish to actully use Unity and see the scene and stuff; install Unity (atleast version 6000.0.60f1) then add the project from disk in unityhub and it should work great.
## Note 3 
Unity Csharp projects despite using the same lsp as normal C# have some modifications 
1. Unity is in charge of adding classes to the project files not the lsp which may cause issues such as custom classes not appearing. This can be worked around by eaither regenerating the project files or making a unity plugin for your editor of choice as seen [here](https://github.com/walcht/neovim-unity) (IE dont worry about it)
2. there is quite a few [unity specfic lints](https://github.com/microsoft/Microsoft.Unity.Analyzers/tree/main/doc) which I believe are built into the `Microsoft.CodeAnalysis.LanguageServer` but its fine if they are not working.
3. I have added examples of both these in `Assets/MovingSphere.cs`
## Note 4 
Hope this helps im free to help if there are any questions
