# Decrypt input data and problem information

try
{
    $7ZipExecutablePath = Get-Command '7z.exe' -ErrorAction Stop
}catch{
    Write-Error "7Zip not found"
    exit 1
}

$ZipPassword = $Env:AoCZipPassword
$parallelProcesses = [System.Collections.Generic.List[System.Diagnostics.Process]]::new()

if ([string]::IsNullOrEmpty($ZipPassword)) { Write-Error "Zip password not defined" }

$filesToUnzip = Get-ChildItem -Include ('input.zip', 'problem.zip') -r
foreach ($fileToUnzip in $filesToUnzip) {

    $7ZipArgs = @(
        "e",
        "-o`"$($fileToUnzip.DirectoryName)`""
        "`"$($fileToUnzip.FullName)`"",
        "-aoa"
        "-p$($ZipPassword)"
    )

    $p = Start-Process $7ZipExecutablePath -ArgumentList $7ZipArgs -PassThru -WindowStyle 'Hidden'

    $parallelProcesses.Add($p)
}

$parallelProcesses | Wait-Process -Timeout 300

# TODO check exit code of each process for errors