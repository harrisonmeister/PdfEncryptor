/*
    This file is part of the PdfEncryptor.UI, providing a user-friendly
    interface to encrypting pdfs, utilizing the iText PDF library.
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

    This library makes use of the iText PDF library.
    See https://itextpdf.com/how-buy/AGPLv3-license for their license information.
 */

using Microsoft.Extensions.Configuration;
using PdfEncryptor.Core;

namespace PdfEncryptor.UI;

/// <summary>The defaults shown when the app starts, read from appsettings.json.</summary>
internal sealed class AppSettings
{
    private const string FileName = "appsettings.json";

    public string InputFile { get; set; } = "";
    public string OutputFolder { get; set; } = "";
    public EncryptionMode Encryption { get; set; } = EncryptionMode.Aes256;
    public bool AllowEdit { get; set; }
    public bool AllowCopy { get; set; }
    public bool AllowFillIn { get; set; }
    public bool AllowAssembly { get; set; }
    public bool AllowAnnotations { get; set; }

    /// <summary>Reads the settings. If the file has a mistake in it, returns the built-in defaults and an error.</summary>
    public static (AppSettings Settings, string? Error) Load(string folder)
    {
        try
        {
            var settings = new ConfigurationBuilder()
                .SetBasePath(folder)
                .AddJsonFile(FileName, optional: true)
                .Build()
                .Get<AppSettings>();

            return (settings ?? new AppSettings(), null);
        }
        catch (Exception ex) when (ex is InvalidDataException or InvalidOperationException)
        {
            var reason = ex.InnerException?.Message ?? ex.Message;
            return (new AppSettings(), $"Using the default options because {FileName} couldn't be read: {reason}");
        }
    }
}
