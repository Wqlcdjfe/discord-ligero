# Discord Ligero

Cliente de Discord para Windows que gasta menos memoria y procesador.

## Qué trae

- Barra de título propia y bandeja del sistema
- Temas desde un catálogo, con aviso de cuáles sirven en el Discord actual
- Plugins opcionales, apagados por defecto
- Arranque con Windows y aviso de mensajes en el ícono

## Descarga

Baja el zip desde [Releases](../../releases/latest), descomprímelo y abre `DiscordLigero.exe`.

Necesita Windows 10 u 11 y [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0).

## Compilar

```
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o salida
```

## Aviso

Proyecto no oficial. No está afiliado con Discord Inc.
