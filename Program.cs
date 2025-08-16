using System;
using System.Globalization;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        Console.Write("Digite um texto: ");
        string inputText = Console.ReadLine() ?? string.Empty;

        string textWithoutAccents = RemoveAccents(inputText);
        int holeCount = CountHoles(inputText);

        Console.WriteLine("\nTexto: " + inputText);
        Console.WriteLine("Quantidade de buracos: " + holeCount);
        Console.WriteLine("Texto sem acentos: " + textWithoutAccents);

        Console.Write("\nDeseja salvar em arquivo? (s/n): ");
        string resposta = Console.ReadLine()?.Trim().ToLower();

        if (resposta == "s")
        {
            SaveToFile(inputText, holeCount, textWithoutAccents);
        }

        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }

    static string RemoveAccents(string texto)
    {
        if (string.IsNullOrEmpty(texto))
            return texto;

        string normalized = texto.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();

        foreach (char c in normalized)
        {
            var uc = CharUnicodeInfo.GetUnicodeCategory(c);
            if (uc != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(c);
            }
        }

        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    static int CountHoles(string text)
    {
        if (string.IsNullOrEmpty(text))
            return 0;

        string normalized = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();

        foreach (char c in normalized)
        {
            var uc = CharUnicodeInfo.GetUnicodeCategory(c);
            if (uc != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(c);
            }
        }

        string cleaned = sb.ToString().Normalize(NormalizationForm.FormC).ToUpperInvariant();
        int total = 0;

        foreach (char ch in cleaned)
        {
            switch (ch)
            {
                case 'A':
                case 'D':
                case 'O':
                case 'P':
                case 'Q':
                case 'R':
                    total += 1;
                    break;
                case 'B':
                    total += 2;
                    break;
            }
        }

        return total;
    }

    static void SaveToFile(string originalText, int holeCount, string noAccentText)
    {
        string fileName = "Saida_Teste_Cezar.txt";
        bool fileExists = File.Exists(fileName);

        try
        {
            using (var sw = new StreamWriter(fileName, append: true, encoding: Encoding.UTF8))
            {
                if (fileExists)
                    sw.WriteLine(new string('-', 30));

                sw.WriteLine("Texto: " + originalText);
                sw.WriteLine("Quantidade de buracos: " + holeCount);
                sw.WriteLine("Texto sem acentos: " + noAccentText);
            }

            Console.WriteLine("Arquivo salvo em: " + Path.GetFullPath(fileName));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro ao salvar o arquivo: " + ex.Message);
        }
    }
}
