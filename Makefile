run:
	@dotnet run --no-restore

configure:
	@dotnet restore

build:
	@dotnet build

install:
	dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true
	@mkdir -p ~/.local/bin
	@cp bin/Release/net11.0/linux-x64/publish/pgen ~/.local/bin
