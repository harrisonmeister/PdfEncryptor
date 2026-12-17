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

using System.Text;
using iText.Kernel.Exceptions;
using iText.Kernel.Pdf;
using PdfEncryptor.Core;
using Xunit;

namespace PdfEncryptor.Tests;

public sealed class PdfProtectorTests : IDisposable
{
    private const string Password = "p\u00a3ssword for testing";

    private readonly string _folder = Directory.CreateTempSubdirectory("PdfEncryptorTests").FullName;
    private readonly string _input;
    private readonly string _output;

    public PdfProtectorTests()
    {
        _input = Path.Combine(_folder, "input.pdf");
        _output = Path.Combine(_folder, "output.pdf");

        CreatePdf(_input);
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private static void CreatePdf(string path, WriterProperties? properties = null, bool signed = false)
    {
        using var document = new PdfDocument(new PdfWriter(path, properties ?? new WriterProperties()));
        document.AddNewPage();
        document.AddNewPage();

        if (signed)
        {
            var form = new PdfDictionary();
            form.Put(PdfName.SigFlags, new PdfNumber(3));
            document.GetCatalog().Put(PdfName.AcroForm, form);
        }
    }

    private static PdfDocument Open(string path, string password) =>
        new(new PdfReader(
            new MemoryStream(File.ReadAllBytes(path)),
            new ReaderProperties().SetPassword(Encoding.UTF8.GetBytes(password))));

    private PdfProtectionRequest Request() =>
        new() { InputPath = _input, OutputPath = _output, Password = Password };

    [Fact]
    public void Aes256_uses_revision_6_by_default()
    {
        PdfProtector.Protect(Request());

        var raw = File.ReadAllText(_output, Encoding.Latin1);
        Assert.Contains("/AESV3", raw);
        Assert.Matches(@"/R\s+6\b", raw);
    }

    [Fact]
    public void Compatibility_mode_uses_aes_128()
    {
        PdfProtector.Protect(Request() with { Mode = EncryptionMode.Aes128Compatibility, Password = "plain password" });

        var raw = File.ReadAllText(_output, Encoding.Latin1);
        Assert.Contains("/AESV2", raw);
        Assert.Matches(@"/R\s+4\b", raw);
    }

    [Fact]
    public void Output_opens_only_with_the_password()
    {
        PdfProtector.Protect(Request());

        using var document = Open(_output, Password);
        Assert.Equal(2, document.GetNumberOfPages());
        Assert.Throws<BadPasswordException>(() => Open(_output, "wrong"));
    }

    [Fact]
    public void Password_does_not_give_owner_rights()
    {
        PdfProtector.Protect(Request());

        using var document = Open(_output, Password);
        Assert.False(document.GetReader().IsOpenedWithFullPermission());
    }

    [Fact]
    public void Existing_output_is_replaced()
    {
        File.WriteAllText(_output, "previous");

        PdfProtector.Protect(Request());

        using var document = Open(_output, Password);
        Assert.Equal(2, document.GetNumberOfPages());
    }

    [Theory]
    [InlineData("open-password")]
    [InlineData("")] // opens freely, but has an owner password
    public void Already_protected_input_fails_and_leaves_existing_output_alone(string userPassword)
    {
        CreatePdf(_input, new WriterProperties().SetStandardEncryption(
            Encoding.UTF8.GetBytes(userPassword),
            Encoding.UTF8.GetBytes("owner-password"),
            EncryptionConstants.ALLOW_PRINTING,
            EncryptionConstants.ENCRYPTION_AES_128));

        AssertFailsAndKeepsExistingOutput();
    }

    [Fact]
    public void Damaged_input_fails_and_leaves_existing_output_alone()
    {
        File.WriteAllText(_input, "%PDF-1.7 this is not really a PDF");

        AssertFailsAndKeepsExistingOutput();
    }

    [Fact]
    public void Permissions_match_the_request()
    {
        PdfProtector.Protect(Request() with { AllowCopy = true, AllowFillIn = true });

        using var document = Open(_output, Password);
        var permissions = document.GetReader().GetPermissions();
        Assert.True(Allows(EncryptionConstants.ALLOW_PRINTING));
        Assert.True(Allows(EncryptionConstants.ALLOW_COPY));
        Assert.True(Allows(EncryptionConstants.ALLOW_FILL_IN));
        Assert.False(Allows(EncryptionConstants.ALLOW_MODIFY_CONTENTS));
        Assert.False(Allows(EncryptionConstants.ALLOW_MODIFY_ANNOTATIONS));
        Assert.False(Allows(EncryptionConstants.ALLOW_ASSEMBLY));

        bool Allows(int permission) => (permissions & permission) == permission;
    }

    private void AssertFailsAndKeepsExistingOutput()
    {
        File.WriteAllText(_output, "previous");

        Assert.Throws<PdfProtectionException>(() => PdfProtector.Protect(Request()));

        Assert.Equal("previous", File.ReadAllText(_output));
        Assert.Equal(2, Directory.GetFiles(_folder).Length); // no temp file left behind
    }

    [Fact]
    public void Input_is_not_left_locked()
    {
        PdfProtector.Protect(Request());

        using var exclusive = new FileStream(_input, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    }

    [Fact]
    public void Output_cannot_be_the_input_written_differently()
    {
        var samePath = Path.Combine(_folder, ".", "INPUT.PDF");

        Assert.Throws<PdfProtectionException>(() => PdfProtector.Validate(Request() with { OutputPath = samePath }));
    }

    [Fact]
    public void Output_needs_a_pdf_extension()
    {
        var path = Path.Combine(_folder, "foopdf");

        Assert.Throws<PdfProtectionException>(() => PdfProtector.Validate(Request() with { OutputPath = path }));
    }

    [Fact]
    public void Signed_input_is_reported()
    {
        CreatePdf(_input, signed: true);

        Assert.True(PdfProtector.Protect(Request()).SignatureInvalidated);
    }
}
