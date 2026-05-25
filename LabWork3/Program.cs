using System.Diagnostics;

static double Power(double x, double n)
{
    if (n == 0)
        return 1;
    if (n < 0)
        return 1 / Power(x, -n);
    return x * Power(x, n - 1);
}

static double FastPower(double x, int n)
{
    if (n < 0)
        return -1;
    if (n == 0)
        return 1;

    double halfPower = FastPower(x, n / 2);
    if (n % 2 == 0)
        return halfPower * halfPower;
    return x * halfPower * halfPower;
}

static int Fibonacci(int n)
{
    if (n < 2)
        return n;
    return Fibonacci(n - 1) + Fibonacci(n - 2);
}

static long FibonacciTail(int n, long a = 0, long b = 1)
{
    if (n < 0) 
        return -1;
    if (n < 2) 
        return n;
    return FibonacciTail(n - 1, b, a + b);
}

//Debug.Assert(Power(2, 3) == 8);
//Debug.Assert(Power(2, -3) == 0.125);
//Debug.Assert(Power(2, 0) == 1);
//Debug.Assert(FastPower(2, 3) == 8);
//Debug.WriteLine(Power(2, 15));
//Debug.WriteLine(FastPower(2, 15));
//Debug.Assert(FastPower(2, 3) == 8);
//Debug.Assert(FastPower(2, -3) == -1);
//Debug.Assert(FastPower(2, 0) == 1);
//Debug.WriteLine(Fibonacci(6));
Debug.WriteLine(FibonacciTail(6));
