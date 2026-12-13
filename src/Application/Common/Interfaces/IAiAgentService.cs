using StayHere.Application.AiAgent.Models;

namespace StayHere.Application.Common.Interfaces;

public interface IAiAgentService
{
    /// <summary>
    /// <paramref name="callerUserId"/> comes only from the caller's verified JWT (never from
    /// request-body JSON) and scopes any "my applications"/"my payments"-style tool call to that
    /// caller alone. Null for anonymous/unauthenticated chat (personal tools simply return nothing).
    /// </summary>
    Task<AgentChatResponse> ChatAsync(AgentChatRequest request, Guid? callerUserId = null, CancellationToken cancellationToken = default);

    Task<AgentRecommendResponse> RecommendAsync(AgentRecommendRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<string, object>> GetKnowledgeBaseStatusAsync(CancellationToken cancellationToken = default);

    Task<AgentListingSearchResponse> SearchListingsAsync(AgentListingSearchRequest request, CancellationToken cancellationToken = default);

    /// <summary>Lists the caller's own past conversations, newest first. callerUserId comes only
    /// from the verified JWT, same as ChatAsync.</summary>
    Task<IReadOnlyList<AgentConversationSummaryDto>> ListConversationsAsync(Guid callerUserId, CancellationToken cancellationToken = default);

    /// <summary>Fetches one conversation's full replayable history - returns null if it doesn't
    /// exist OR doesn't belong to callerUserId (the two look identical to the caller, which is the
    /// point: no way to tell "not found" apart from "not yours").</summary>
    Task<AgentConversationDetailDto?> GetConversationAsync(Guid callerUserId, string conversationId, CancellationToken cancellationToken = default);

    /// <summary>Lists a SPECIFIC customer's conversations (by their auth UserId), newest first -
    /// the cross-customer counterpart to ListConversationsAsync, for support/review use rather
    /// than self-service. Any authenticated caller with a recognized role may call this (no
    /// same-user check) - that authorization boundary lives entirely in the Function's
    /// [Authorize(...)] attribute, not here.</summary>
    Task<IReadOnlyList<AgentCustomerConversationSummaryDto>> ListConversationsForCustomerAsync(
        Guid userId, DateTime since, int limit, CancellationToken cancellationToken = default);

    /// <summary>Fetches one conversation's full replayable history by id alone - unlike
    /// GetConversationAsync, this does NOT check who the conversation belongs to (see the
    /// authorization note on ListConversationsForCustomerAsync above). Returns null only if the
    /// conversation doesn't exist at all.</summary>
    Task<AgentConversationDetailDto?> GetConversationMessagesAsync(string conversationId, CancellationToken cancellationToken = default);
}
