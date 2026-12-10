using AdventOfCode.Services;
using Microsoft.Extensions.Options;

namespace AdventOfCode.Solutions.Y2026.Day01;

public class Solution(IOptions<AppSettings> options, IFileReader fileReader) : BaseSolution(options, fileReader)
{
    public override long GetSolution_1(string fileName)
    {
        var ids = _fileReader.ReadAllLines(GetFullFilePath(fileName)).Select(int.Parse);
        var grouped = ids.GroupBy(x => x);
        var threeMostCommon = ids.GroupBy(x => x).OrderBy(x => -x.Count()).Take(3).Select(x => x.Key).ToList();
        return threeMostCommon[0] * threeMostCommon[1] * threeMostCommon[2];
    }

    public override long GetSolution_2(string fileName)
    {
        var ids = _fileReader.ReadAllLines(GetFullFilePath(fileName)).Select(int.Parse);
        var grouped = ids.GroupBy(x => x);
        var threeMostCommon = ids.GroupBy(x => x).OrderBy(x => x.Count()).Take(3).Select(x => x.Key).ToList();
        return threeMostCommon[0] * threeMostCommon[1] * threeMostCommon[2];
    }
}
