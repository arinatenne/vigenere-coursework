namespace VigenereServer.Services;

public static class VigenereCipher
{
    private const string Alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

    private static int IndexOf(char c, bool upper)
    {
        var ch = upper ? char.ToUpper(c) : char.ToLower(c);
        return Alphabet.IndexOf(ch);
    }

    public static string Encrypt(string text, string key)
    {
        if (string.IsNullOrEmpty(key)) throw new ArgumentException("Ключ пуст");
        var result = new char[text.Length];
        int keyPos = 0;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            bool upper = char.IsUpper(c);
            int idx = IndexOf(c, upper);

            if (idx < 0) { result[i] = c; continue; }

            int k = IndexOf(key[keyPos % key.Length], true);
            if (k < 0) throw new ArgumentException("Ключ должен содержать только русские буквы");

            int newIdx = (idx + k) % Alphabet.Length;
            result[i] = upper ? Alphabet[newIdx] : char.ToLower(Alphabet[newIdx]);
            keyPos++;
        }
        return new string(result);
    }

    public static string Decrypt(string text, string key)
    {
        if (string.IsNullOrEmpty(key)) throw new ArgumentException("Ключ пуст");
        var result = new char[text.Length];
        int keyPos = 0;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            bool upper = char.IsUpper(c);
            int idx = IndexOf(c, upper);

            if (idx < 0) { result[i] = c; continue; }

            int k = IndexOf(key[keyPos % key.Length], true);
            if (k < 0) throw new ArgumentException("Ключ должен содержать только русские буквы");

            int newIdx = (idx - k + Alphabet.Length) % Alphabet.Length;
            result[i] = upper ? Alphabet[newIdx] : char.ToLower(Alphabet[newIdx]);
            keyPos++;
        }
        return new string(result);
    }
}