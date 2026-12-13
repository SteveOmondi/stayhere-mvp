namespace StayHere.Domain.Services;

/// <summary>
/// Derives a human-readable <see cref="Entities.Property.PropertyCode"/> from a building
/// name, so it can double as the base of the listing codes under it, which in turn double
/// as the M-Pesa AccountReference/BillRefNumber for payment routing (see
/// PaymentsService's StkPushFunctions/C2bFunctions). Pure and dependency-free - the
/// collision-retry loop that actually assigns a final, unique code lives in
/// EfPropertyRepository, since only it knows what codes already exist.
///
/// Rule (confirmed with the product owner): a 2-word building name takes the first 3
/// letters of each word (e.g. "Kasa Flats" -&gt; "KasFla"); a 3+-word name takes the first 2
/// letters of every word (e.g. "The Grand Towers" -&gt; "ThGrTo"). A single-word name isn't
/// covered by either rule as given, so it falls back to the first 6 letters of that one
/// word (e.g. "Dangeon" -&gt; "Dangeo") to land on the same ~6-character target length as
/// the two explicit rules - this one case is our own addition, not directly confirmed.
///
/// Capped at <see cref="MaxLength"/> (8) characters: ListingCode is built as
/// "{PropertyCode}_{seq:D3}", and Safaricom's STK Push AccountReference has a hard 12-char
/// limit - 8 + 1 ('_') + 3 digits = 12 exactly, so the same code can be used verbatim for
/// both STK and C2B with no silent truncation risk.
/// </summary>
public static class PropertyCodeGenerator
{
    public const int MaxLength = 8;

    /// <summary>
    /// Derives the base (pre-collision-suffix) code. Returns null for degenerate input
    /// (empty, or no letters at all after stripping punctuation/digits) so the caller can
    /// fall back to the legacy "P{nnnn}" sequential scheme instead.
    /// </summary>
    public static string? DeriveInitials(string? buildingName)
    {
        if (string.IsNullOrWhiteSpace(buildingName)) return null;

        var words = buildingName
            .Split([' ', '-', '_', '\'', '.'], StringSplitOptions.RemoveEmptyEntries)
            .Select(StripToLetters)
            .Where(w => w.Length > 0)
            .ToList();

        if (words.Count == 0) return null;

        string code = words.Count switch
        {
            1 => Chunk(words[0], 6),
            2 => Chunk(words[0], 3) + Chunk(words[1], 3),
            _ => string.Concat(words.Select(w => Chunk(w, 2))),
        };

        return code.Length > MaxLength ? code[..MaxLength] : code;
    }

    private static string StripToLetters(string word) =>
        new(word.Where(char.IsLetter).ToArray());

    /// <summary>Takes up to <paramref name="n"/> letters from the front of
    /// <paramref name="word"/> and capitalizes just the first of THOSE letters, lowercasing
    /// the rest - applied per word-chunk, so "KASA" + "FLATS" still yields "Kas"+"Fla", not
    /// "KAS"+"FLA" or "Kasa"+"Flats".</summary>
    private static string Chunk(string word, int n)
    {
        var take = word.Length >= n ? word[..n] : word;
        if (take.Length == 0) return take;
        return char.ToUpperInvariant(take[0]) + take[1..].ToLowerInvariant();
    }
}
