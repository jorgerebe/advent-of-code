using System.Text;
using AdventOfCode.Services;
using Microsoft.Extensions.Options;

namespace AdventOfCode.Solutions.Y2026.Day02;

public sealed class Solution(IOptions<AppSettings> options, IFileReader fileReader)
    : BaseSolution(options, fileReader)
{
    public override long GetSolution_1(string fileName)
    {
        var program = _fileReader.ReadAllLines(GetFullFilePath(fileName))[0];
        var robot = new Robot('r');
        robot.Move(program);
        return robot.Distance;
    }

    public override long GetSolution_2(string fileName)
    {
        var program = _fileReader.ReadAllLines(GetFullFilePath(fileName))[0];
        var robot = new Robot('r');
        var newProgram = robot.Rearrange(program);
        robot.Move(newProgram);
        return robot.Distance;
    }

    private sealed class Robot
    {
        private int _currentPositionIndex;
        private long _distance;

        private static readonly string s_wayPoints = "roygbv";

        public Robot(char initialPosition)
        {
            _currentPositionIndex = GetIndex(initialPosition);
        }

        public long Distance => _distance;

        public void Move(string program)
        {
            foreach (var next in program)
            {
                Move(next);
            }
        }

        public string Rearrange(string program)
        {
            var dict = program.GroupBy(x => x).ToDictionary(k => GetIndex(k.Key), v => v.Count());
            var builder = new StringBuilder();
            var current = _currentPositionIndex;
            var maximumNextProgress = s_wayPoints.Length;
            while (builder.Length < program.Length)
            {
                var nextFurthestPoint = (current + maximumNextProgress) % s_wayPoints.Length;
                if (dict.GetValueOrDefault(nextFurthestPoint) is { } count && count > 0)
                {
                    builder.Append(s_wayPoints[nextFurthestPoint], count);
                    dict[nextFurthestPoint] = 0;
                    current = nextFurthestPoint;
                    maximumNextProgress = s_wayPoints.Length;
                }
                else
                {
                    maximumNextProgress--;
                }
            }
            return builder.ToString();
        }

        private void Move(char newPosition)
        {
            var newPositionIndex = GetIndex(newPosition);
            _distance += ComputeDistance(_currentPositionIndex, newPositionIndex);
            _currentPositionIndex = newPositionIndex;
        }

        private static long ComputeDistance(int origin, int destiny)
        {
            if (origin == destiny)
            {
                return s_wayPoints.Length;
            }
            else if (destiny > origin)
            {
                return destiny - origin;
            }
            else
            {
                return s_wayPoints.Length - origin + destiny;
            }
        }

        private static int GetIndex(char position)
        {
            return s_wayPoints.IndexOf(position);
        }
    }
}

