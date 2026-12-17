<#
.SYNOPSIS
  Stores the Barry secrets in the .NET user-secrets store (outside the repository).
.EXAMPLE
  ./tools/Set-UserSecrets.ps1 -SpeechKey "<key>" -AzureOpenAiEndpoint "https://<res>.openai.azure.com/" -AzureOpenAiApiKey "<key>" -GroqApiKey "<key>"
#>
param(
    [Parameter(Mandatory = $true)][string]$SpeechKey,
    [string]$AzureOpenAiEndpoint,
    [string]$AzureOpenAiApiKey,
    [string]$GroqApiKey
)

$project = Join-Path $PSScriptRoot '..\src\BarryAssistant.Wpf\BarryAssistant.Wpf.csproj'

dotnet user-secrets set "Speech:Key" $SpeechKey --project $project

if ($AzureOpenAiEndpoint) { dotnet user-secrets set "AzureOpenAI:Endpoint" $AzureOpenAiEndpoint --project $project }
if ($AzureOpenAiApiKey)   { dotnet user-secrets set "AzureOpenAI:ApiKey"   $AzureOpenAiApiKey   --project $project }
if ($GroqApiKey)          { dotnet user-secrets set "Groq:ApiKey"          $GroqApiKey          --project $project }

Write-Host "Secrets stored. Run: dotnet user-secrets list --project $project"
