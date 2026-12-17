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

namespace PdfEncryptor.Core;

public enum EncryptionMode
{
    /// <summary>
    /// AES-256 as defined by PDF 2.0 (security handler revision 6). The strongest password
    /// protection in the PDF standard; opens in Acrobat X (2010) and later.
    /// </summary>
    Aes256,

    /// <summary>
    /// AES-128 (security handler revision 4), for readers too old for <see cref="Aes256"/>.
    /// Opens in Acrobat 7 (2005) and later. Passwords are much faster to guess than with AES-256.
    /// </summary>
    Aes128Compatibility
}
