using AdventOfCode.Services;
using Microsoft.Extensions.Options;

namespace AdventOfCode.Solutions.Y2025.Day03;

public class Solution(IOptions<AppSettings> options,IFileReader fileReader) : BaseSolution(options, fileReader)
{
    public override long GetSolution_1(string fileName)
    {
        var lines = _fileReader.ReadAllLines(GetFullFilePath(fileName));
        var banks = lines.Select(x => new Bank(x.ToCharArray().Select(joltage => (byte)(joltage - '0'))));

        return banks.Sum(x => x.GetLargestPossibleVoltage());
    }

    public override long GetSolution_2(string fileName)
    {
        throw new NotImplementedException();
    }

    class Bank
    {
        public Bank(IEnumerable<byte>  batteries)
        {
            Batteries = batteries.ToArray();
        }

        public byte[] Batteries;

        public int GetLargestPossibleVoltage()
        {
            var indexOfLargest = FindIndexOfLargest(0, Batteries.Length - 1, null);

            if(indexOfLargest == Batteries.Length - 1)
            {
                var indexOfGreater = FindIndexOfLargest(0, Batteries.Length - 2, null);
                return Batteries[indexOfGreater] * 10 + Batteries[indexOfLargest];
            }
            else
            {
                var indexOfUnits = FindIndexOfLargest(indexOfLargest + 1, Batteries.Length - 1, indexOfLargest);
                return Batteries[indexOfLargest] * 10 + Batteries[indexOfUnits];
            }
        }

        public int FindIndexOfLargest(int low, int high, int? excludeIndex)
        {
            int max = 0;
            int maxIndex = -1;
            for(int i = low; i <= high; i++)
            {
                if(i != excludeIndex && Batteries[i] > max)
                {
                    max = Batteries[i];
                    maxIndex = i;
                }
            }
            return maxIndex;
        }
    }
}
