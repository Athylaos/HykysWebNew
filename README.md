# HykysWeb

Osobní web. Blazor Server, .NET 10.

```bash
cp HykysWeb/appsettings.example.json HykysWeb/appsettings.json   # doplnit hodnoty
dotnet run --project HykysWeb
```

`appsettings*.json` (kromě `appsettings.example.json`) nejsou v repu – obsahují hesla a IP adresy.

## Soubory ke stažení

Instalátory a další velké soubory nejsou v repu. Nahraj je na server do libovolné složky
a nastav její cestu v `appsettings.json` → `Files:Path`. Web je pak servíruje na `/files/…`
(např. `/files/RJ_Installer.exe`). Očekávané názvy: `BookLib.apk`, `RJ_Installer.exe`, `SSS_Installer.exe`.

Webové buildy her patří do `games/` ve stejné složce, např. `games/shoot-ship-squadron/v20.data`, `.wasm`,
`.framework.js` a `.loader.js`. Když vedle souboru leží i verze s příponou `.br` (Brotli), prohlížeč dostane ji.
