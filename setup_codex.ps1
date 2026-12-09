# 1. Set the Environment Variable
[Environment]::SetEnvironmentVariable("MAGNITUDE_API_KEY", "9752122ddab3e6fcb3ed70241d368d000683e3d6ccd7336876d47392c5537247", "User")

# 2. Determine Configuration Path
$codexHome = if ($env:CODEX_HOME) { $env:CODEX_HOME } else { Join-Path $env:USERPROFILE ".codex" }
$configFile = Join-Path $codexHome "config.toml"

# 3. Create directories if they don't exist
if (!(Test-Path $codexHome)) { New-Item -ItemType Directory -Force -Path $codexHome }
$dir = Split-Path $configFile
if (!(Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir }

# 4. Read and Merge Configuration
if (Test-Path $configFile) {
    $content = Get-Content $configFile -Raw
} else {
    $content = ""
}

# Define Magnitude specific settings
$newProvider = 'model_provider = "magnitude"'
$newModel = 'model = "magnitude-local/hf:unsloth/gemma-4-12B-it-qat-GGUF/gemma-4-12B-it-qat-UD-Q4_K_XL.gguf"'
$newContext = 'model_context_window = 262144'
$newMaxOutput = 'model_max_output_tokens = 32768'

# Replace or append top-level keys
if ($content -match 'model_provider\s*=') { $content = $content -replace 'model_provider\s*=.*', $newProvider }
else { $content += "`n$newProvider" }

if ($content -match 'model\s*=') { $content = $content -replace 'model\s*=.*', $newModel }
else { $content += "`n$newModel" }

if ($content -match 'model_context_window\s*=') { $content = $content -replace 'model_context_window\s*=.*', $newContext }
else { $content += "`n$newContext" }

if ($content -match 'model_max_output_tokens\s*=') { $content = $content -replace 'model_max_output_tokens\s*=.*', $newMaxOutput }
else { $content += "`n$newMaxOutput" }

# Append the Magnitude provider block if it doesn't exist
$magnitudeBlock = @"

[model_providers.magnitude]
name = "Magnitude"
base_url = "http://localhost:10100/inference/v1/proxies/codex"
wire_api = "responses"
env_key = "MAGNITUDE_API_KEY"
"@

if ($content -notmatch '\[model_providers\.magnitude\]') {
    $content += "`n$magnitudeBlock"
}

# Write the file back
$content | Set-Content $configFile -Encoding utf8
Write-Host "Configuration successfully merged into $configFile" -ForegroundColor Green
Write-Host "Please restart your terminal for the environment variable to take effect." -ForegroundColor Yellow