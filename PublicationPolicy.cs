public static class PublicationPolicy
{
    public static bool CanPublish(string inputPath, string outputPath,
        bool outputExists, bool overwriteAuthorized) =>
        !string.IsNullOrWhiteSpace(inputPath) && !string.IsNullOrWhiteSpace(outputPath) && !string.Equals(inputPath, outputPath, StringComparison.Ordinal) && (!outputExists || overwriteAuthorized);
}
