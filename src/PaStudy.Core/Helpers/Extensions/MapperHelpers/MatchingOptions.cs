using PaStudy.Core.Entities.Assignments.Questions;
using PaStudy.Core.Helpers.DTOs.Assignment.Quiz;
using PaStudy.Core.Helpers.Exceptions;

namespace PaStudy.Core.Helpers.Extensions.MapperHelpers;

/// <summary>
/// Clients never see which pair a right side belongs to: its id is the position of the text in the sorted list
/// of distinct texts, so it says nothing the text does not. The database keeps pair ids.
/// </summary>
public static class MatchingOptions
{
    public static List<StudentAnswerOption> ToRightOptions(this ICollection<MatchingPair> pairs)
    {
        return SortedTexts(pairs).Select((text, index) => new StudentAnswerOption(index + 1, text)).ToList();
    }

    /// <summary>Left pair id -> right option id. The answer key: only for teachers.</summary>
    public static Dictionary<int, int> ToCorrectMatches(this ICollection<MatchingPair> pairs)
    {
        var texts = SortedTexts(pairs);
        return pairs.ToDictionary(p => p.Id, p => texts.IndexOf(p.RightSide) + 1);
    }

    public static Dictionary<string, string> ToStoredAnswers(this ICollection<MatchingPair> pairs, Dictionary<string, string> answers)
    {
        var texts = SortedTexts(pairs);
        return answers.ToDictionary(
            a => a.Key,
            a => int.TryParse(a.Value, out var optionId) && optionId >= 1 && optionId <= texts.Count
                ? pairs.First(p => p.RightSide == texts[optionId - 1]).Id.ToString()
                : throw new BadRequestException("Невідомий варіант відповіді."));
    }

    public static Dictionary<string, string> ToClientAnswers(this ICollection<MatchingPair> pairs, Dictionary<string, string> stored)
    {
        var texts = SortedTexts(pairs);
        return stored
            .Select(a => (a.Key, Pair: pairs.FirstOrDefault(p => p.Id.ToString() == a.Value)))
            .Where(a => a.Pair != null)
            .ToDictionary(a => a.Key, a => (texts.IndexOf(a.Pair!.RightSide) + 1).ToString());
    }

    private static List<string> SortedTexts(ICollection<MatchingPair> pairs)
    {
        return pairs.Select(p => p.RightSide).Distinct().Order(StringComparer.Ordinal).ToList();
    }
}
