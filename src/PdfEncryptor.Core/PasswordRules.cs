/*
    This file is part of PdfEncryptor, a user-friendly interface for
    password-protecting PDF files, utilizing the iText library.
    Copyright (c) 2018-2026 Mark Harrison.
    Contact via https://github.com/harrisonmeister/PdfEncryptor/issues

    This program is free software: you can redistribute it and/or modify
    it under the terms of the GNU Affero General Public License as
    published by the Free Software Foundation, either version 3 of the
    License, or (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU Affero General Public License for more details.

    You should have received a copy of the GNU Affero General Public License
    along with this program. If not, see <https://www.gnu.org/licenses/>
 */

using System.Globalization;
using System.Text;

namespace PdfEncryptor.Core;

/// <summary>
/// Rejects passwords that PDF readers are known to interpret differently from one another,
/// because the result would be a PDF that some people cannot open with the right password.
/// </summary>
public static class PasswordRules
{
    public const int RecommendedLength = 12;

    private const int MaxAes128Characters = 32;
    private const int MaxAes256Bytes = 127;

    /// <returns>A message describing the problem, or null if the password is usable.</returns>
    public static string? GetError(string password, EncryptionMode mode)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            return "No password chosen";
        }

        return mode == EncryptionMode.Aes128Compatibility
            ? GetAes128Error(password)
            : GetAes256Error(password);
    }

    private static string? GetAes128Error(string password)
    {
        // Longer passwords are silently cut to 32 characters by the PDF format.
        if (password.Length > MaxAes128Characters)
        {
            return $"AES 128 bit passwords can be at most {MaxAes128Characters} characters";
        }

        // Readers disagree on how to encode anything else, including the pound sign.
        if (password.Any(c => c is < ' ' or > '~'))
        {
            return "AES 128 bit passwords can only use plain letters, numbers and symbols (not £ or €)";
        }

        return null;
    }

    private static string? GetAes256Error(string password)
    {
        foreach (var c in password)
        {
            var isUnreliable = char.GetUnicodeCategory(c) switch
            {
                UnicodeCategory.Control or UnicodeCategory.Format => true,
                UnicodeCategory.Surrogate or UnicodeCategory.PrivateUse => true,
                UnicodeCategory.OtherNotAssigned => true,
                UnicodeCategory.SpaceSeparator => c != ' ',
                _ => false
            };

            if (isUnreliable)
            {
                return "Emoji, unusual spaces and hidden characters don't work in all PDF readers";
            }
        }

        // PDF 2.0 says passwords are normalised (e.g. a superscript 2 becomes 2) but many readers skip that step.
        if (!password.IsNormalized(NormalizationForm.FormKC))
        {
            return "Superscripts, fractions and similar characters don't work in all PDF readers";
        }

        if (Encoding.UTF8.GetByteCount(password) > MaxAes256Bytes)
        {
            return "The password is too long";
        }

        return null;
    }
}
