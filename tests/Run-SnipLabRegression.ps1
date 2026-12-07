param(
    [string]$SourceDirectory = (Join-Path $PSScriptRoot '..\Source'),

    [switch]$TestClipboard,

    [ValidateSet('Smoke', 'Regression', 'Full')]
    [string]$Suite = 'Regression',

    [string]$ReportDirectory = (Join-Path $PSScriptRoot '..\test-results')
)

$ErrorActionPreference = 'Stop'
$source = (Resolve-Path -LiteralPath $SourceDirectory).Path
$compiler = Join-Path $env:SystemRoot 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    $compiler = Join-Path $env:SystemRoot 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (-not (Test-Path -LiteralPath $compiler)) {
    throw 'The Windows .NET Framework 4.x compiler is unavailable.'
}

$inputs = foreach ($name in 'QA-Snip.cs', 'Slack.cs', 'AppInfo.cs') {
    (Resolve-Path -LiteralPath (Join-Path $source $name)).Path
}
$test = Join-Path $PSScriptRoot 'SnipLabRegression.cs'
$nonfunctional = Join-Path $PSScriptRoot 'SnipLabNonFunctional.cs'
New-Item -ItemType Directory -Path $ReportDirectory -Force | Out-Null
$reportPath = Join-Path $ReportDirectory ($Suite.ToLowerInvariant() + '.log')
$output = Join-Path ([IO.Path]::GetTempPath()) ("SnipLabRegression-" + [guid]::NewGuid() + ".exe")
$windows = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion'
Write-Host ("Windows {0} build {1}.{2} ({3})" -f $windows.DisplayVersion, $windows.CurrentBuild,
    $windows.UBR, $windows.EditionID)

try {
    & $compiler /nologo /target:exe /main:SnipLabRegression "/out:$output" `
        /reference:System.Windows.Forms.dll /reference:System.Drawing.dll `
        /reference:System.Web.Extensions.dll @inputs $test $nonfunctional
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    $testArguments = @()
    if ($Suite -eq 'Smoke') { $testArguments += '--smoke' }
    if ($Suite -eq 'Full') { $testArguments += '--nonfunctional' }
    if ($TestClipboard) { $testArguments += '--clipboard' }
    $runOutput = & $output @testArguments
    $testExitCode = $LASTEXITCODE
    $runOutput | Tee-Object -FilePath $reportPath
    $passes = @($runOutput | Where-Object { $_ -like 'PASS *' }).Count
    $failures = @($runOutput | Where-Object { $_ -like 'FAIL *' }).Count
    [ordered]@{
        suite = $Suite
        timestampUtc = [DateTime]::UtcNow.ToString('o')
        windows = "$($windows.DisplayVersion) $($windows.CurrentBuild).$($windows.UBR)"
        sourceHashes = @(Get-FileHash -LiteralPath $inputs | Select-Object Hash, @{Name='File';Expression={Split-Path $_.Path -Leaf}})
        passed = $passes
        failed = $failures
        exitCode = $testExitCode
        clipboard = [bool]$TestClipboard
    } | ConvertTo-Json -Depth 4 | Set-Content (Join-Path $ReportDirectory ($Suite.ToLowerInvariant() + '.json'))
    exit $testExitCode
} finally {
    if (Test-Path -LiteralPath $output) { Remove-Item -LiteralPath $output }
}
