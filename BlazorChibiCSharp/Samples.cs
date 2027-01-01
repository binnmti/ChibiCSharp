namespace BlazorChibiCSharp;

public static class Samples
{
    public static readonly (string Name, string Code)[] All =
    [
        ("計算式", """
            int main()
            {
                return (3 + 5) / 2;
            }
            """),
        ("比較演算子", """
            int main()
            {
                return 0 <= 1;
            }
            """),
        ("変数", """
            int main()
            {
                int a = 3;
                int z = 5;
                return a + z;
            }
            """),
        ("if文", """
            int main()
            {
                if (1) return 2;
                return 3;
            }
            """),
        ("while文", """
            int main()
            {
                int i = 0;
                while (i < 10) i = i + 1;
                return i;
            }
            """),
        ("for文", """
            int main()
            {
                int i = 0;
                int j = 0;
                for (i = 0; i <= 10; i = i + 1) j = i + j;
                return j;
            }
            """),
        ("関数", """
            int main()
            {
                return Add(4, 3);
            }

            int Add(int x, int y)
            {
                return x + y;
            }
            """),
        ("フィボナッチ", """
            int main()
            {
                return Fibonacci(9);
            }

            int Fibonacci(int x)
            {
                if (x <= 1) return 1;
                return Fibonacci(x - 1) + Fibonacci(x - 2);
            }
            """),
    ];
}
