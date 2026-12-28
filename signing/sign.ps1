#Requires -Version 5.1
<#
.SYNOPSIS
    Signs one built file as Triple Zero Labs LLC with Azure Trusted Signing.
.DESCRIPTION
    Run by Ephany.Framework.Sdk.csproj in Release builds, before the package is made. Windows
    Smart App Control can block unsigned DLLs, including ones loaded into Revit.

    Never breaks a build: without the credentials, the tools or signing-metadata.json it prints a
    warning and leaves the file unsigned. The publish workflow refuses unsigned packages.
#>
param([Parameter(Mandatory)][string]$File)

function Skip($reason) {
    Write-Output "Signing skipped: $reason $(Split-Path -Leaf $File) stays unsigned."
    exit 0
}

if ((Get-AuthenticodeSignature $File).Status -eq 'Valid') { exit 0 }

foreach ($name in 'AZURE_CLIENT_ID', 'AZURE_CLIENT_SECRET', 'AZURE_TENANT_ID') {
    if (-not [Environment]::GetEnvironmentVariable($name)) { Skip "$name is not set." }
}

$metadata = Join-Path $PSScriptRoot 'signing-metadata.json'
if (-not (Test-Path $metadata)) { Skip 'signing-metadata.json not found (copy signing-metadata.sample.json).' }

$signTool = $env:SIGNTOOL_PATH
if (-not $signTool) {
    $signTool = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin\*\x64\signtool.exe" -ErrorAction SilentlyContinue |
        Sort-Object FullName -Descending | Select-Object -First 1 -ExpandProperty FullName
}
if (-not $signTool) { Skip 'signtool.exe not found (install the Windows SDK, or set SIGNTOOL_PATH).' }

$packages = if ($env:NUGET_PACKAGES) { $env:NUGET_PACKAGES } else { "$env:USERPROFILE\.nuget\packages" }
$dlib = Get-ChildItem "$packages\microsoft.trusted.signing.client" -Filter Azure.CodeSigning.Dlib.dll -Recurse -ErrorAction SilentlyContinue |
    Where-Object FullName -like '*\x64\*' | Sort-Object FullName -Descending | Select-Object -First 1 -ExpandProperty FullName
if (-not $dlib) { Skip 'the signing library was not found (run dotnet restore).' }

& $signTool sign /fd SHA256 /tr http://timestamp.acs.microsoft.com /td SHA256 /dlib $dlib /dmdf $metadata $File
if ($LASTEXITCODE -ne 0) { Skip "signtool failed (exit $LASTEXITCODE)." }
exit 0
