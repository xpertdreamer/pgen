run:
	@dotnet run --no-restore

configure:
	@dotnet restore

doc:
	@docfx --serve docfx.json

build:
	@dotnet build

install:
	dotnet publish -c Release -r linux-x64
	@mkdir -p ~/.local/bin
	@cp bin/Release/net11.0/linux-x64/publish/pgen ~/.local/bin
