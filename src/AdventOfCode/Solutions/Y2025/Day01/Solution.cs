using AdventOfCode.Services;
using Microsoft.Extensions.Options;

namespace AdventOfCode.Solutions.Y2025.Day01;

public class Solution(IOptions<AppSettings> options,IFileReader fileReader) : BaseSolution(options, fileReader)
{
    public override long GetSolution_1(string fileName)
    {
        string[] content = _fileReader.ReadAllLines(GetFullFilePath(fileName));

        long output = 0;

        Dial dial = new(startingPosition: 50, range: 100);

        foreach(var rotation in content)
        {
            var direction = rotation[0] == 'L' ? Dial.Direction.Left : Dial.Direction.Right;
            var distance = int.Parse(rotation.Substring(1, rotation.Length - 1));

            dial.Move(direction, distance);

            if(dial.Position == 0)
            {
                output++;
            }
        }

        return output;
    }

    public override long GetSolution_2(string fileName)
    {
        string[] content = _fileReader.ReadAllLines(GetFullFilePath(fileName));

        long output = 0;

        Dial dial = new(startingPosition: 50, range: 100);

        foreach(var rotation in content)
        {
            var direction = rotation[0] == 'L' ? Dial.Direction.Left : Dial.Direction.Right;
            var distance = int.Parse(rotation.Substring(1, rotation.Length - 1));

            output += dial.Move(direction, distance);

            if(dial.Position == 0)
            {
                output++;
            }
        }

        return output;
    }

    class Dial
    {
        public int Position { get; private set; }

        public int Range { get; private set; }

        public Dial(int startingPosition, int range)
        {
            Position = startingPosition;
            Range = range;
        }

        public int Move(Direction direction, int distance)
        {
            var nWraps = 0;
            var rawPositionAfterRotate = 0;

            switch(direction)
            {
                case Direction.Left:
                    rawPositionAfterRotate = Position - distance;
                    nWraps -= rawPositionAfterRotate/Range;
                    if(rawPositionAfterRotate < 0 && Position != 0 && rawPositionAfterRotate%Range != 0)
                    {
                        nWraps++;
                    }
                    break;
                case Direction.Right:
                    rawPositionAfterRotate = Position + distance;
                    nWraps += rawPositionAfterRotate/Range;
                    if(rawPositionAfterRotate % Range == 0)
                    {
                        nWraps--;
                    }
                    break;
            }
            Position = ((rawPositionAfterRotate % Range) + Range) % Range;

            return nWraps;
        }

        public enum Direction
        {
            Left,
            Right
        }
    }
}
