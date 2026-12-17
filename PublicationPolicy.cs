public static class PublicationPolicy
{
    public static bool CanPublish(string inputPath, string outputPath,
        bool outputExists, bool overwriteAuthorized) =>
        !string.IsNullOrWhiteSpace(inputPath) && !string.IsNullOrWhiteSpace(outputPath) && !outputPath.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase) && !string.Equals(inputPath, outputPath, StringComparison.Ordinal) && (!outputExists || overwriteAuthorized);
}
