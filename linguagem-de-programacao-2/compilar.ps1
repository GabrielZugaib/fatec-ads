# Compila todos os projetos com o compilador que ja vem no Windows, sem Visual Studio.
# Uso: powershell -ExecutionPolicy Bypass -File compilar.ps1
# Os executaveis saem em <projeto>/bin/. O 04-triangulo e .NET 8 (precisa do SDK: dotnet run).
$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$falhas = 0

foreach ($proj in Get-ChildItem $raiz -Recurse -Filter *.csproj) {
    $xml = [xml](Get-Content $proj.FullName -Raw -Encoding UTF8)
    if ($xml.Project.Sdk) { Write-Host "PULADO  $($proj.BaseName) (.NET 8)"; continue }
    $pasta = $proj.DirectoryName
    $saida = Join-Path $pasta 'bin'
    $obj = Join-Path $pasta 'obj'
    New-Item -ItemType Directory -Force $saida, $obj | Out-Null
    $nome = $xml.Project.PropertyGroup.AssemblyName | Where-Object { $_ } | Select-Object -First 1
    $ns = $xml.Project.PropertyGroup.RootNamespace | Where-Object { $_ } | Select-Object -First 1
    $itens = $xml.Project.ItemGroup

    $argumentos = @('/nologo', '/utf8output', '/codepage:65001', '/target:winexe', "/out:$saida\$nome.exe")
    foreach ($r in $itens.Reference.Include) {
        if ($r -and $r -ne 'System.Net.Http') { $argumentos += "/reference:$r.dll" }
    }
    foreach ($r in $itens.EmbeddedResource.Include) {
        if (-not $r) { continue }
        $res = Join-Path $obj ("$ns." + ($r -replace '\\', '.' -replace '\.resx$', '.resources'))
        Push-Location (Split-Path (Join-Path $pasta $r))
        $leitor = New-Object System.Resources.ResXResourceReader (Join-Path $pasta $r)
        $escritor = New-Object System.Resources.ResourceWriter $res
        foreach ($e in $leitor) { $escritor.AddResource($e.Key, $e.Value) }
        $escritor.Close(); $leitor.Close(); Pop-Location
        $argumentos += "/resource:$res"
    }
    $argumentos += $itens.Compile.Include | Where-Object { $_ } | ForEach-Object { Join-Path $pasta $_ }
    $saidaCsc = & $csc $argumentos 2>&1
    if ($LASTEXITCODE) { $falhas++; Write-Host "FALHOU  $nome"; $saidaCsc | Where-Object { $_ -match 'error' } | Select-Object -First 8 }
    else {
        if (Test-Path "$pasta\App.config") { Copy-Item "$pasta\App.config" "$saida\$nome.exe.config" }
        Write-Host "OK      $nome"
    }
}
exit $falhas
