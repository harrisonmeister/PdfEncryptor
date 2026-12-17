# PdfEncryptor

A small Windows app for password-protecting PDF files, built on the [iText][itext] PDF library.

## Using it

1. Choose the input PDF. An output name is suggested for you; the input file is never changed.
2. Enter a password twice. It can't be recovered if you lose it, so keep the original PDF or store the password somewhere safe.
3. Click **Protect PDF**.

### Changing the defaults

Edit `appsettings.json`, next to the app, and restart it:

| Setting | Meaning |
|---|---|
| `InputFile` | PDF to select when the app starts |
| `OutputFolder` | Where to suggest saving protected files. Blank means beside the input file |
| `Encryption` | `Aes256` or `Aes128Compatibility` |
| `AllowEdit`, `AllowCopy`, `AllowFillIn`, `AllowAssembly`, `AllowAnnotations` | `true` or `false` |

Backslashes in paths must be doubled, such as `"C:\\Documents\\Protected"`. This file replaces the `.config` file
used by version 1, so copy across any settings you had changed.

## Encryption

| Option | What it writes | Opens in |
|---|---|---|
| **AES 256 bit** (default) | PDF 2.0 encryption (revision 6) | Acrobat X (2010) and later, and current versions of other readers |
| AES 128 bit | PDF 1.6 encryption (revision 4) | Acrobat 7 (2005) and later |

AES 256 bit is the strongest password encryption that PDF readers widely support. Only use AES 128 bit if
someone can't open the file otherwise, as its passwords are much faster to guess. Older and weaker
formats (RC4, and the AES 256 bit format from Acrobat 9) are deliberately not offered.

**The password matters more than the algorithm.** Use at least 12 characters, ideally several random words.

Some characters are rejected because PDF readers disagree about them, which could leave you with a file that
won't open with the right password:

- AES 256 bit: emoji, unusual spaces, superscripts and fractions. `£`, `€` and accented letters are fine.
- AES 128 bit: anything other than plain letters, numbers, spaces and common symbols, up to 32 characters.

### Limits

- **PDF options are requests, not protection.** Settings such as "Allow copy" rely on the PDF reader choosing to
  honour them. Anyone who can open the file can remove them.
- **Digital signatures stop being valid**, because encrypting rewrites the file. The app tells you when this happens.
- PDFs that are already protected are refused, including those that only restrict editing or copying.

### Files made with version 1

Version 1's AES 256 bit option used the weaker Acrobat 9 format, and passwords containing characters such as `£`
may not open in every reader. Protect anything sensitive again from the original PDF.

## Building

You need the [.NET 10 SDK][dotnet]. The app only runs on Windows, but you can build and test it on macOS or Linux too.

```
dotnet build src/PdfEncryptor.slnx
dotnet test --solution src/PdfEncryptor.slnx
```

To create a Windows `.exe` that runs without installing .NET:

```
dotnet publish src/PdfEncryptor.UI -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

Keep `appsettings.json` beside the `.exe` if you want to change the defaults.

| Project | Contents |
|---|---|
| `PdfEncryptor.UI` | The Windows Forms app |
| `PdfEncryptor.Core` | Encryption and password rules |
| `PdfEncryptor.Tests` | Tests for `PdfEncryptor.Core` |

## Licence

PdfEncryptor is licensed under the [AGPL][agpl], as is the iText library it uses.

iText is also available under a commercial licence. Using it in a closed-source product, or in a service
without sharing your source code, requires one. See [iText's licensing information][itext-licence].

[agpl]: LICENSE
[dotnet]: https://dotnet.microsoft.com/download
[itext]: https://itextpdf.com
[itext-licence]: https://itextpdf.com/how-buy/AGPLv3-license
