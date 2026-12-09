using System.Text.RegularExpressions;

namespace libpjsua2maui.mcp.Knowledge;

internal sealed record LifecycleAuditCandidate(
    LifecycleFactKind Kind,
    string Operation,
    int SourceIndex);

internal sealed record LifecycleAuditResult(
    IReadOnlyList<LifecycleFact> UnparsedFacts,
    int CandidatesDiscovered,
    int CandidatesMatched);

internal static class LifecycleInventoryAudit
{
    private static readonly Regex TokenPattern = new(@"[A-Za-z_][A-Za-z0-9_]*|::|->|[{}();=~.]", RegexOptions.CultureInvariant | RegexOptions.Compiled);

    public static LifecycleAuditResult Audit(
        PackageAcquisitionResult acquisition,
        PackageArtifact artifact,
        string content,
        FactProvenance provenance,
        IReadOnlyList<LifecycleFact> existingFacts)
    {
        var code = MaskCommentsAndStrings(content);
        var candidates = artifact.Kind == ArtifactKind.ManagedSource
            ? FindCandidates(TokenPattern.Matches(code).Cast<Match>().ToArray(), code)
            : FindNativeCandidates(code);
        var available = existingFacts
            .Where(fact => fact.Provenance?.ArtifactPath == artifact.RelativePath)
            .GroupBy(fact => (fact.Kind, fact.Operation ?? string.Empty), StringTupleComparer.Instance)
            .ToDictionary(group => group.Key, group => group.Count(), StringTupleComparer.Instance);
        var unparsed = new List<LifecycleFact>();
        var matched = 0;

        foreach (var candidate in candidates)
        {
            var key = (candidate.Kind, candidate.Operation);
            if (available.TryGetValue(key, out var count) && count > 0)
            {
                available[key] = count - 1;
                matched++;
                continue;
            }

            var sourceLine = LineNumberAt(content, candidate.SourceIndex);
            var subject = CreateSubject(artifact, code, candidate.SourceIndex, candidate.Operation);
            var located = WithSourceLocation(provenance, sourceLine);
            unparsed.Add(new LifecycleFact(
                acquisition.Manifest.Identity,
                subject,
                candidate.Kind,
                KnowledgeFactStatus.Unparsed,
                $"The independent lifecycle inventory found '{candidate.Operation}', but the primary extractor did not classify this occurrence.",
                located,
                KnowledgeConfidence.Strong,
                ownership: candidate.Kind is LifecycleFactKind.Ownership or LifecycleFactKind.Dependency
                    ? LifecycleOwnership.Unknown
                    : null,
                operation: candidate.Operation,
                lastProvenEdge: $"Independent source inventory -> {candidate.Operation}",
                missingEvidence: "The construct requires an explicit parser outcome or additional source evidence."));
        }

        return new LifecycleAuditResult(unparsed, candidates.Count, matched);
    }

