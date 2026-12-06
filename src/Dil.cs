using System;
using System.Globalization;

namespace K55Kontrol
{
    // Arayuz dili: Windows dili Turkce ise Turkce, degilse Ingilizce.
    // K55_DIL=en / tr ortam degiskeniyle elle secilebilir (deneme icin).
    internal static partial class L
    {
        public static readonly bool TR =
            (Environment.GetEnvironmentVariable("K55_DIL") ?? CultureInfo.CurrentUICulture.TwoLetterISOLanguageName) == "tr";

        public static string T(string tr, string en) { return TR ? tr : en; }

        // Turkcede %50, Ingilizcede 50%.
        public static string Yuzde(int n) { return TR ? "%" + n : n + "%"; }
    }
}
