# BarryAssistant

Voice assistant ("Barry") with live speech-to-text, text-to-speech and pluggable intent classification
(rule-based, Azure OpenAI or Groq). Restructured into layers so each concern can grow independently.

## Architecture

```
src/
  BarryAssistant.Domain          Pure model + rules: ChatScenario, ConversationFlow (state machine), IntentLabels
  BarryAssistant.Application     Use cases + interfaces: ConversationService, intent recognizers, prompt builder,
                                 ISpeechService / ILlmClient / IScenarioRepository
  BarryAssistant.Infrastructure  Implementations: Azure Speech, Azure OpenAI + Groq clients, resilience decorator,
                                 JSON scenario repository, strongly typed settings, DI registration
  BarryAssistant.Wpf             Presentation (MVVM): App (composition root), MainViewModel, MainWindow.xaml
tests/
  BarryAssistant.Tests           xUnit tests for the state machine, recognizers and prompt builder
```

Dependency direction: `Wpf -> Infrastructure -> Application -> Domain`. Nothing in Domain/Application references
WPF, Azure SDKs or HTTP.

Key design points:

- **MVVM**: the window's code-behind only wires lifetime events and scrolls the chat. The voice loop lives in
  `ConversationService`; the view model implements `IConversationObserver` and exposes bindable state and commands.
- **LLM isolation**: `ILlmClient` has two implementations (`AzureOpenAiLlmClient`, `GroqLlmClient`) sharing one
  OpenAI-compatible base. `ResilientLlmClient` is the single place for timeouts, retries and error translation.
  Prompts live in `IntentPromptBuilder`; model settings (temperature, max tokens, ...) live in configuration.
  Any LLM failure falls back to `RuleBasedIntentRecognizer`.
- **Configuration**: strongly typed options, validated at startup by `ConfigurationValidator`.

## Configuration and secrets

No secret is stored in source. Settings are layered (later wins):

1. `appsettings.json` - committed, contains only non-secret defaults
2. `appsettings.Local.json` - git-ignored, secrets for this machine (copy from `appsettings.example.json`)
3. .NET user-secrets - `./tools/Set-UserSecrets.ps1`
4. Environment variables with prefix `BARRY_` (use `__` for nesting)

| Setting | Environment variable | Used when |
|---|---|---|
| `Speech:Key` (secret) | `BARRY_Speech__Key` | always |
| `Speech:Region` | `BARRY_Speech__Region` | always (default `centralindia`) |
| `Intent:Provider` | `BARRY_Intent__Provider` | `RuleBased` (default), `AzureOpenAI` or `Groq` |
| `AzureOpenAI:Endpoint` | `BARRY_AzureOpenAI__Endpoint` | provider `AzureOpenAI` |
| `AzureOpenAI:ApiKey` (secret) | `BARRY_AzureOpenAI__ApiKey` | provider `AzureOpenAI` |
| `AzureOpenAI:DeploymentName` | `BARRY_AzureOpenAI__DeploymentName` | provider `AzureOpenAI` |
| `Groq:ApiKey` (secret) | `BARRY_Groq__ApiKey` | provider `Groq` |
| `Llm:TimeoutSeconds`, `Llm:MaxRetries` | `BARRY_Llm__TimeoutSeconds` ... | LLM providers |

## Run

Requirements: Windows 10/11, Visual Studio 2022 17.8+ (or the .NET 8 SDK), a microphone and speakers.

```powershell
copy src\BarryAssistant.Wpf\appsettings.example.json src\BarryAssistant.Wpf\appsettings.Local.json   # then fill in the keys
dotnet run --project src\BarryAssistant.Wpf
dotnet test
```

To use an LLM, set `"Intent": { "Provider": "AzureOpenAI" }` (or `"Groq"`) in `appsettings.Local.json`.

## Security note

Rotate any key that has ever been pasted into chat, source control or screenshots.
