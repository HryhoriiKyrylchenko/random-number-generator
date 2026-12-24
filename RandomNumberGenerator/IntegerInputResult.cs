namespace NumberGenerator;

internal readonly record struct IntegerInputResult(
    int Value,
    bool IsCancelled,
    bool IsExitRequested)
{
    public static IntegerInputResult Success(int value) =>
        new(value, false, false);

    public static IntegerInputResult Cancel() =>
        new(0, true, false);

    public static IntegerInputResult Exit() =>
        new(0, false, true);
}
