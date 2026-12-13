namespace StayHere.Application.AiAgent.Models;

public record AgentChatRequest(
    string Query,
    string? ConversationId,
    int MaxTokens = 1000,
    double Temperature = 0.7);

public record AgentChatResponse(
    string Response,
    string ConversationId,
    IReadOnlyList<string> Sources,
    double Confidence,
    DateTime Timestamp,
    IReadOnlyList<AgentAttachment>? Attachments = null);

/// <summary>
/// Structured content the frontend can render richly alongside the plain-text reply - a listing
/// carousel, nearby-places list, or a next-step CTA button - built server-side from whichever
/// tools actually ran this turn. <see cref="Data"/> is the tool's own JSON result (already grounded,
/// already shaped for display), passed through as-is rather than re-modeled into a second DTO.
/// Type is one of: "listings" | "nearbyPlaces" | "nextStep".
/// </summary>
public record AgentAttachment(string Type, System.Text.Json.JsonElement Data);

/// <summary>Heuristic factors extracted from the user query (no client-supplied filters).</summary>
public record AgentExtractedIntent(
    string? Locations,
    int? MinBedrooms,
    int? MaxBedrooms,
    decimal? MaxPrice,
    decimal? MinPrice,
    string? PropertyTypeKeywords,
    string? AmenityKeywords,
    string NormalizedQuery);

public record AgentRecommendRequest(
    string Query,
    string? ConversationId,
    int MaxResults = 10,
    double Temperature = 0.7);

public record AgentRecommendedListingDto(
    Guid ListingId,
    string ListingCode,
    string Title,
    string? Description,
    string PropertyType,
    string Location,
    decimal Price,
    string PriceCurrency,
    int Bedrooms,
    int Bathrooms,
    bool Furnished,
    IReadOnlyList<string> Amenities,
    string ListingUrl,
    string? ImageUrl,
    double MatchScore);

public record AgentRecommendData(
    IReadOnlyList<AgentRecommendedListingDto> RecommendedListings,
    string? ConversationId,
    double Confidence,
    DateTime Timestamp,
    AgentExtractedIntent ExtractedIntent,
    bool UsedVectorSearch,
    bool UsedFallbackRanking);

public record AgentRecommendResponse(
    string Status,
    string Message,
    AgentRecommendData Data);

public record AgentListingSearchRequest(
    string? ListingId,
    string? ListingCode,
    string? Location,
    string? Amenity);

public record AgentListingSearchItemDto(
    Guid ListingId,
    string ListingCode,
    string Title,
    string PropertyType,
    string Location,
    decimal Price,
    IReadOnlyList<string> Amenities);

public record AgentListingSearchResponse(IReadOnlyList<AgentListingSearchItemDto> Listings);

/// <summary>One entry in a user's chat history list - a lightweight preview, not the full thread.</summary>
public record AgentConversationSummaryDto(string Id, string? Preview, DateTime CreatedAt, DateTime UpdatedAt);

/// <summary>One entry in a specific customer's chat history list (the cross-customer lookup, not
/// the self-service one above) - Title is derived on the fly from the conversation's first user
/// message (no stored title column exists), truncated to a short preview rather than returned in
/// full.</summary>
public record AgentCustomerConversationSummaryDto(string ConversationId, string? Title, DateTime CreatedAt, DateTime UpdatedAt);

public record AgentConversationMessageDto(string Role, string Content, DateTime Timestamp);

/// <summary>Full replayable thread for one conversation - tool-call plumbing messages are filtered
/// out, only the user/assistant text exchange a person actually typed or read is included.</summary>
public record AgentConversationDetailDto(
    string Id,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    IReadOnlyList<AgentConversationMessageDto> Messages);
