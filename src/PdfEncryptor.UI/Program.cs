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

namespace PdfEncryptor.UI;

internal static class Program
{
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new PdfEncryptorUI());
    }
}
