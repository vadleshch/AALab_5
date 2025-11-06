using AALab_5;


Matrix A = new Matrix(5, 5);

A = randomM(5);
print(A);

Matrix B = new Matrix(5, 5);

B = randomM(5);
//print(B);

Matrix C = Matrix.mul(A, B);
//print(C);

Matrix D = new Matrix(5, 5);

(B, C, D) = Matrix.decomposition(A);
print(B);
print(C);
print(D);
D = Matrix.mul(D, A);
print(D);

D = Matrix.mul(B, C);
print(D);


Matrix At = new Matrix(10, 10);

At.M = new double[,]
{
    { 23, -4, -5, 6, -1, -2 },
    { -2, 15, 6, -4, 5, 6 },
    { 3, -4, 22, 1, -5, -5 },
    { -4, -2, -2, 21, 4, -5 },
    { 3, -2, 6, 5, 24, 3 },
    {  1, -2, 2, 4, -1, 25 }
};
Matrix bt = new Matrix(10, 1);
bt.M = new double[,]{{-44},{13},{-26},{24},{58},{77}};

Matrix x = SolvebyLUP(At, bt);
print(x);

Matrix SolvebyLUP(Matrix A, Matrix b)
{
    int n = A.M.GetLength(0);
    Matrix L = new Matrix(n, n);
    Matrix U = new Matrix(n, n);
    Matrix P = new Matrix(n, n);
    (L, U, P) = Matrix.decomposition(A);
    Matrix Pb = Matrix.mul(P, b);
    Matrix y = new Matrix(n);
    for (int i = 0; i < n; i++)
    {
        double v = Pb.M[i, 0];
        for (int j = 0; j < i; j++)
        {
            v -= L.M[i, j] * y.M[j, 0];
        }
        y.M[i, 0] = v;
    }
    Matrix x = new Matrix(n);
    for (int i = n - 1; i >= 0; i--)
    {
        double v = y.M[i, 0];
        for (int j = i + 1; j < n; j++)
        {
            v -= U.M[i, j] * x.M[j, 0];
        }
        x.M[i, 0] = v / U.M[i, i];
    }
    return x;
}

void print(Matrix M)
{
    string str = "";
    for (int i = 0; i < M.M.GetLength(0); i++)
    {
        for (int j = 0; j < M.M.GetLength(1); j++)
        {
            str += Convert.ToString(Math.Round(M.M[i, j], 2))+ " ";
        }
        Console.WriteLine(str);
        str = "";
    }
}

Matrix randomM (int n)
{
    //генерує рандомну квадратну матрицю
    Matrix A = new Matrix(n, n);
    Random r = new Random();
    for (int i = 0; i < n; i++)
    {
        for (int j = 0; j < n; j++)
        {
            A.M[i, j] = r.Next(1, 10);
        }
    }
    return A;
}
