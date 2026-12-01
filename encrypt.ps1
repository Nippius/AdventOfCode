# Encrypt input data and problem information

try
{
    $7ZipExecutablePath = Get-Command '7z.exe' -ErrorAction Stop
}catch{
    Write-Error "7Zip not found"
    exit 1
}

$ZipPassword = $Env:AoCZipPassword
$parallelProcesses = [System.Collections.Generic.List[System.Diagnostics.Process]]::new()

if ([string]::IsNullOrEmpty($ZipPassword)) { Write-Error "Zip password not defined"; exit 1}

$filesToZip = Get-ChildItem -Include ('input.txt', 'problem.txt') -r
foreach ($fileToZip in $filesToZip) {
    
    $zipedFile = Join-Path $fileToZip.DirectoryName "$($fileToZip.BaseName).zip"

    if (($fileToZip.Length -eq 0) -or (Test-Path $zipedFile)) {
        Write-Host "[$fileToZip] Empty or encrypted file already exists. Skipped."
        continue
    }

    $7ZipArgs = @(
        "a",
        "-tzip",
        "`"$zipedFile`"",
        "`"$($fileToZip.FullName)`"",
        "-mx9",
        "-p$($ZipPassword)"
    )

    $p = Start-Process $7ZipExecutablePath -ArgumentList $7ZipArgs -PassThru -WindowStyle 'Hidden'
    $parallelProcesses.Add($p)
}

$parallelProcesses | Wait-Process -Timeout 300

# TODO check exit code of each process for errors