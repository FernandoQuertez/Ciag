using System;
using System.Collections.Generic;

class Ciag
{
    static void Main()
    {
        string text = "abc65asd7891das1dhyst654lokou98wess32";

        List<string> liczby = new List<string>();
        string obecnytext = "";

        foreach (char n in text)
        {
            if (char.IsDigit(n))
            {
                obecnytext += n;
            }
            else
            {
                if (obecnytext.Length > 0)
                {
                    liczby.Add(obecnytext);
                    obecnytext = "";
                }
            }
        }

        
        if (obecnytext.Length > 0)
            liczby.Add(obecnytext);

       
        foreach (string cyfry in liczby)
            Console.WriteLine(cyfry);
    }
}