    private static IReadOnlyList<LifecycleAuditCandidate> FindCandidates(
        IReadOnlyList<Match> tokens,
        string code)
    {
        var candidates = new List<LifecycleAuditCandidate>();
        var threadGuardLines = new HashSet<int>();
        for (var index = 0; index < tokens.Count; index++)
        {
            var token = tokens[index].Value;
            if (token.Equals("HandleRef", StringComparison.Ordinal) &&
                index + 2 < tokens.Count &&
                IsIdentifier(tokens[index + 1].Value) &&
                tokens[index + 2].Value == ";")
            {
                candidates.Add(new LifecycleAuditCandidate(LifecycleFactKind.Handle, "HandleRef field declaration", tokens[index].Index));
            }
            else if (token.Equals("HandleRef", StringComparison.Ordinal) &&
                     index > 0 &&
                     tokens[index - 1].Value == "new")
            {
                candidates.Add(new LifecycleAuditCandidate(LifecycleFactKind.Handle, "HandleRef initialization", tokens[index].Index));
            }

            if (token.Equals("swigCMemOwn", StringComparison.Ordinal))
            {
                if (index >= 1 && tokens[index - 1].Value == "bool" &&
                    index + 1 < tokens.Count && tokens[index + 1].Value == ";")
                {
                    candidates.Add(new LifecycleAuditCandidate(LifecycleFactKind.Ownership, "swigCMemOwn declaration", tokens[index].Index));
                }
                else if (index + 1 < tokens.Count && tokens[index + 1].Value == "=")
                {
                    var assigned = index + 2 < tokens.Count ? tokens[index + 2].Value : string.Empty;
                    var operation = assigned switch
                    {
                        "true" => "swigCMemOwn = true",
                        "false" => "swigCMemOwn = false",
                        _ => "swigCMemOwn assignment"
                    };
                    candidates.Add(new LifecycleAuditCandidate(LifecycleFactKind.Ownership, operation, tokens[index].Index));
                }
            }

            if (token.Equals("Dispose", StringComparison.Ordinal) && IsMethodDeclaration(tokens, index))
            {
                var parameters = ReadDelimitedTokens(tokens, index + 1, "(", ")");
                var operation = parameters.Count == 0 ? "Dispose()" : "Dispose(bool)";
                candidates.Add(new LifecycleAuditCandidate(LifecycleFactKind.Disposal, operation, tokens[index].Index));
            }

            if (token == "~" && index + 2 < tokens.Count && tokens[index + 2].Value == "(")
            {
                candidates.Add(new LifecycleAuditCandidate(
                    LifecycleFactKind.Finalization,
                    $"~{tokens[index + 1].Value}()",
                    tokens[index].Index));
            }

            if (token.Equals("getCPtr", StringComparison.Ordinal) && index >= 2 && tokens[index - 1].Value == ".")
            {
                candidates.Add(new LifecycleAuditCandidate(
                    LifecycleFactKind.Dependency,
                    $"{tokens[index - 2].Value}.getCPtr",
                    tokens[index - 2].Index));
            }

            if (token.Contains("Delegate", StringComparison.Ordinal) || token.Contains("Callback", StringComparison.Ordinal))
            {
                if (index + 2 < tokens.Count &&
                    IsIdentifier(tokens[index + 1].Value) &&
                    tokens[index + 2].Value is ";" or "=")
                {
                    candidates.Add(new LifecycleAuditCandidate(
                        LifecycleFactKind.DelegateRetention,
                        tokens[index + 1].Value,
                        tokens[index].Index));
                }
            }

            if (token.Equals("SwigDirectorConnect", StringComparison.Ordinal) && IsMethodDeclaration(tokens, index))
            {
                candidates.Add(new LifecycleAuditCandidate(LifecycleFactKind.DirectorLifecycle, "SwigDirectorConnect", tokens[index].Index));
            }

            if (index + 3 < tokens.Count &&
                token.Equals("pjsua2PINVOKE", StringComparison.Ordinal) &&
                tokens[index + 1].Value == "." &&
                IsIdentifier(tokens[index + 2].Value) &&
                tokens[index + 3].Value == "(")
            {
                var callName = tokens[index + 2].Value;
                if (callName.StartsWith("new_", StringComparison.Ordinal))
                {
                    candidates.Add(new LifecycleAuditCandidate(LifecycleFactKind.Creation, callName, tokens[index + 2].Index));
                }
                else if (callName.StartsWith("delete_", StringComparison.Ordinal))
                {
                    candidates.Add(new LifecycleAuditCandidate(LifecycleFactKind.NativeDestruction, callName, tokens[index + 2].Index));
                }
                else if (IsCallbackCall(callName, tokens, index + 4))
                {
                    candidates.Add(new LifecycleAuditCandidate(
                        callName.Contains("unregister", StringComparison.OrdinalIgnoreCase) ||
                        callName.Contains("remove", StringComparison.OrdinalIgnoreCase) ||
                        callName.Contains("clear", StringComparison.OrdinalIgnoreCase) ||
                        callName.Contains("director_disconnect", StringComparison.OrdinalIgnoreCase)
                            ? LifecycleFactKind.CallbackUnregistration
                            : LifecycleFactKind.CallbackRegistration,
                        callName,
                        tokens[index + 2].Index));
                }
            }

            if (token.Equals("Thread", StringComparison.Ordinal))
            {
                var line = LineNumberAt(code, tokens[index].Index);
                if (IsThreadGuard(code, tokens[index].Index) && threadGuardLines.Add(line))
                {
                    candidates.Add(new LifecycleAuditCandidate(
                        LifecycleFactKind.ThreadingConstraint,
                        "thread/context guard",
                        tokens[index].Index));
                }
            }
        }

        return candidates;
    }

