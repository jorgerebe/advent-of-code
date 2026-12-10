using AdventOfCode.Services;
using Microsoft.Extensions.Options;

namespace AdventOfCode.Solutions.Y2025.Day02;

public class Solution(IOptions<AppSettings> options,IFileReader fileReader) : BaseSolution(options, fileReader)
{
    public override long GetSolution_1(string fileName)
    {
        string content = _fileReader.Read(GetFullFilePath(fileName));

        var ranges = content.Split(",").Select(x => new Range(x));

        long output = ranges.Sum(x => x.SumInvalidIdsInRangeSolution1());

        return output;
    }

    public override long GetSolution_2(string fileName)
    {
        string content = _fileReader.Read(GetFullFilePath(fileName));

        var ranges = content.Split(",").Select(x => new Range(x));

        long output = ranges.Sum(x => x.SumInvalidIdsInRangeSolution2());

        return output;
    }

    class Range
    {
        public Range(string range)
        {
            var values = range.Split("-");

            LowBound = long.Parse(values[0]);
            HighBound = long.Parse(values[1]);
        }

        public long LowBound { get; }
        public long HighBound { get; }

        public long SumInvalidIdsInRangeSolution1()
        {
            long sum = 0;
            for(var i = LowBound; i <= HighBound; i++)
            {
                var id = new Id(i.ToString());
                if(!id.IsValidSolution1())
                {
                    sum += i;
                }
            }

            return sum;
        }

        public long SumInvalidIdsInRangeSolution2()
        {
            long sum = 0;
            for(var i = LowBound; i <= HighBound; i++)
            {
                var id = new Id(i.ToString());
                if(!id.IsValidSolution2())
                {
                    sum += i;
                }
            }

            return sum;
        }
    }

    readonly struct Id(string Value)
    {
        public string Value { get; } = Value;

        public bool IsValidSolution1()
        {
            if(Value.Length % 2 != 0)
            {
                return true;
            }

            int beginning = 0;
            int mid = Value.Length / 2;

            while(mid < Value.Length)
            {
                if(Value[beginning] != Value[mid])
                {
                    return true;
                }
                beginning++;
                mid++;
            }
            return false;            
        }

        public bool IsValidSolution2()
        {
            int nSequences = 2;
            int maxNumberOfSequences = Value.Length;

            while(nSequences <= maxNumberOfSequences)
            {
                if(EqualSequences(nSequences))
                {
                    return false;
                }
                nSequences++;
            }

            return true;          
        }

        public bool EqualSequences(int nSequences)
        {
            if(Value.Length % nSequences != 0)
            {
                return false;
            }

            int chopSize = Value.Length / nSequences;

            int[] choppedSequences = new int[nSequences];
            for(int i = 0; i < nSequences; i++)
            {
                choppedSequences[i] = chopSize * i;
            }

            while(choppedSequences[nSequences-1] < Value.Length)
            {
                var firstElement = Value[choppedSequences[0]];
                choppedSequences[0]++;

                for(int i = 1; i < nSequences; i++)
                {
                    if(Value[choppedSequences[i]] != firstElement)
                    {
                        return false;
                    }
                    choppedSequences[i]++;
                }
            }
            return true;
        }
    }
}
