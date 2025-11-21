using System;
using System.Globalization;
using System.Windows.Forms;

namespace lab10
{
    public partial class Form1 : Form
    {
        int N = 3;
        public double[,] Ja = new double[6, 6];
        public double[] X = new double[6];
        public double[] F = new double[6];
        public double[] Dx = new double[6];
        public double[] Fp = new double[6];

        public double EpsGlob = 1e-6;

        public Form1()
        {
            InitializeComponent();
        }

        // ===========================
        // 1. F(X)
        // ===========================
        public void FM(double[] X, ref double[] f)
        {
            f[1] = X[1] + Math.Exp(X[1] - 1.0)
                    + (X[2] + X[3]) * (X[2] + X[3]) - 27.0;

            f[2] = X[1] * Math.Exp(X[2] - 2.0)
                    + X[3] * X[3] - 10.0;

            f[3] = X[3] + Math.Sin(X[2] - 2.0)
                    + X[2] * X[2] - 7.0;
        }

        // ===========================
        // 2. JACOB(X0) — тільки ОДИН раз
        // ===========================
        public double[,] Jacob(double[] X)
        {
            double Q = EpsGlob / 100.0;
            int i, j;

            FM(X, ref F);

            for (j = 1; j <= N; j++)
            {
                X[j] += Q;
                FM(X, ref Fp);

                for (i = 1; i <= N; i++)
                    Ja[i, j] = (Fp[i] - F[i]) / Q;

                X[j] -= Q;
            }

            return Ja;
        }

        // ===========================
        // 3. LU-розклад (in-place)
        // ===========================
        public void DecompLU(double[,] A, int N, int[] perm)
        {
            for (int i = 1; i <= N; i++) perm[i] = i;

            for (int k = 1; k <= N; k++)
            {
                double max = Math.Abs(A[k, k]);
                int pivot = k;

                for (int i = k + 1; i <= N; i++)
                {
                    if (Math.Abs(A[i, k]) > max)
                    {
                        max = Math.Abs(A[i, k]);
                        pivot = i;
                    }
                }

                if (pivot != k)
                {
                    for (int j = 1; j <= N; j++)
                    {
                        double tmp = A[k, j];
                        A[k, j] = A[pivot, j];
                        A[pivot, j] = tmp;
                    }

                    int t = perm[k];
                    perm[k] = perm[pivot];
                    perm[pivot] = t;
                }

                for (int i = k + 1; i <= N; i++)
                {
                    A[i, k] /= A[k, k];

                    for (int j = k + 1; j <= N; j++)
                        A[i, j] -= A[i, k] * A[k, j];
                }
            }
        }

        // ===========================
        // 4. Розв’язання LUx=b
        // ===========================
        public void SolveLU(double[,] A, int[] perm, double[] b, ref double[] x, int N)
        {
            double[] y = new double[6];
            double[] pb = new double[6];

            for (int i = 1; i <= N; i++)
                pb[i] = b[perm[i]];

            for (int i = 1; i <= N; i++)
            {
                double sum = pb[i];
                for (int j = 1; j <= i - 1; j++)
                    sum -= A[i, j] * y[j];

                y[i] = sum;
            }

            for (int i = N; i >= 1; i--)
            {
                double sum = y[i];
                for (int j = i + 1; j <= N; j++)
                    sum -= A[i, j] * x[j];

                x[i] = sum / A[i, i];
            }
        }

        // ===========================
        // 5. Кнопка "Розв’язати"
        // ===========================
        private void buttonSolve_Click(object sender, EventArgs e)
        {
            try
            {
                N = (int)nud_N.Value;
                EpsGlob = double.Parse(textBoxEps.Text.Trim().Replace(',', '.'), CultureInfo.InvariantCulture);
                int Kmax = int.Parse(textBoxKmax.Text.Trim());

                for (int i = 1; i <= N; i++)
                {
                    string cell = (X0_dgv[0, i - 1].Value ?? "0").ToString();
                    X[i] = double.Parse(cell.Replace(',', '.'), CultureInfo.InvariantCulture);
                }

                // --- 1) Обчислити Якобі один раз ---
                Jacob(X);

                double[,] A = new double[6, 6];
                for (int i = 1; i <= N; i++)
                    for (int j = 1; j <= N; j++)
                        A[i, j] = Ja[i, j];

                // --- 2) LU ---
                int[] perm = new int[6];
                DecompLU(A, N, perm);

                // --- 3) Ітерації Ньютона ---
                double dxmax;
                int iter;

                for (iter = 1; iter <= Kmax; iter++)
                {
                    FM(X, ref F);

                    for (int i = 1; i <= N; i++) Dx[i] = 0.0;
                    SolveLU(A, perm, F, ref Dx, N);

                    dxmax = 0.0;
                    for (int i = 1; i <= N; i++)
                    {
                        X[i] -= Dx[i];
                        if (Math.Abs(Dx[i]) > dxmax)
                            dxmax = Math.Abs(Dx[i]);
                    }

                    if (dxmax < EpsGlob)
                    {
                        textBoxIter.Text = iter.ToString();
                        for (int i = 1; i <= N; i++)
                            Xres_dgv[0, i - 1].Value = X[i];

                        MessageBox.Show("Розв’язок знайдено!");
                        return;
                    }
                }

                MessageBox.Show("Збіжності не досягнуто.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        // ===========================
        // 6. Очистити
        // ===========================
        private void buttonClear_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < Math.Max(1, N); i++)
            {
                X0_dgv[0, i].Value = "";
                Xres_dgv[0, i].Value = "";
            }
            textBoxIter.Text = "";
        }

        // ===========================
        // 7. Вихід
        // ===========================
        private void buttonExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            X0_dgv.ColumnCount = 1;
            X0_dgv.RowCount = N;

            Xres_dgv.ColumnCount = 1;
            Xres_dgv.RowCount = N;

            X0_dgv.ColumnHeadersVisible = false;
            X0_dgv.RowHeadersVisible = false;
            Xres_dgv.ColumnHeadersVisible = false;
            Xres_dgv.RowHeadersVisible = false;
        }

        private void nud_N_ValueChanged(object sender, EventArgs e)
        {
            N = (int)nud_N.Value;

            X0_dgv.RowCount = N;
            Xres_dgv.RowCount = N;

            X0_dgv.ColumnCount = 1;
            Xres_dgv.ColumnCount = 1;

            for (int i = 0; i < N; i++)
            {
                X0_dgv[0, i].Value = "";
                Xres_dgv[0, i].Value = "";
            }
        }
    }
}