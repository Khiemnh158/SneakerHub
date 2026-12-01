@echo off
cd /d "%~dp0"
set DOTNET_CLI_HOME=%~dp0.dotnet-local
set DOTNET_CLI_TELEMETRY_OPTOUT=1
echo Starting SneakerHub at http://localhost:5073
start "SneakerHub browser" powershell.exe -NoProfile -WindowStyle Hidden -Command "$u='http://localhost:5073'; for($i=0;$i -lt 60;$i++){try{$r=Invoke-WebRequest $u -UseBasicParsing -TimeoutSec 2; if($r.StatusCode -eq 200){Start-Process $u; exit}}catch{}; Start-Sleep -Seconds 1}"
dotnet run --project "webdaythethao\webdaythethao.csproj" --no-build --launch-profile http
pause
