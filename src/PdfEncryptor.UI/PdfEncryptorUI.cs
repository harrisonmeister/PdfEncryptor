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

using PdfEncryptor.Core;

namespace PdfEncryptor.UI;

public partial class PdfEncryptorUI : Form
{
    // Where to suggest saving. Empty means beside the input file.
    private string _outputFolder = "";

    // The last output path this form filled in, so it can be updated without touching one the user typed.
    private string _suggestedOutputPath = "";

    public PdfEncryptorUI()
    {
        InitializeComponent();
    }

    private void PdfEncryptorUI_Load(object? sender, EventArgs e)
    {
        var (settings, error) = AppSettings.Load(AppContext.BaseDirectory);
        if (error != null)
        {
            Log(error, true);
        }

        allowEditCheckBox.Checked = settings.AllowEdit;
        allowCopyCheckBox.Checked = settings.AllowCopy;
        allowFillInCheckBox.Checked = settings.AllowFillIn;
        allowAssemblyCheckBox.Checked = settings.AllowAssembly;
        allowAnnotationsCheckBox.Checked = settings.AllowAnnotations;

        aes256RadioButton.Checked = settings.Encryption != EncryptionMode.Aes128Compatibility;
        aes128RadioButton.Checked = settings.Encryption == EncryptionMode.Aes128Compatibility;

        _outputFolder = settings.OutputFolder;
        if (!string.IsNullOrWhiteSpace(settings.InputFile))
        {
            inputPathTextBox.Text = settings.InputFile;
            SuggestOutputPath();
        }
    }

    private void inputFileButton_Click(object? sender, EventArgs e)
    {
        if (inputFileDialog.ShowDialog() == DialogResult.OK)
        {
            inputPathTextBox.Text = inputFileDialog.FileName;
            SuggestOutputPath();
        }
    }

    private void outputFolderButton_Click(object? sender, EventArgs e)
    {
        if (outputFolderDialog.ShowDialog() == DialogResult.OK)
        {
            _outputFolder = outputFolderDialog.SelectedPath;
            var name = string.IsNullOrWhiteSpace(inputPathTextBox.Text)
                ? $"PdfEncryptor-{DateTime.Now:yyyyMMdd-HHmmss}"
                : Path.GetFileNameWithoutExtension(inputPathTextBox.Text) + "-protected";

            _suggestedOutputPath = Path.Combine(_outputFolder, name + ".pdf");
            outputPathTextBox.Text = _suggestedOutputPath;
        }
    }

    private void SuggestOutputPath()
    {
        if (!string.IsNullOrWhiteSpace(outputPathTextBox.Text) && outputPathTextBox.Text != _suggestedOutputPath)
        {
            return;
        }

        var folder = string.IsNullOrWhiteSpace(_outputFolder)
            ? Path.GetDirectoryName(inputPathTextBox.Text) ?? ""
            : _outputFolder;

        _suggestedOutputPath = Path.Combine(folder, Path.GetFileNameWithoutExtension(inputPathTextBox.Text) + "-protected.pdf");
        outputPathTextBox.Text = _suggestedOutputPath;
    }

    private async void protectButton_Click(object? sender, EventArgs e)
    {
        var request = new PdfProtectionRequest
        {
            InputPath = inputPathTextBox.Text.Trim(),
            OutputPath = outputPathTextBox.Text.Trim(),
            Password = passwordTextBox.Text,
            Mode = aes128RadioButton.Checked ? EncryptionMode.Aes128Compatibility : EncryptionMode.Aes256,
            AllowEdit = allowEditCheckBox.Checked,
            AllowCopy = allowCopyCheckBox.Checked,
            AllowFillIn = allowFillInCheckBox.Checked,
            AllowAssembly = allowAssemblyCheckBox.Checked,
            AllowAnnotations = allowAnnotationsCheckBox.Checked
        };

        protectButton.Enabled = false;
        try
        {
            PdfProtector.Validate(request);

            if (passwordTextBox.Text != confirmPasswordTextBox.Text)
            {
                Log("The passwords don't match", true);
                return;
            }

            if (File.Exists(request.OutputPath) && !ConfirmOverwrite(request.OutputPath))
            {
                Log("Cancelled, the existing file was not changed");
                return;
            }

            var result = await Task.Run(() => PdfProtector.Protect(request));

            Log($"Password protected: {request.InputPath} to file: {request.OutputPath}");
            if (result.SignatureInvalidated)
            {
                Log("The input file was digitally signed. Signatures are not valid in the protected copy", true);
            }

            if (request.Password.Length < PasswordRules.RecommendedLength)
            {
                Log($"The password is short. Use {PasswordRules.RecommendedLength} or more characters for anything sensitive", true);
            }
        }
        catch (PdfProtectionException ex)
        {
            Log(ex.Message, true);
        }
        catch (Exception ex)
        {
            // An exception escaping an async void handler would close the app.
            Log($"Unexpected error: {ex.Message}", true);
        }
        finally
        {
            protectButton.Enabled = true;
        }
    }

    private bool ConfirmOverwrite(string path)
    {
        return MessageBox.Show(
            this,
            $"{path} already exists. Replace it?",
            "Replace file",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }

    private void Log(string message, bool isError = false)
    {
        var item = new ListViewItem(DateTime.Now.ToString("HH:mm:ss.fff"));
        item.SubItems.Add(message);
        item.ToolTipText = message;

        if (isError)
        {
            item.ForeColor = Color.Firebrick;
        }

        logListView.Items.Insert(0, item);
    }
}
