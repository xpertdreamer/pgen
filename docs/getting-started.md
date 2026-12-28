# Getting Started

Currently, the application has only been tested on Linux.

To build and install the application manually, run the following commands: 

``` shell
$ dotnet publish -c Release -r linux-x64
$ mkdir -p ~/.local/bin
$ cp bin/Release/net11.0/linux-x64/publish/pgen ~/.local/bin/
```

or use Make:

``` shell
$ make install
```

Ensure `~/.local/bin` is added to your PATH. To achieve that you can use one of the following commands depending on your shell:

## Fish

The following command adds the directory to PATH globally.

```shell
$ fish_add_path -g ~/.local/bin
```

## Bash

Add the following line to your ``.bashrc`` file to make the change persistent.

```shell
$ export PATH="$HOME/.local/bin:$PATH"
```

## Zsh

Add the following line to your ``.zshrc`` file to make the change persistent.

```shell
$ export PATH="$HOME/.local/bin:$PATH"
```

After configuring PATH, you can run pgen from any directory.
