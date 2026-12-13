using Microsoft.Extensions.Logging;
using StayHere.Application.Common.Interfaces;

namespace StayHere.Infrastructure.AiAgent;

/// <summary>
/// The actual <see cref="IChatService"/> registered in DI. Tries Claude first and only falls
/// through to Groq if Claude fails outright.
///
/// Claude was made primary (previously Groq was) after a live timing breakdown of a single chat
/// turn showed Groq's free/on-demand tier capping out at 8,000 tokens-per-minute - on anything
/// past the very first tool-calling iteration of a turn (once prior tool results are back in the
/// context), nearly every Groq call was hitting a 429 and immediately failing over anyway, so
/// Groq was "primary" in name only: in practice the turn was paying for a Groq round-trip AND a
/// Claude round-trip on almost every iteration. Going straight to Claude removes the wasted Groq
/// leg entirely for accounts on this same tier. Groq remains a real fallback (cheaper/faster when
/// it isn't rate-limited, and a second independent vendor if Anthropic itself has an outage), not
/// vestigial - this is a tier/traffic-shape call, not a verdict that Groq is categorically worse.
///
/// Mirrors the exact fallback shape FloorPlanAnalysisFallbackService already uses for a different
/// vendor-outage scenario - try the next provider on ANY exception, not just rate-limit-shaped
/// ones, since a real Claude outage should fail over just as readily as a quota.
///
/// Only if BOTH providers fail does this ever return a user-facing apology instead of throwing - a
/// genuine "every available AI provider is down" is rare enough, and a chat reply is conversational
/// UI, not an API contract, so a 200 with an honest "try again" beats a 500 that a chat page's
/// generic catch-all can't tell apart from any other kind of bug.
/// </summary>
public class ChatServiceFallbackService : IChatService
{
    private readonly ClaudeChatService _primary;
    private readonly GroqChatService _fallback;
    private readonly ILogger<ChatServiceFallbackService> _logger;

    public ChatServiceFallbackService(ClaudeChatService primary, GroqChatService fallback, ILogger<ChatServiceFallbackService> logger)
    {
        _primary = primary;
        _fallback = fallback;
        _logger = logger;
    }

    public async Task<string> GenerateResponseAsync(
        string prompt,
        int maxTokens = 1000,
        double temperature = 0.7,
        CancellationToken cancellationToken = default,
        string? systemPrompt = null)
    {
        try
        {
            return await _primary.GenerateResponseAsync(prompt, maxTokens, temperature, cancellationToken, systemPrompt);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Claude chat failed - falling back to Groq");
            try
            {
                return await _fallback.GenerateResponseAsync(prompt, maxTokens, temperature, cancellationToken, systemPrompt);
            }
            catch (Exception ex2)
            {
                _logger.LogError(ex2, "Groq fallback also failed - degrading gracefully");
                return "Sage is having trouble responding right now - please try again shortly.";
            }
        }
    }

    public async Task<ChatCompletionResult> GenerateWithToolsAsync(
        IReadOnlyList<ChatMessage> messages,
        IReadOnlyList<ChatToolDefinition> tools,
        int maxTokens = 1000,
        double temperature = 0.7,
        CancellationToken cancellationToken = default,
        string? forcedToolName = null)
    {
        try
        {
            return await _primary.GenerateWithToolsAsync(messages, tools, maxTokens, temperature, cancellationToken, forcedToolName);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Claude tool-call chat failed - falling back to Groq");
            try
            {
                // forcedToolName is intentionally dropped on the fallback leg - a forced tool is a
                // best-effort grounding nudge, not a correctness requirement, so there's no need to
                // risk the second provider rejecting the whole request over it (see AiAgentService's
                // own comment on why Groq's forced tool_choice was abandoned as unsafe there).
                return await _fallback.GenerateWithToolsAsync(messages, tools, maxTokens, temperature, cancellationToken);
            }
            catch (Exception ex2)
            {
                _logger.LogError(ex2, "Groq tool-call fallback also failed - degrading gracefully");
                return new ChatCompletionResult(
                    "Sage is having trouble responding right now - please try again shortly.", null);
            }
        }
    }
}
