namespace AdventOfCode
{
    public class Day2026_02 : PuzzleDay
    {
        private readonly string[] _input;

        public Day2026_02()
        {
            _input = File.ReadAllLines(InputFilePath);
        }

        public override ValueTask<string> Solve_1() => new($"{Solve_1_Third_Approach()}");
        public override ValueTask<string> Solve_2() => new($"{Solve_2_Second_Approach()}");

        private int Solve_1_First_Approach()
        {
            // I know there's a arithmetic solution to this, but I can't figure it out. Plan B
            // Crazy stupid function, but I bet its faster than a dictionary
            static int distance(char current, char next) => current switch
            {
                'r' => next switch
                    {
                        'r' => 6,
                        'o' => 1,
                        'y' => 2,
                        'g' => 3,
                        'b' => 4,
                        'v' => 5,
                        _ => throw new ArgumentException($"Invalid color: {next}", nameof(next))
                    },
                'o' => next switch
                    {
                        'r' => 5,
                        'o' => 6,
                        'y' => 1,
                        'g' => 2,
                        'b' => 3,
                        'v' => 4,
                        _ => throw new ArgumentException($"Invalid color: {next}", nameof(next))
                    },
                'y' => next switch
                    {
                        'r' => 4,
                        'o' => 5,
                        'y' => 6,
                        'g' => 1,
                        'b' => 2,
                        'v' => 3,
                        _ => throw new ArgumentException($"Invalid color: {next}", nameof(next))
                    },
                'g' => next switch
                    {
                        'r' => 3,
                        'o' => 4,
                        'y' => 5,
                        'g' => 6,
                        'b' => 1,
                        'v' => 2,
                        _ => throw new ArgumentException($"Invalid color: {next}", nameof(next))
                    },
                'b' => next switch
                    {
                        'r' => 2,
                        'o' => 3,
                        'y' => 4,
                        'g' => 5,
                        'b' => 6,
                        'v' => 1,
                        _ => throw new ArgumentException($"Invalid color: {next}", nameof(next))
                    },
                'v' => next switch
                    {
                        'r' => 1,
                        'o' => 2,
                        'y' => 3,
                        'g' => 4,
                        'b' => 5,
                        'v' => 6,
                        _ => throw new ArgumentException($"Invalid color: {next}", nameof(next))
                    },
                _ => throw new ArgumentException($"Invalid color: {current}", nameof(current))
            };

            int result = 0;
            char current = 'r';
            foreach (char pos in _input[0])
            {
                result += distance(current, pos);
                current = pos;
            }

            return result;
        }

        private int Solve_1_Second_Approach()
        {
            // Confirming dictionary is slower than the switch statement above.
            Dictionary<(char, char), int> distance = new()
            {
                { ('r', 'r'), 6 },
                { ('r', 'o'), 1 },
                { ('r', 'y'), 2 },
                { ('r', 'g'), 3 },
                { ('r', 'b'), 4 },
                { ('r', 'v'), 5 },
                { ('o', 'r'), 5 },
                { ('o', 'o'), 6 },
                { ('o', 'y'), 1 },
                { ('o', 'g'), 2 },
                { ('o', 'b'), 3 },
                { ('o', 'v'), 4 },
                { ('y', 'r'), 4 },
                { ('y', 'o'), 5 },
                { ('y', 'y'), 6 },
                { ('y', 'g'), 1 },
                { ('y', 'b'), 2 },
                { ('y', 'v'), 3 },
                { ('g', 'r'), 3 },
                { ('g', 'o'), 4 },
                { ('g', 'y'), 5 },
                { ('g', 'g'), 6 },
                { ('g', 'b'), 1 },
                { ('g', 'v'), 2 },
                { ('b', 'r'), 2 },
                { ('b', 'o'), 3 },
                { ('b', 'y'), 4 },
                { ('b', 'g'), 5 },
                { ('b', 'b'), 6 },
                { ('b', 'v'), 1 },
                { ('v', 'r'), 1 },
                { ('v', 'o'), 2 },
                { ('v', 'y'), 3 },
                { ('v', 'g'), 4 },
                { ('v', 'b'), 5 },
                { ('v', 'v'), 6 }
            };

            int result = 0;
            char current = 'r';
            foreach (char pos in _input[0])
            {
                result += distance[(current, pos)];
                current = pos;
            }

            return result;
        }

        private int Solve_1_Third_Approach()
        {
            // Arithmetic solution. I still think there's a way to do it with modulo and save the conditional, but I can't figure it out.
            static int index(char color) => color switch
            {
                'r' => 0,
                'o' => 1,
                'y' => 2,
                'g' => 3,
                'b' => 4,
                'v' => 5,
                _ => throw new ArgumentException($"Invalid color: {color}", nameof(color))
            };

            int result = 0;
            int current = 0;

            foreach (char pos in _input[0])
            {
                int next = index(pos);
                int distance = next - current;

                result += distance <= 0 ? distance + 6 : distance;
                current = next;
            }

            return result;
        }

        private int Solve_2_First_Approach()
        {
            // Since we start on R, we should do all the Rs first, then the next fartherest (V), etc.
            // Just sort the input accordingly.
            var x = _input[0].OrderBy("rvbgyo".IndexOf).ToArray();

            // and then do the same thing as part 1.
            static int index(char color) => color switch
            {
                'r' => 0,
                'o' => 1,
                'y' => 2,
                'g' => 3,
                'b' => 4,
                'v' => 5,
                _ => throw new ArgumentException($"Invalid color: {color}", nameof(color))
            };

            int result = 0;
            int current = 0;

            foreach (char pos in x)
            {
                int next = index(pos);
                int distance = next - current;

                result += distance <= 0 ? distance + 6 : distance;
                current = next;
            }
            return result;
        }

        private int Solve_2_Second_Approach()
        {
            // Every move can optimally be 6, except when we need to move to the next color, which only 5.
            // 5 transitions, so minus 5.
            return _input[0].Length * 6 - 5;
        }
    }
}
