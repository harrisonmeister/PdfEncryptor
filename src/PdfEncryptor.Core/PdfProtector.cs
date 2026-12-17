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

using System.Security.Cryptography;
using System.Text;
using iText.Kernel.Exceptions;
using iText.Kernel.Pdf;

namespace PdfEncryptor.Core;

/// <param name="SignatureInvalidated">
/// True if the input was digitally signed. Encrypting rewrites the file, which invalidates signatures.
/// </param>
public sealed record PdfProtectionResult(bool SignatureInvalidated);

public static class PdfProtector
{
    private const string OwnerPasswordCharacters =
        "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    /// <summary>Checks everything that can be checked without opening the PDF.</summary>
    /// <exception cref="PdfProtectionException">The request cannot be carried out.</exception>
    public static void Validate(PdfProtectionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.InputPath))
        {
            throw new PdfProtectionException("Input filename is empty");
        }

        if (string.IsNullOrWhiteSpace(request.OutputPath))
        {
            throw new PdfProtectionException("Output filename is empty");
        }

        string input, output;
        try
        {
            input = Path.GetFullPath(request.InputPath);
            output = Path.GetFullPath(request.OutputPath);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            throw new PdfProtectionException($"Input or output filename is not valid: {ex.Message}", ex);
        }

        if (!Path.GetExtension(output).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            throw new PdfProtectionException("Output filename doesn't end in \".pdf\"");
        }

        if (input.Equals(output, StringComparison.OrdinalIgnoreCase))
        {
            throw new PdfProtectionException("Input filename cannot be the same as the output filename");
        }

        if (!File.Exists(input))
        {
            throw new PdfProtectionException("Input file can't be found");
        }

        if (!Directory.Exists(Path.GetDirectoryName(output)))
        {
            throw new PdfProtectionException("Output folder can't be found");
        }

        if (PasswordRules.GetError(request.Password, request.Mode) is { } passwordError)
        {
            throw new PdfProtectionException(passwordError);
        }
    }

    /// <summary>
    /// Writes a password-protected copy of a PDF. An existing output file is only replaced
    /// once the new one has been written and reopened with the password.
    /// </summary>
    /// <exception cref="PdfProtectionException">The PDF could not be protected.</exception>
    public static PdfProtectionResult Protect(PdfProtectionRequest request)
    {
        Validate(request);

        var outputPath = Path.GetFullPath(request.OutputPath);
        var tempPath = Path.Combine(Path.GetDirectoryName(outputPath)!, $".{Guid.NewGuid():N}.tmp");

        try
        {
            var (pageCount, wasSigned) = WriteEncryptedCopy(request, tempPath);
            VerifyOpens(tempPath, request.Password, pageCount);
            File.Move(tempPath, outputPath, overwrite: true);

            return new PdfProtectionResult(wasSigned);
        }
        catch (BadPasswordException ex)
        {
            throw new PdfProtectionException("Input file is already protected", ex);
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException or UnauthorizedAccessException)
        {
            throw new PdfProtectionException($"Couldn't read or write the file: {ex.Message}", ex);
        }
        catch (Exception ex) when (ex is not PdfProtectionException)
        {
            // iText reports damaged files with several exception types, including its own IOException.
            throw new PdfProtectionException($"Couldn't protect the file, it may be damaged, in use or not a PDF: {ex.Message}", ex);
        }
        finally
        {
            TryDelete(tempPath);
        }
    }

    private static (int PageCount, bool WasSigned) WriteEncryptedCopy(PdfProtectionRequest request, string path)
    {
        using var input = new FileStream(request.InputPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        using var document = new PdfDocument(new PdfReader(input), new PdfWriter(output, CreateWriterProperties(request)));

        return (document.GetNumberOfPages(), IsSigned(document));
    }

    private static WriterProperties CreateWriterProperties(PdfProtectionRequest request)
    {
        var properties = new WriterProperties();
        var userPassword = EncodePassword(request.Password);

        // Without its own owner password, the document would give everyone who can open it owner rights,
        // making the permissions meaningless. Nobody needs to know it, so it is random and not kept.
        var ownerPassword = EncodePassword(RandomNumberGenerator.GetString(OwnerPasswordCharacters, 32));
        var permissions = GetPermissions(request);

        if (request.Mode == EncryptionMode.Aes128Compatibility)
        {
            return properties.SetStandardEncryption(
                userPassword, ownerPassword, permissions, EncryptionConstants.ENCRYPTION_AES_128);
        }

        // The version matters: for anything older than PDF 2.0, iText writes the weak Acrobat 9 form of
        // AES-256 (revision 5) instead of revision 6. The null turns off iText's optional tamper-detection
        // extension, which postdates most PDF readers.
        return properties
            .SetPdfVersion(PdfVersion.PDF_2_0)
            .SetStandardEncryption(
                userPassword, ownerPassword, permissions, EncryptionConstants.ENCRYPTION_AES_256, null);
    }

    // PasswordRules limits AES-128 passwords to ASCII, so UTF-8 is correct for both modes.
    private static byte[] EncodePassword(string password) => Encoding.UTF8.GetBytes(password);

    private static int GetPermissions(PdfProtectionRequest request)
    {
        var permissions = EncryptionConstants.ALLOW_PRINTING | EncryptionConstants.ALLOW_SCREENREADERS;

        if (request.AllowEdit)
        {
            permissions |= EncryptionConstants.ALLOW_MODIFY_CONTENTS;
        }

        if (request.AllowCopy)
        {
            permissions |= EncryptionConstants.ALLOW_COPY;
        }

        if (request.AllowFillIn)
        {
            permissions |= EncryptionConstants.ALLOW_FILL_IN;
        }

        if (request.AllowAssembly)
        {
            permissions |= EncryptionConstants.ALLOW_ASSEMBLY;
        }

        if (request.AllowAnnotations)
        {
            permissions |= EncryptionConstants.ALLOW_MODIFY_ANNOTATIONS;
        }

        return permissions;
    }

    private static bool IsSigned(PdfDocument document)
    {
        const int signaturesExist = 1;
        var form = document.GetCatalog().GetPdfObject().GetAsDictionary(PdfName.AcroForm);
        var flags = form?.GetAsNumber(PdfName.SigFlags)?.IntValue() ?? 0;
        return (flags & signaturesExist) != 0;
    }

    private static void VerifyOpens(string path, string password, int expectedPageCount)
    {
        int pageCount;
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            var properties = new ReaderProperties().SetPassword(EncodePassword(password));
            using var document = new PdfDocument(new PdfReader(stream, properties));
            pageCount = document.GetNumberOfPages();
        }
        catch (Exception ex)
        {
            throw new PdfProtectionException($"The protected file couldn't be reopened, so it was discarded: {ex.Message}", ex);
        }

        if (pageCount != expectedPageCount)
        {
            throw new PdfProtectionException("The protected file was missing pages, so it was discarded");
        }
    }

    private static void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Nothing useful to do, and the leftover file is encrypted. Don't hide the original error.
        }
    }
}
