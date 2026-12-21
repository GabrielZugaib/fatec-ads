# Testa as regras e abre cada tela uma vez. Rode depois do compilar.ps1.
$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $MyInvocation.MyCommand.Path
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
[System.Threading.Thread]::CurrentThread.CurrentCulture = 'pt-BR'
$script:erros = 0; $script:total = 0
function Confere($nome, $veio, $esperado) {
    $script:total++
    if ("$veio" -cne "$esperado") { $script:erros++; Write-Host "ERRO  $nome : veio '$veio', esperado '$esperado'" }
}
function Carrega($caminho) { [Reflection.Assembly]::LoadFrom((Join-Path $raiz $caminho)) }
$tudo = [Reflection.BindingFlags]'Instance,Static,Public,NonPublic'

$imc = (Carrega '03-imc\PIMC\bin\PIMC.exe').GetType('PIMC.CalculadoraImc')
Confere 'imc 70kg 1,75m' ([math]::Round($imc::Calcular(70, 1.75), 1)) 22.9
foreach ($c in @(18.49, 'MAGREZA'), @(18.5, 'NORMAL'), @(24.95, 'NORMAL'), @(25, 'SOBREPESO'), @(29.95, 'SOBREPESO'), @(30, 'OBESIDADE'), @(39.95, 'OBESIDADE'), @(40, 'OBESIDADE GRAVE')) {
    Confere "faixa $($c[0])" ($imc::Classificar($c[0]) -split ',')[0] $c[1]
}

Add-Type -Path (Join-Path $raiz '04-triangulo\WinFormsApp1\Triangulo.cs')
$t = [WinFormsApp1.Triangulo]
Confere 'equilatero' $t::Classificar(3, 3, 3) 'Equilátero'
Confere 'isosceles' $t::Classificar(3, 3, 5) 'Isósceles'
Confere 'escaleno' $t::Classificar(3, 4, 5) 'Escaleno'
Confere 'nao fecha' $t::Classificar(1, 2, 3) ''
Confere 'negativo' $t::Classificar(-3, -3, -3) ''

$f = (Carrega '05-metodos-de-string\PTesteMetodos\bin\PTesteMetodos.exe').GetType('PTesteMetodos.Frases')
Confere 'meio' $f::InserirNoMeio('casa', '**') 'ca**sa'
Confere 'remover' $f::RemoverOcorrencias('banana', 'an') 'ba'
Confere 'remover vazio' $f::RemoverOcorrencias('banana', '') 'banana'
Confere 'inverter' $f::Inverter('abc') 'cba'
Confere 'numericos' $f::ContarNumericos('a1b22') 3
Confere 'letras' $f::ContarLetras('a1 b22') 2
Confere 'espaco' $f::PrimeiroEspaco('oi mundo') 3
Confere 'sem espaco' $f::PrimeiroEspaco('oi') 0
$r = New-Object Random 1
$s = 1..500 | ForEach-Object { $f::Sortear($r, 1, 3) } | Sort-Object -Unique
Confere 'sorteio inclui os dois extremos' ($s -join ',') '1,2,3'

$a = Carrega '06-classes\PClasses\bin\PClasses.exe'
$h = $a.CreateInstance('PClasses.Horista')
foreach ($p in @('SalarioHora', [double]20), @('NumeroHora', [double]160), @('DiasFalta', 2), @('DataEntradaEmpresa', [DateTime]::Today.AddDays(-10))) {
    $h.GetType().GetProperty($p[0], $tudo).SetValue($h, $p[1], $null)
}
Confere 'horista salario' $h.GetType().GetMethod('SalarioBruto').Invoke($h, @()) 3200
Confere 'horista tempo menos faltas' $h.GetType().GetMethod('TempoTrabalho').Invoke($h, @()) 8

