@echo off
title DigitalBank API
cd /d C:\Users\Home\source\repos\DigitalBank
dotnet run --project DigitalBank.Api/DigitalBank.Api.csproj --launch-profile https
pause
