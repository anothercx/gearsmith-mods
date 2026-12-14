@echo off
setlocal
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo Could not find the .NET Framework C# compiler.
  exit /b 1
)
"%CSC%" /nologo /target:exe /platform:anycpu /optimize+ /codepage:65001 /out:"%~dp0GamepadHaptics.exe" "%~dp0GamepadHaptics.cs"
if errorlevel 1 exit /b 1
"%CSC%" /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /out:"%~dp0GamepadHapticsConfig.exe" "%~dp0GamepadHapticsConfig.cs" /r:System.dll /r:System.Core.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll
if errorlevel 1 exit /b 1
echo Built: %~dp0GamepadHaptics.exe
echo Built: %~dp0GamepadHapticsConfig.exe
endlocal
