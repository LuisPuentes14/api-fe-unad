using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Infraestructure.BuildPDFs.Templates.Abstract
{
    public abstract class PdfBuilder
    {
        protected string AmountToLetters(decimal valor, string moneda)
        {
            var entero = Convert.ToInt64(Math.Truncate(valor));
            var decimales = Convert.ToInt32(Math.Round((valor - entero) * 100, 2));

            var ret = NumberInWords(entero);

            switch (moneda)
            {
                case "COP":
                    moneda = "peso(s) colombiano(s)";
                    break;

                case "USD":
                    moneda = "dólar(es) estadounidense(s)";
                    break;

                case "EUR":
                    moneda = "euro(s)";
                    break;

                case "GBP":
                    moneda = "libra(s) esterlina(s)";
                    break;
            }

            if (decimales == 0)
                ret += " " + moneda + " exactos";
            else if (decimales == 1)
                ret += " " + moneda + " con un centavo";
            else ret += " " + moneda + " con " + NumberInWords(decimales) + " centavos";

            return ret;
        }

        protected string NumberInWords(double valor)
        {
            string ret = null;
            valor = Math.Truncate(valor);

            if (valor == 0) ret = "cero";
            else if (valor == 1) ret = "uno";
            else if (valor == 2) ret = "dos";
            else if (valor == 3) ret = "tres";
            else if (valor == 4) ret = "cuatro";
            else if (valor == 5) ret = "cinco";
            else if (valor == 6) ret = "seis";
            else if (valor == 7) ret = "siete";
            else if (valor == 8) ret = "ocho";
            else if (valor == 9) ret = "nueve";
            else if (valor == 10) ret = "diez";
            else if (valor == 11) ret = "once";
            else if (valor == 12) ret = "doce";
            else if (valor == 13) ret = "trece";
            else if (valor == 14) ret = "catorce";
            else if (valor == 15) ret = "quince";
            else if (valor < 20) ret = "dieci" + NumberInWords(valor - 10);
            else if (valor == 20) ret = "veinte";
            else if (valor < 30) ret = "veinti" + NumberInWords(valor - 20);
            else if (valor == 30) ret = "treinta";
            else if (valor == 40) ret = "cuarenta";
            else if (valor == 50) ret = "cincuenta";
            else if (valor == 60) ret = "sesenta";
            else if (valor == 70) ret = "setenta";
            else if (valor == 80) ret = "ochenta";
            else if (valor == 90) ret = "noventa";
            else if (valor < 100) ret = NumberInWords(Math.Truncate(valor / 10) * 10) + " Y " + NumberInWords(valor % 10);
            else if (valor == 100) ret = "cien";
            else if (valor < 200) ret = "ciento " + NumberInWords(valor - 100);
            else if ((valor == 200) || (valor == 300) || (valor == 400) || (valor == 600) || (valor == 800)) ret = NumberInWords(Math.Truncate(valor / 100)) + "cientos";
            else if (valor == 500) ret = "quinientos";
            else if (valor == 700) ret = "setecientos";
            else if (valor == 900) ret = "novecientos";
            else if (valor < 1000) ret = NumberInWords(Math.Truncate(valor / 100) * 100) + " " + NumberInWords(valor % 100);
            else if (valor == 1000) ret = "mil";
            else if (valor < 2000) ret = "mil " + NumberInWords(valor % 1000);
            else if (valor < 1000000)
            {
                ret = NumberInWords(Math.Truncate(valor / 1000)) + " mil";
                if ((valor % 1000) > 0)
                {
                    ret += " " + NumberInWords(valor % 1000);
                }
            }
            else if (valor == 1000000)
            {
                ret = "un millón";
            }
            else if (valor < 2000000)
            {
                ret = "un millón " + NumberInWords(valor % 1000000);
            }
            else if (valor < 1000000000000)
            {
                ret = NumberInWords(Math.Truncate(valor / 1000000)) + " millones ";
                if ((valor - Math.Truncate(valor / 1000000) * 1000000) > 0)
                {
                    ret += " " + NumberInWords(valor - Math.Truncate(valor / 1000000) * 1000000);
                }
            }
            else if (valor == 1000000000000) ret = "un billón";
            else if (valor < 2000000000000) ret = "un billón " + NumberInWords(valor - Math.Truncate(valor / 1000000000000) * 1000000000000);
            else
            {
                ret = NumberInWords(Math.Truncate(valor / 1000000000000)) + " billones";
                if ((valor - Math.Truncate(valor / 1000000000000) * 1000000000000) > 0)
                {
                    ret += " " + NumberInWords(valor - Math.Truncate(valor / 1000000000000) * 1000000000000);
                }
            }

            return ret;
        }
    }
}
