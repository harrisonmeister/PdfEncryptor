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

public sealed record PdfProtectionRequest
{
    public required string InputPath { get; init; }
    public required string OutputPath { get; init; }

    /// <summary>The password needed to open the protected PDF.</summary>
    public required string Password { get; init; }

    public EncryptionMode Mode { get; init; } = EncryptionMode.Aes256;

    // Printing is always allowed. PDF readers choose whether to honour these settings;
    // only the password itself is enforced by encryption.
    public bool AllowEdit { get; init; }
    public bool AllowCopy { get; init; }
    public bool AllowFillIn { get; init; }
    public bool AllowAssembly { get; init; }
    public bool AllowAnnotations { get; init; }
}