    private static IReadOnlyList<LifecycleAuditCandidate> FindNativeCandidates(string code)
    {
        return Regex.Matches(code, @"\bSWIG_DIRECTORS\b", RegexOptions.CultureInvariant)
            .Cast<Match>()
            .Select(match => new LifecycleAuditCandidate(
                LifecycleFactKind.DirectorLifecycle,
                "SWIG_DIRECTORS",
                match.Index))
            .ToArray();
    }

    private static bool IsMethodDeclaration(IReadOnlyList<Match> tokens, int index)
    {
        if (index + 1 >= tokens.Count || tokens[index + 1].Value != "(")
        {
            return false;
        }

        var close = FindClosingToken(tokens, index + 1, "(", ")");
        return close >= 0 && close + 1 < tokens.Count && tokens[close + 1].Value == "{";
    }

    private static IReadOnlyList<string> ReadDelimitedTokens(IReadOnlyList<Match> tokens, int index, string opening, string closing)
    {
        var close = FindClosingToken(tokens, index, opening, closing);
        if (close <= index + 1)
        {
            return [];
        }

        return tokens.Skip(index + 1).Take(close - index - 1).Select(token => token.Value).ToArray();
    }

    private static int FindClosingToken(IReadOnlyList<Match> tokens, int openingIndex, string opening, string closing)
    {
        if (openingIndex >= tokens.Count || tokens[openingIndex].Value != opening)
        {
            return -1;
        }

        var depth = 0;
        for (var index = openingIndex; index < tokens.Count; index++)
        {
            if (tokens[index].Value == opening)
            {
                depth++;
            }
            else if (tokens[index].Value == closing && --depth == 0)
            {
                return index;
            }
        }

        return -1;
    }

