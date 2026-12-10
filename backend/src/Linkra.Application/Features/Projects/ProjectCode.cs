using System.Text.RegularExpressions;

namespace Linkra.Application.Features.Projects;

public static class ProjectCode
{
    public const string FormatMessage = "Proje kodu harfle başlamalı, sadece harf ve rakam içermeli, 2-10 karakter olmalıdır.";

    private static readonly Regex Pattern = new("^[A-Za-z][A-Za-z0-9]{1,9}$");

    public static bool IsValid(string code) => Pattern.IsMatch(code.Trim());

    public static string Normalize(string code) => code.Trim().ToUpperInvariant();
}

 //static class: nesnesi oluşturulmaz, metotları doğrudan ProjectCode.Normalize(…) diye çağrılır. => ile yazılan metotlar tek satırlık gövdenin kısa yazımı.