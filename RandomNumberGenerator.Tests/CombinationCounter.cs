namespace NumberGenerator.Tests;

/// <param name="RejectedByRule">
/// Sets each rule rejects on its own, in the order of <see cref="PatternFilter.All"/>.
/// </param>
internal sealed record CombinationCounts(
    int Total,
    int[] RejectedByRule,
    int AcceptedByDefaults,
    int AcceptedByAll);

internal static class CombinationCounter
{
    /// <summary>
    /// Checks every set of <paramref name="count"/> numbers from 1 to
    /// <paramref name="maximum"/> once, in parallel by the first number.
    /// </summary>
    public static CombinationCounts Count(int count, int maximum)
    {
        var rules = PatternFilter.All;
        var total = 0;
        var rejectedByRule = new int[rules.Count];
        var acceptedByDefaults = 0;
        var acceptedByAll = 0;

        Parallel.For(1, maximum - count + 2, first =>
        {
            var numbers = new int[count];
            numbers[0] = first;
            var localTotal = 0;
            var localRejectedByRule = new int[rules.Count];
            var localAcceptedByDefaults = 0;
            var localAcceptedByAll = 0;

            Fill(1);

            Interlocked.Add(ref total, localTotal);
            Interlocked.Add(ref acceptedByDefaults, localAcceptedByDefaults);
            Interlocked.Add(ref acceptedByAll, localAcceptedByAll);

            for (var i = 0; i < rules.Count; i++)
            {
                Interlocked.Add(ref rejectedByRule[i], localRejectedByRule[i]);
            }

            void Fill(int index)
            {
                if (index == count)
                {
                    Check();
                    return;
                }

                for (var number = numbers[index - 1] + 1; number <= maximum - count + index + 1; number++)
                {
                    numbers[index] = number;
                    Fill(index + 1);
                }
            }

            void Check()
            {
                var rejectedByDefaults = false;
                var rejected = false;

                for (var i = 0; i < rules.Count; i++)
                {
                    if (rules[i].Matches(numbers))
                    {
                        localRejectedByRule[i]++;
                        rejected = true;
                        rejectedByDefaults |= rules[i].OnByDefault;
                    }
                }

                localTotal++;
                localAcceptedByDefaults += rejectedByDefaults ? 0 : 1;
                localAcceptedByAll += rejected ? 0 : 1;
            }
        });

        return new(total, rejectedByRule, acceptedByDefaults, acceptedByAll);
    }
}
