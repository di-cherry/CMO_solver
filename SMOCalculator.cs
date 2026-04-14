using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace СМО_решение_wpf
{
    public class SMOCalculator
    {
        private Dictionary<string, (string, double)> timeUnits;

        public SMOCalculator()
        {
            timeUnits = new Dictionary<string, (string, double)>
            {
                { "1", ("час", 1.0) },
                { "2", ("мин", 1.0 / 60) },
                { "3", ("сек", 1.0 / 3600) },
                { "4", ("сутки", 24.0) }
            };
        }

        private static double Factorial(int n)
        {
            double r = 1;
            for (int i = 1; i <= n; i++) r *= i;
            return r;
        }

        public string Calculate(string mode, string unit, double λ, double μ, int n, int m)
        {
            var sb = new StringBuilder();

            var (unitName, toHours) = timeUnits[unit];

            double λh = λ / toHours;
            double μh = μ / toHours;

            sb.AppendLine($"λ = {λh:F4} заявок/час");
            sb.AppendLine($"μ = {μh:F4} заявок/час\n");

            switch (mode)
            {
                case "1": return sb + CalcSingleReject(λh, μh);
                case "2": return sb + CalcMultiReject(λh, μh, n);
                case "3": return sb + CalcSingleQueue(λh, μh);
                case "4": return sb + CalcMultiQueue(λh, μh, n);
                case "5": return sb + CalcLimitedQueue(λh, μh, n, m);
                default: return "Неверный режим.";
            }
        }

        private string CalcSingleReject(double λ, double μ)
        {
            double p = λ / μ;
            double p0 = 1 / (1 + p);
            double p1 = p / (1 + p);

            return
                $"Одноканальная СМО с отказами\n" +
                $"ρ = {p:F4}\n" +
                $"p0 = {p0:F4} ({p0 * 100:F2}%)\n" +
                $"p1 = {p1:F4} ({p1 * 100:F2}%)\n" +
                $"Q = {p1:F4}\n" +
                $"A = {λ * p1:F4}\n" +
                $"Pотк = {p0:F4} ({p0 * 100:F2}%)\n";
        }

        private string CalcMultiReject(double λ, double μ, int n)
        {
            double ρ = λ / μ;

            double sum = 0;
            for (int k = 0; k <= n; k++)
                sum += Math.Pow(ρ, k) / Factorial(k);

            double p0 = 1 / sum;
            double PReject = (Math.Pow(ρ, n) / Factorial(n)) * p0;
            double Q = 1 - PReject;

            return
                $"Многоканальная СМО с отказами\n" +
                $"ρ = {ρ:F4}\n" +
                $"p0 = {p0:F4} ({p0 * 100:F2}%)\n" +
                $"Pотк = {PReject:F4} ({PReject * 100:F2}%)\n" +
                $"Q = {Q:F4}\n" +
                $"A = {λ * Q:F4}\n";
        }

        private string CalcSingleQueue(double λ, double μ)
        {
            double ρ = λ / μ;
            if (ρ >= 1)
                return "Система нестабильна (ρ ≥ 1)";

            double p0 = 1 - ρ;

            double Ls = ρ / (1 - ρ);
            double Lq = (ρ * ρ) / (1 - ρ);
            double Ws = Ls / λ;
            double Wq = Lq / λ;

            return
                $"Одноканальная СМО с бесконечной очередью\n" +
                $"ρ = {ρ:F4}\n" +
                $"p0 = {p0:F4} ({p0 * 100:F2}%)\n" +
                $"Lсист = {Ls:F4}\n" +
                $"Lоч = {Lq:F4}\n" +
                $"Wсист = {Ws * 60:F2} мин\n" +
                $"Wоч = {Wq * 60:F2} мин\n";
        }

        private string CalcMultiQueue(double λ, double μ, int n)
        {
            double ρ = λ / μ;
            double α = ρ / n;

            if (α >= 1)
                return "Система нестабильна (α ≥ 1)";

            double sum1 = 0;
            for (int k = 0; k < n; k++)
                sum1 += Math.Pow(ρ, k) / Factorial(k);

            double sum2 = Math.Pow(ρ, n) / (Factorial(n) * (1 - α));

            double p0 = 1 / (sum1 + sum2);
            double PAllBusy = (Math.Pow(ρ, n) / Factorial(n)) * p0;

            double Lq = (PAllBusy * α) / Math.Pow(1 - α, 2);
            double Ls = Lq + ρ;

            return
                $"Многоканальная СМО с бесконечной очередью\n" +
                $"ρ = {ρ:F4}\n" +
                $"α = {α:F4}\n" +
                $"p0 = {p0:F4} ({p0 * 100:F2}%)\n" +
                $"P(очереди) = {PAllBusy:F4} ({PAllBusy * 100:F2}%)\n" +
                $"Lоч = {Lq:F4}\n" +
                $"Lсист = {Ls:F4}\n" +
                $"Wоч = {Lq / λ * 60:F2} мин\n" +
                $"Wсист = {Ls / λ * 60:F2} мин\n";
        }
        private string CalcLimitedQueue(double λ, double μ, int n, int m)
        {
            double ρ = λ / μ;
            double α = ρ / n;

            double sum1 = 0;
            for (int k = 0; k < n; k++)
                sum1 += Math.Pow(ρ, k) / Factorial(k);

            double p0;
            if (α == 1)
            {
                p0 = 1 / (sum1 + (Math.Pow(ρ, n) / Factorial(n) * (m + 1)));
            }
            else
            {
                double sum2 = (Math.Pow(ρ, n) / Factorial(n)) *
                              ((1 - Math.Pow(α, m + 1)) / (1 - α));

                p0 = 1 / (sum1 + sum2);
            }

            double PReject = (Math.Pow(ρ, n + m) /
                              (Factorial(n) * Math.Pow(n, m))) * p0;

            double Q = 1 - PReject;

            return
                $"СМО с ограниченной очередью\n" +
                $"ρ = {ρ:F4}\n" +
                $"p0 = {p0:F4} ({p0 * 100:F2}%)\n" +
                $"Pотк = {PReject:F4} ({PReject * 100:F2}%)\n" +
                $"Q = {Q:F4}\n" +
                $"A = {λ * Q:F4}\n";
        }
    }
}