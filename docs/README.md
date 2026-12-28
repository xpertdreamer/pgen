> Here is my playground

pgen would be tiny-template manager with workflow like:

1. Create persistent JSON-template
2. Register it into program path
3. Use anywhere


TODO:

* write documentation
* inline template name into files-content
* apply command testing
* show command (like cat but specific for this project)
* update command
* post applying script block
* split this into separate '.md' files to use with **docfx**

## Installation:
    
If you on Linux try:

``` shell
$ dotnet publish -c Release -r linux-x64
$ mkdir -p ~/.local/bin
$ cp bin/Release/net11.0/linux-x64/publish/pgen ~/.local/bin/
```

or use Make:

``` shell
$ make install
```

Ensure `~/.local/bin` is added to your PATH.
