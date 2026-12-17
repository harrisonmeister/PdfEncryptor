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

using PdfEncryptor.Core;
using Xunit;

namespace PdfEncryptor.Tests;

public class PasswordRulesTests
{
    [Theory]
    [InlineData("correct horse battery")]
    [InlineData("p\u00a3ssword")] // pound sign
    [InlineData("p\u20acssword")] // euro sign
    [InlineData("p\u00e4ssword")] // a with umlaut
    public void Aes256_accepts_passwords_readers_agree_on(string password)
    {
        Assert.Null(PasswordRules.GetError(password, EncryptionMode.Aes256));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("x\u00b2")] // superscript 2
    [InlineData("e\u0301a")] // e followed by a combining accent
    [InlineData("a\u00a0b")] // non-breaking space
    [InlineData("a\u00adb")] // soft hyphen
    [InlineData("smile\ud83d\ude00")] // emoji
    public void Aes256_rejects_passwords_readers_disagree_on(string password)
    {
        Assert.NotNull(PasswordRules.GetError(password, EncryptionMode.Aes256));
    }

    [Fact]
    public void Aes128_only_accepts_ascii_up_to_32_characters()
    {
        Assert.Null(PasswordRules.GetError(new string('a', 32), EncryptionMode.Aes128Compatibility));
        Assert.NotNull(PasswordRules.GetError(new string('a', 33), EncryptionMode.Aes128Compatibility));
        Assert.NotNull(PasswordRules.GetError("p\u00a3ssword", EncryptionMode.Aes128Compatibility));
    }
}
