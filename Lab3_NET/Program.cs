using System;
using System.Threading;
using System.Threading.Tasks;


namespace Lab3_NET;

class ThreadData
{
    public int[,] A;
    public int[,] B;
    public int[,] Result;
    public int StartRow;
    public int EndRow;
    public int Size;
}

class Program
{   
    static int[,] GenerateMatrix(int size)
    {
        int[,] matrix = new int[size,size];
        Random rnd = new Random();
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j<size; j++)
            {
                matrix[i, j] = rnd.Next(1, 100);
            }
        }
        return matrix;
    }

    static int[,] MultiplyMatrix(int[,] matrix1, int[,] matrix2, int threads)
    {
        var length = matrix1.GetLength(0);
        int[,] result = new int[length, length];
        
        ParallelOptions opt = new ParallelOptions
        {
            MaxDegreeOfParallelism = threads
        };

        Parallel.For(0, length, opt, i =>
        {
            for (int j = 0; j < length; j++)
            {
                int sum = 0;

                for (int k = 0; k < length; k++)
                {
                    sum += matrix1[i, k] * matrix2[k, j];
                }

                result[i, j] = sum;
            }
        });
        return result;
    }
    
    static void MultiplyPart(object obj)
    {
        var data = (ThreadData)obj;

        for (int i = data.StartRow; i < data.EndRow; i++)
        {
            for (int j = 0; j < data.Size; j++)
            {
                int sum = 0;

                for (int k = 0; k < data.Size; k++)
                {
                    sum += data.A[i, k] * data.B[k, j];
                }

                data.Result[i, j] = sum;
            }
        }
    }
    
    static int[,] MultiplyMatrixThread(int[,] A, int[,] B, int threads)
    {
        int size = A.GetLength(0);
        int[,] result = new int[size, size];

        Thread[] threadList = new Thread[threads];

        int rowsPerThread = size / threads;

        for (int i = 0; i < threads; i++)
        {
            int start = i * rowsPerThread;
            int end = (i == threads - 1) ? size : start + rowsPerThread;

            ThreadData data = new ThreadData
            {
                A = A,
                B = B,
                Result = result,
                StartRow = start,
                EndRow = end,
                Size = size
            };

            threadList[i] = new Thread(MultiplyPart);
            threadList[i].Start(data);
        }
        
        foreach (Thread t in threadList)
        {
            t.Join();
        }

        return result;
    }
    
    static void Main(string[] args)
    {
        int size = 1000; // 100, 200, 500, 1000
        int[] threadCounts = { 1, 2, 4, 8, 10, 12 };
        int attempts = 10;

        long[] parallelTime = new long[threadCounts.Length];
        long[] threadTime = new long[threadCounts.Length];
        
        
        int[,] A = GenerateMatrix(size);
        int[,] B = GenerateMatrix(size);

        for (int i = 0; i < attempts; i++)
        {
            for (int j = 0; j < threadCounts.Length; j++)
            {
                int t = threadCounts[j];

                
                var watch1 = System.Diagnostics.Stopwatch.StartNew();
                MultiplyMatrix(A, B, t);
                watch1.Stop();
                parallelTime[j] += watch1.ElapsedMilliseconds;
                
                var watch2 = System.Diagnostics.Stopwatch.StartNew();
                MultiplyMatrixThread(A, B, t);
                watch2.Stop();
                threadTime[j] += watch2.ElapsedMilliseconds;
            }
        }

        Console.WriteLine($"SIZE: {size}\n");

        for (int i = 0; i < threadCounts.Length; i++)
        {
            Console.WriteLine($"Threads: {threadCounts[i]}  Parallel: {parallelTime[i]/attempts} ms  Thread: {threadTime[i]/attempts} ms");
        }
    }
}