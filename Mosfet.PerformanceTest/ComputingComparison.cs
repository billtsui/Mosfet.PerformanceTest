using System.Diagnostics;

const int limit = 100_000_000_0;

//传统计算
long sum = 0;
Stopwatch stopwatch = Stopwatch.StartNew();
stopwatch.Start();

for (long i = 1; i <= limit; i++)
{
    sum += i;
}
stopwatch.Stop();
Console.WriteLine(sum);
Console.WriteLine($"传统计算耗时：{stopwatch.Elapsed.TotalMilliseconds} 毫秒");
Console.WriteLine();



//分支预测优化
stopwatch.Reset();
long sum1 = 0;
Console.WriteLine("");

stopwatch.Start();
for (long i = 1; i <= limit; i += 4)
{
    sum1 += i;
    sum1 += (i + 1);
    sum1 += (i + 2);
    sum1 += (i + 3);
}
stopwatch.Stop();
Console.WriteLine(sum);
Console.WriteLine($"分支预测优化计算耗时：{stopwatch.Elapsed.TotalMilliseconds} 毫秒");
Console.WriteLine();


//分支预测优化2
stopwatch.Reset();
long sum2 = 0;
Console.WriteLine();

stopwatch.Start();
for (long i = 1; i <= limit; i += 10)
{
    sum2 += i;
    sum2 += (i + 1);
    sum2 += (i + 2);
    sum2 += (i + 3);
    sum2 += (i + 4);
    sum2 += (i + 5);
    sum2 += (i + 6);
    sum2 += (i + 7);
    sum2 += (i + 8);
    sum2 += (i + 9);
}
stopwatch.Stop();
Console.WriteLine(sum2);
Console.WriteLine($"分支预测优化2计算耗时：{stopwatch.Elapsed.TotalMilliseconds} 毫秒");
Console.WriteLine();



//指令并行优化
long sum3 = 0;
stopwatch.Reset();

stopwatch.Start();
long num0 = 0, num1 = 0, num2 = 0, num3 = 0, num4 = 0, num5 = 0, num6 = 0, num7 = 0, num8 = 0, num9 = 0;
for (long i = 1; i < limit; i += 10)
{
    num0 += i;
    num1 += (i + 1);
    num2 += (i + 2);
    num3 += (i + 3);
    num4 += (i + 4);
    num5 += (i + 5);
    num6 += (i + 6);
    num7 += (i + 7);
    num8 += (i + 8);
    num9 += (i + 9);
}

sum3 = num0 + num1 + num2 + num3 + num4 + num5 + num6 + num7 + num8 + num9;
stopwatch.Stop();
Console.WriteLine(sum3);
Console.WriteLine($"指令并行优化计算耗时：{stopwatch.Elapsed.TotalMilliseconds} 毫秒");