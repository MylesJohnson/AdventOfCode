namespace AdventOfCode
{
    public class Day2026_01 : PuzzleDay
    {
        private readonly string[] _input;

        public Day2026_01()
        {
            _input = File.ReadAllLines(InputFilePath);
        }

        public override ValueTask<string> Solve_1() => new($"{Solve_1_Second_Approach()}");
        public override ValueTask<string> Solve_2() => new($"{Solve_2_Second_Approach()}");

        private int Solve_1_First_Approach()
        {
            return _input.Select(int.Parse).CountBy(x => x).OrderByDescending(x => x.Value).Take(3).Aggregate(1, (cur, next) => cur * next.Key);
        }

        private int Solve_1_Second_Approach()
        {
            return _input.Select(int.Parse).GroupBy(x => x).OrderByDescending(x => x.Count()).Take(3).Aggregate(1, (cur, next) => cur * next.Key);
        }

        private int Solve_2_First_Approach()
        {
            return _input.Select(int.Parse).CountBy(x => x).OrderBy(x => x.Value).Take(3).Aggregate(1, (cur, next) => cur * next.Key);
        }

        private int Solve_2_Second_Approach()
        {
            return _input.Select(int.Parse).GroupBy(x => x).OrderBy(x => x.Count()).Take(3).Aggregate(1, (cur, next) => cur * next.Key);
        }
    }
}
