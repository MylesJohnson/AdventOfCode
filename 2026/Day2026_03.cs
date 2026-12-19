using Spectre.Console;

namespace AdventOfCode
{
    public class Day2026_03 : PuzzleDay
    {
        private readonly string[] _input;

        public Day2026_03()
        {
            _input = File.ReadAllLines(InputFilePath);
        }

        public override ValueTask<string> Solve_1() => new($"{Solve_1_First_Approach()}");
        public override ValueTask<string> Solve_2() => new($"{Solve_2_First_Approach()}");

        private int Solve_1_First_Approach()
        {
            var len = _input.Length;

            int result = 0;
            for (int i = 0; i < len; i++)
            {
                for (int j = 0; j < len; j++)
                {
                    if (_input[i][j] == '#')
                    {
                        for (int d = 1; d < len - j; d++)
                        {
                            if (i + d == len) break;

                            if (_input[i][j + d] == '#' &&
                                _input[i + d][j] == '#' &&
                                _input[i + d][j + d] == '#')
                            {
                                result++;
                            }

                        }
                    }
                }
            }
            return result;
        }
            
        private int Solve_2_First_Approach()
        {
            return 0;
        }
    }
}
