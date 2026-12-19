# Discord Ligero

Hola gente. Hice este coso porque el Discord normal me comía la RAM y estaba aburrido. Si quieres usarlo, úsalo.

Es un Discord para Windows que gasta menos memoria y procesador. Le puse barra de título propia, bandeja del sistema, temas, plugins (vienen apagados) y que arranque con Windows.

Es un proyecto de pruebas, testeado por mí en mi PC. Si algo te falla avísame.

## Cómo lo bajo

Entra a [Releases](../../releases/latest), baja el zip, descomprímelo y abre `DiscordLigero.exe`.

Necesitas Windows 10 u 11 y el [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0).

## Si lo quieres compilar tú

```
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o salida
```

## Aviso

No es oficial y no estoy afiliado con Discord Inc.
