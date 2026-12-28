[CmdletBinding()]
param(
	[string]$Version,
	[switch]$PortableOnly
)

$ErrorActionPreference = 'Stop'
$repositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$projectPath = Join-Path $repositoryRoot 'Crossword Manager\Crossword Manager.csproj'
$releaseDirectory = Join-Path $repositoryRoot 'artifacts\release'
$publishDirectory = Join-Path $releaseDirectory 'publish'
$portableDirectory = Join-Path $releaseDirectory 'portable'

if ([string]::IsNullOrWhiteSpace($Version))
{
	[xml]$project = Get-Content -LiteralPath $projectPath -Raw
	$versionNode = $project.SelectSingleNode('/Project/PropertyGroup/Version')
	if ($null -eq $versionNode -or [string]::IsNullOrWhiteSpace($versionNode.InnerText))
	{
		throw 'Version was not supplied and no Version property was found in the project file.'
	}
	$Version = $versionNode.InnerText.Trim()
}

$Version = $Version.Trim()
if ($Version.StartsWith('v', [StringComparison]::OrdinalIgnoreCase))
{
	$Version = $Version.Substring(1)
}
if ($Version -notmatch '^\d+\.\d+\.\d+(?:-[0-9A-Za-z.-]+)?$')
{
	throw "Version '$Version' must use the form 1.2.3 or 1.2.3-preview.1."
}

$msbuildCommand = Get-Command MSBuild.exe -ErrorAction SilentlyContinue
$msbuildPath = if ($null -ne $msbuildCommand) { $msbuildCommand.Source } else { $null }
if ([string]::IsNullOrWhiteSpace($msbuildPath))
{
	$vswherePath = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
	if (Test-Path -LiteralPath $vswherePath)
	{
		$visualStudioPath = & $vswherePath -latest -products '*' -requires Microsoft.Component.MSBuild -property installationPath
		if (-not [string]::IsNullOrWhiteSpace($visualStudioPath))
		{
			$candidate = Join-Path $visualStudioPath 'MSBuild\Current\Bin\MSBuild.exe'
			if (Test-Path -LiteralPath $candidate)
			{
				$msbuildPath = $candidate
			}
		}
	}
	if ([string]::IsNullOrWhiteSpace($msbuildPath))
	{
		$visualStudioRoot = Join-Path $env:ProgramFiles 'Microsoft Visual Studio'
		if (Test-Path -LiteralPath $visualStudioRoot)
		{
			$candidates = Get-ChildItem -LiteralPath $visualStudioRoot -Directory | ForEach-Object {
				Get-ChildItem -LiteralPath $_.FullName -Directory | ForEach-Object {
					Join-Path $_.FullName 'MSBuild\Current\Bin\MSBuild.exe'
				}
			}
			$msbuildPath = $candidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
		}
	}
}
if ([string]::IsNullOrWhiteSpace($msbuildPath))
{
	throw 'MSBuild was not found. Install Visual Studio or Visual Studio Build Tools with the .NET desktop build tools.'
}

$innoCompiler = $null
if (-not $PortableOnly)
{
	$innoCommand = Get-Command ISCC.exe -ErrorAction SilentlyContinue
	if ($null -ne $innoCommand)
	{
		$innoCompiler = $innoCommand.Source
	}
	else
	{
		$innoCandidates = @(
			(Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe'),
			(Join-Path $env:ProgramFiles 'Inno Setup 6\ISCC.exe')
		)
		$innoCompiler = $innoCandidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
	}
	if ([string]::IsNullOrWhiteSpace($innoCompiler))
	{
		throw 'Inno Setup 6 was not found. Install it to build the installer, or use -PortableOnly to build just the portable ZIP.'
	}
}

if (Test-Path -LiteralPath $releaseDirectory)
{
	Remove-Item -LiteralPath $releaseDirectory -Recurse -Force
}
New-Item -ItemType Directory -Path $publishDirectory -Force | Out-Null
New-Item -ItemType Directory -Path $portableDirectory -Force | Out-Null

$publishArguments = @(
	$projectPath,
	'-restore',
	'-target:Publish',
	'-property:Configuration=Release',
	'-property:RuntimeIdentifier=win-x64',
	'-property:SelfContained=true',
	'-property:PublishSingleFile=false',
	"-property:PublishDir=$publishDirectory",
	"-property:Version=$Version"
)
& $msbuildPath @publishArguments
if ($LASTEXITCODE -ne 0)
{
	throw "MSBuild publish failed with exit code $LASTEXITCODE."
}

$requiredFiles = @(
	'Crossword Manager.exe',
	'appsettings.json',
	'CluesReference\clue reference.csv',
	'Dictionaries\index.aff',
	'Dictionaries\index.dic',
	'Hunspellx64.dll',
	'Hunspellx86.dll',
	'tessdata\eng.traineddata'
)
foreach ($requiredFile in $requiredFiles)
{
	if (-not (Test-Path -LiteralPath (Join-Path $publishDirectory $requiredFile) -PathType Leaf))
	{
		throw "Required runtime file was not published: $requiredFile"
	}
}

Copy-Item -Path (Join-Path $publishDirectory '*') -Destination $portableDirectory -Recurse -Force
$portableReadme = @'
Crossword Manager - Portable Edition

Extract all files from this archive to a writable folder, then run Crossword Manager.exe.
Keep the extracted files together; the app needs its bundled libraries and OCR data.

User settings and the editable clue-reference database are stored under the current Windows user's Local AppData folder, not in this portable folder.
'@
Set-Content -LiteralPath (Join-Path $portableDirectory 'PORTABLE-README.txt') -Value $portableReadme -Encoding UTF8

$portableArchive = Join-Path $releaseDirectory "CrosswordManager-Portable-$Version-win-x64.zip"
Compress-Archive -Path (Join-Path $portableDirectory '*') -DestinationPath $portableArchive -CompressionLevel Optimal
Write-Host "Created portable package: $portableArchive"

if (-not $PortableOnly)
{
	$installerScript = Join-Path $PSScriptRoot 'CrosswordManager.iss'
	$compilerArguments = @(
		"/DAppVersion=$Version",
		"/DPublishDir=$publishDirectory",
		"/O$releaseDirectory",
		$installerScript
	)
	& $innoCompiler @compilerArguments
	if ($LASTEXITCODE -ne 0)
	{
		throw "Inno Setup compilation failed with exit code $LASTEXITCODE."
	}
	Write-Host "Created installer in: $releaseDirectory"
}
