namespace NumberGenerator.Tests;

static class CombinationCounter
{
    /// <summary>
    /// Checks every set of <paramref name="count"/> numbers from 1 to
    /// <paramref name="maximum"/>, in parallel by the first number.
    /// </summary>
    public static (int Total, int Accepted) Count(int count, int maximum)
    {
        var total = 0;
        var accepted = 0;

        Parallel.For(1, maximum - count + 2, first =>
        {
            var numbers = new int[count];
            numbers[0] = first;
            var localTotal = 0;
            var localAccepted = 0;

            Fill(1);

            Interlocked.Add(ref total, localTotal);
            Interlocked.Add(ref accepted, localAccepted);

            void Fill(int index)
            {
                if (index == count)
                {
                    localTotal++;

                    if (!PatternFilter.HasCommonPattern(numbers))
                    {
                        localAccepted++;
                    }

                    return;
                }

                for (var number = numbers[index - 1] + 1; number <= maximum - count + index + 1; number++)
                {
                    numbers[index] = number;
                    Fill(index + 1);
                }
            }
        });

        return (total, accepted);
    }
}
