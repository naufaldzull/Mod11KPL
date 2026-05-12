namespace MatematikaLibraries;

public class MatematikaLibraries
{
    public static int FPB(int input1, int input2)
    {
        while (input2 != 0)
        {
            int temp = input2;
            input2 = input1 % input2;
            input1 = temp;
        }

        return input1;
    }

    public static int KPK(int input1, int input2)
    {
        int max = Math.Max(input1, input2);
        int min = Math.Min(input1, input2);
        int result = max;

        while (result % min != 0)
        {
            result += max;
        }

        return result;
    }

    public static string Turunan(int[] persamaan)
    {
        int n = persamaan.Length - 1;
        int[] turunan = new int[n];

        for (int i = 0; i < n; i++)
        {
            turunan[i] = persamaan[i] * (n - i);
        }

        string result = "";

        for (int i = 0; i < n; i++)
        {
            int pangkat = n - i - 1;

            if (turunan[i] > 0 && result != "")
            {
                result += " + ";
            }
            else if (turunan[i] < 0)
            {
                result += " - ";
            }

            int nilai = Math.Abs(turunan[i]);

            if (pangkat > 1)
            {
                result += nilai + "x^" + pangkat;
            }
            else if (pangkat == 1)
            {
                result += nilai + "x";
            }
            else
            {
                result += nilai;
            }
        }

        return result;
    }

    public static string Integral(int[] persamaan)
    {
        int derajat = persamaan.Length - 1;
        string result = "";

        for (int i = 0; i < persamaan.Length; i++)
        {
            int koef = persamaan[i];
            int pangkat = derajat - i + 1;

            double hasil = (double)koef / pangkat;

            if (hasil > 0 && result != "")
            {
                result += " + ";
            }
            else if (hasil < 0)
            {
                result += " - ";
                hasil = Math.Abs(hasil);
            }

            if (hasil == 1 && pangkat > 0)
            {
                result += "";
            }
            else if (hasil % 1 == 0)
            {
                result += ((int)hasil);
            }
            else
            {
                result += hasil;
            }

            if (pangkat > 1)
            {
                result += "x^" + pangkat;
            }
            else if (pangkat == 1)
            {
                result += "x";
            }
        }

        result += " + C";

        return result;
    }
}