$a = Carrega '07-textos-mdi\Atividade7\bin\Atividade7.exe'
$x = $a.GetType('Atividade7.Textos')
Confere 'espacos' $x::ContarEspacos('a b c') 2
Confere 'letra R' $x::ContarLetra('Rato roeu', 'r') 2
Confere 'pares Rr' $x::ContarParesIguais('caRro  osso') 2
Confere 'H3' $x::SomaHarmonica(3).ToString('F2') '1,83'
Confere 'palindromo com acento' $x::EhPalindromo("Socorram-me, subi no ônibus em Marrocos!") $true
Confere 'nao palindromo' $x::EhPalindromo('fatec') $false
Confere 'vazio nao e palindromo' $x::EhPalindromo(' ,') $false
$p = $a.GetType('Atividade7.FolhaProducao')
Confere 'folha sem adicional' $p::SalarioBruto(1000, 99, 0) 1000
Confere 'folha 100' $p::SalarioBruto(1000, 100, 0) 1050
Confere 'folha 120' $p::SalarioBruto(1000, 120, 0) 1150
Confere 'folha 150' $p::SalarioBruto(1000, 150, 0) 1250
Confere 'folha teto' $p::SalarioBruto(8000, 100, 500) 7000
Confere 'folha passa do teto' $p::SalarioBruto(8000, 150, 500) 10500

# Abre cada tela fora da area visivel, so para provar que ela monta; as telas filhas abrem duas vezes pelo menu.
function Abre($exe, $tipo) {
    $asm = Carrega $exe
    $tela = $asm.CreateInstance($tipo)
    $tela.StartPosition = 'Manual'; $tela.Location = New-Object Drawing.Point -32000, -32000; $tela.ShowInTaskbar = $false
    $tela.Show(); [Windows.Forms.Application]::DoEvents()
    $tela
}
foreach ($c in @('01-volume\PVolume\bin\PVolume.exe', 'PVolume.Form1'), @('02-calculadora\Pcalc\bin\Pcalc.exe', 'Pcalc.FormCalculadora'),
    @('03-imc\PIMC\bin\PIMC.exe', 'PIMC.IMC'), @('06-classes\PClasses\bin\PClasses.exe', 'PClasses.frmHorista'),
    @('06-classes\PClasses\bin\PClasses.exe', 'PClasses.formmensalista'), @('08-matrizes\PMatrizes\bin\PMatrizes.exe', 'PMatrizes.Form1'),
    @('08-matrizes\PMatrizes\bin\PMatrizes.exe', 'PMatrizes.FormEx4'), @('08-matrizes\PMatrizes\bin\PMatrizes.exe', 'PMatrizes.FormEx5'),
    @('prova-vendas\Pvendas02\bin\Pvendas02.exe', 'Pvendas02.Form1'), @('projeto-final-ferramentas\PFerramenta\bin\PFerramenta.exe', 'PFerramenta.frmsobre')) {
    $tela = Abre $c[0] $c[1]; Confere "abre $($c[1])" $tela.Visible $true; $tela.Close()
}
foreach ($c in @('05-metodos-de-string\PTesteMetodos\bin\PTesteMetodos.exe', 'PTesteMetodos.Form1', 'FrmExercício2,FrmExercicio3,FrmExercicio4,FrmExercicio5'),
    @('07-textos-mdi\Atividade7\bin\Atividade7.exe', 'Atividade7.Form1', 'Form2,Form3,Form4,Form5')) {
    $tela = Abre $c[0] $c[1]
    $abrir = $tela.GetType().GetMethod('AbrirFilho', $tudo)
    foreach ($n in $c[2] -split ',') {
        $filha = $tela.GetType().Assembly.GetType($tela.GetType().Namespace + '.' + $n)
        1..2 | ForEach-Object { [void]$abrir.MakeGenericMethod($filha).Invoke($tela, @()) }
    }
    Confere "$($c[1]) abre cada filha uma vez so" $tela.MdiChildren.Count 4
    $tela.Close()
}

# Calculadora de ponta a ponta: limpar e somar com zero.
$tela = Abre '02-calculadora\Pcalc\bin\Pcalc.exe' 'Pcalc.FormCalculadora'
function Campo($tela, $nome) { $tela.GetType().GetField($nome, $tudo).GetValue($tela) }
(Campo $tela 'textnum1').Text = '7'; (Campo $tela 'textnum2').Text = '0'
(Campo $tela 'bmais').PerformClick()
Confere 'calculadora 7 + 0' (Campo $tela 'textresultado').Text '7'
$tela.Close()

Write-Host "$($script:total) testes, $($script:erros) erro(s)"
exit $script:erros