    private static bool IsCallbackCall(string callName, IReadOnlyList<Match> tokens, int argumentStart)
    {
        if (!callName.Contains("callback", StringComparison.OrdinalIgnoreCase) &&
            !callName.Contains("register", StringComparison.OrdinalIgnoreCase) &&
            !callName.Contains("unregister", StringComparison.OrdinalIgnoreCase) &&
            !callName.Contains("remove", StringComparison.OrdinalIgnoreCase) &&
            !callName.Contains("director_connect", StringComparison.OrdinalIgnoreCase) &&
            !callName.Contains("director_disconnect", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var close = FindClosingToken(tokens, argumentStart - 1, "(", ")");
        return close > argumentStart && tokens.Skip(argumentStart).Take(close - argumentStart)
            .Any(token => token.Value.Contains("delegate", StringComparison.OrdinalIgnoreCase) ||
                          token.Value.Contains("callback", StringComparison.OrdinalIgnoreCase) ||
                          token.Value.StartsWith("swigDelegate", StringComparison.Ordinal));
    }

    private static bool IsThreadGuard(string code, int index)
    {
        var start = code.LastIndexOf('\n', index);
        var end = code.IndexOf('\n', index);
        var line = code.Substring(start + 1, (end < 0 ? code.Length : end) - start - 1);
        return line.Contains("Thread", StringComparison.Ordinal) &&
            line.Contains("if", StringComparison.Ordinal) &&
            line.Contains("throw", StringComparison.Ordinal);
    }

    private static KnowledgeNodeReference CreateSubject(
        PackageArtifact artifact,
        string code,
        int sourceIndex,
        string operation)
    {
        if (artifact.Kind == ArtifactKind.ManagedSource)
        {
            var typePattern = new Regex(@"\b(?:class|struct|record)\s+(?<name>[A-Za-z_][A-Za-z0-9_]*)", RegexOptions.CultureInvariant);
            var typeName = typePattern.Matches(code)
                .Cast<Match>()
                .Where(match => match.Index <= sourceIndex)
                .Select(match => match.Groups["name"].Value)
                .LastOrDefault() ?? "<unresolved>";
            return new KnowledgeNodeReference(KnowledgeNodeKind.ManagedSymbol, $"managed:{artifact.RelativePath}::{typeName}");
        }

        return new KnowledgeNodeReference(KnowledgeNodeKind.WrapperSymbol, $"wrapper:{artifact.RelativePath}::{operation}");
    }

    private static FactProvenance WithSourceLocation(FactProvenance source, int line)
    {
        return new FactProvenance(
            source.KnowledgeSet,
            source.Kind,
            source.ArtifactPath,
            source.Symbol,
            source.SourceReference,
            source.Limitations,
            source.Repository,
            source.Revision,
            source.Tag,
            source.TargetFramework,
            source.RuntimeIdentifier,
            source.Evidence,
            source.PackageHash,
            source.PjprojectRepository,
            source.PjprojectRevision,
            line,
            line);
    }

    private static string MaskCommentsAndStrings(string content)
    {
        var result = content.ToCharArray();
        var index = 0;
        while (index < result.Length)
        {
            if (result[index] == '/' && index + 1 < result.Length && result[index + 1] == '/')
            {
                index = MaskUntilLineEnd(result, index);
                continue;
            }

            if (result[index] == '/' && index + 1 < result.Length && result[index + 1] == '*')
            {
                index = MaskUntilBlockEnd(result, index);
                continue;
            }

            if (result[index] is '"' or '\'')
            {
                index = MaskQuotedText(result, index, result[index]);
                continue;
            }

            index++;
        }

        return new string(result);
    }

    private static int MaskUntilLineEnd(char[] content, int index)
    {
        while (index < content.Length && content[index] is not '\r' and not '\n')
        {
            content[index++] = ' ';
        }

        return index;
    }

    private static int MaskUntilBlockEnd(char[] content, int index)
    {
        content[index++] = ' ';
        content[index++] = ' ';
        while (index < content.Length)
        {
            if (content[index] == '*' && index + 1 < content.Length && content[index + 1] == '/')
            {
                content[index++] = ' ';
                content[index++] = ' ';
                return index;
            }

            if (content[index] is not '\r' and not '\n')
            {
                content[index] = ' ';
            }
            index++;
        }

        return index;
    }

    private static int MaskQuotedText(char[] content, int index, char quote)
    {
        var isVerbatim = quote == '"' && index > 0 && content[index - 1] == '@';
        var rawQuoteCount = quote == '"' ? CountQuotes(content, index) : 1;
        var openingLength = rawQuoteCount > 2 ? rawQuoteCount : 1;
        for (var offset = 0; offset < openingLength; offset++)
        {
            content[index + offset] = ' ';
        }
        index += openingLength;

        while (index < content.Length)
        {
            if (content[index] == quote)
            {
                if (isVerbatim && quote == '"' && index + 1 < content.Length && content[index + 1] == '"')
                {
                    content[index++] = ' ';
                    content[index++] = ' ';
                    continue;
                }

                var matchingQuotes = rawQuoteCount > 2 ? rawQuoteCount : 1;
                if (CountQuotes(content, index) >= matchingQuotes)
                {
                    for (var offset = 0; offset < matchingQuotes; offset++)
                    {
                        content[index + offset] = ' ';
                    }
                    return index + matchingQuotes;
                }
            }

            if (content[index] == '\\' && !isVerbatim && index + 1 < content.Length)
            {
                content[index++] = ' ';
            }

            if (content[index] is not '\r' and not '\n')
            {
                content[index] = ' ';
            }
            index++;
        }

        return index;
    }

    private static int CountQuotes(char[] content, int index)
    {
        var count = 0;
        while (index + count < content.Length && content[index + count] == '"')
        {
            count++;
        }

        return count;
    }

    private static bool IsIdentifier(string value) =>
        value.Length > 0 && (char.IsLetter(value[0]) || value[0] == '_');

    private static int LineNumberAt(string content, int index)
    {
        var line = 1;
        for (var current = 0; current < index && current < content.Length; current++)
        {
            if (content[current] == '\n')
            {
                line++;
            }
        }

        return line;
    }

    private sealed class StringTupleComparer : IEqualityComparer<(LifecycleFactKind Kind, string Operation)>
    {
        public static StringTupleComparer Instance { get; } = new();

        public bool Equals((LifecycleFactKind Kind, string Operation) x, (LifecycleFactKind Kind, string Operation) y) =>
            x.Kind == y.Kind && StringComparer.Ordinal.Equals(x.Operation, y.Operation);

        public int GetHashCode((LifecycleFactKind Kind, string Operation) value) =>
            HashCode.Combine(value.Kind, StringComparer.Ordinal.GetHashCode(value.Operation));
    }
}
