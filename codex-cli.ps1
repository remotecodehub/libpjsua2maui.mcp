# Script para iniciar o Codex com Magnitude
Write-Host "Iniciando Codex com o modelo Gemma 4 via Magnitude..." -ForegroundColor Cyan

# Executa o comando do Codex
codex -c model_provider=magnitude --model magnitude-local/hf:unsloth/gemma-4-12B-it-qat-GGUF/gemma-4-12B-it-qat-UD-Q4_K_XL.gguf

# Mantém a janela aberta caso ocorra algum erro (opcional)
if ($LASTEXITCODE -ne 0) {
    Write-Host "O Codex fechou com um erro. Pressione qualquer tecla para fechar esta janela." -ForegroundColor Red
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
}# Script para iniciar o Codex com Magnitude
Write-Host "Iniciando Codex com o modelo Gemma 4 via Magnitude..." -ForegroundColor Cyan

# Executa o comando do Codex
codex -c model_provider=magnitude --model magnitude-local/hf:unsloth/gemma-4-12B-it-qat-GGUF/gemma-4-12B-it-qat-UD-Q4_K_XL.gguf

# Mantém a janela aberta caso ocorra algum erro (opcional)
if ($LASTEXITCODE -ne 0) {
    Write-Host "O Codex fechou com um erro. Pressione qualquer tecla para fechar esta janela." -ForegroundColor Red
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
}