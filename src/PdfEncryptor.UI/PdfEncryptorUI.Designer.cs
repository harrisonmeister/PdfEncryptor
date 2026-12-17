namespace PdfEncryptor.UI;

partial class PdfEncryptorUI
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        allowPrintCheckBox = new CheckBox();
        inputPathTextBox = new TextBox();
        inputPathLabel = new Label();
        outputPathLabel = new Label();
        outputPathTextBox = new TextBox();
        outputFolderDialog = new FolderBrowserDialog();
        outputFolderButton = new Button();
        inputFileButton = new Button();
        inputFileDialog = new OpenFileDialog();
        allowEditCheckBox = new CheckBox();
        logLabel = new Label();
        passwordTextBox = new TextBox();
        passwordLabel = new Label();
        confirmPasswordTextBox = new TextBox();
        confirmPasswordLabel = new Label();
        aes128RadioButton = new RadioButton();
        aes256RadioButton = new RadioButton();
        optionsGroupBox = new GroupBox();
        allowAssemblyCheckBox = new CheckBox();
        allowAnnotationsCheckBox = new CheckBox();
        allowFillInCheckBox = new CheckBox();
        allowCopyCheckBox = new CheckBox();
        encryptionGroupBox = new GroupBox();
        protectButton = new Button();
        logListView = new ListView();
        timeColumn = new ColumnHeader();
        messageColumn = new ColumnHeader();
        optionsGroupBox.SuspendLayout();
        encryptionGroupBox.SuspendLayout();
        SuspendLayout();
        // 
        // allowPrintCheckBox
        // 
        allowPrintCheckBox.AutoSize = true;
        allowPrintCheckBox.Checked = true;
        allowPrintCheckBox.CheckState = CheckState.Checked;
        allowPrintCheckBox.Enabled = false;
        allowPrintCheckBox.Location = new Point(6, 19);
        allowPrintCheckBox.Name = "allowPrintCheckBox";
        allowPrintCheckBox.Size = new Size(74, 17);
        allowPrintCheckBox.TabIndex = 0;
        allowPrintCheckBox.Text = "Allow print";
        allowPrintCheckBox.UseVisualStyleBackColor = true;
        // 
        // inputPathTextBox
        // 
        inputPathTextBox.Location = new Point(12, 33);
        inputPathTextBox.Name = "inputPathTextBox";
        inputPathTextBox.Size = new Size(294, 20);
        inputPathTextBox.TabIndex = 1;
        // 
        // inputPathLabel
        // 
        inputPathLabel.AutoSize = true;
        inputPathLabel.Location = new Point(9, 17);
        inputPathLabel.Name = "inputPathLabel";
        inputPathLabel.Size = new Size(95, 13);
        inputPathLabel.TabIndex = 2;
        inputPathLabel.Text = "Input PDF file path";
        // 
        // outputPathLabel
        // 
        outputPathLabel.AutoSize = true;
        outputPathLabel.Location = new Point(9, 56);
        outputPathLabel.Name = "outputPathLabel";
        outputPathLabel.Size = new Size(103, 13);
        outputPathLabel.TabIndex = 4;
        outputPathLabel.Text = "Output PDF file path";
        // 
        // outputPathTextBox
        // 
        outputPathTextBox.Location = new Point(12, 75);
        outputPathTextBox.Name = "outputPathTextBox";
        outputPathTextBox.Size = new Size(294, 20);
        outputPathTextBox.TabIndex = 3;
        // 
        // outputFolderButton
        // 
        outputFolderButton.Location = new Point(313, 75);
        outputFolderButton.Name = "outputFolderButton";
        outputFolderButton.Size = new Size(29, 20);
        outputFolderButton.TabIndex = 5;
        outputFolderButton.Text = "...";
        outputFolderButton.UseVisualStyleBackColor = true;
        outputFolderButton.Click += outputFolderButton_Click;
        // 
        // inputFileButton
        // 
        inputFileButton.Location = new Point(313, 33);
        inputFileButton.Name = "inputFileButton";
        inputFileButton.Size = new Size(29, 20);
        inputFileButton.TabIndex = 6;
        inputFileButton.Text = "...";
        inputFileButton.UseVisualStyleBackColor = true;
        inputFileButton.Click += inputFileButton_Click;
        // 
        // inputFileDialog
        // 
        inputFileDialog.DefaultExt = "pdf";
        inputFileDialog.Filter = "PDF files|*.pdf|All files|*.*";
        // 
        // allowEditCheckBox
        // 
        allowEditCheckBox.AutoSize = true;
        allowEditCheckBox.Location = new Point(6, 42);
        allowEditCheckBox.Name = "allowEditCheckBox";
        allowEditCheckBox.Size = new Size(71, 17);
        allowEditCheckBox.TabIndex = 7;
        allowEditCheckBox.Text = "Allow edit";
        allowEditCheckBox.UseVisualStyleBackColor = true;
        // 
        // logLabel
        // 
        logLabel.AutoSize = true;
        logLabel.Location = new Point(12, 192);
        logLabel.Name = "logLabel";
        logLabel.Size = new Size(39, 13);
        logLabel.TabIndex = 9;
        logLabel.Text = "Output";
        // 
        // passwordTextBox
        // 
        passwordTextBox.Location = new Point(12, 115);
        passwordTextBox.Name = "passwordTextBox";
        passwordTextBox.Size = new Size(294, 20);
        passwordTextBox.TabIndex = 10;
        passwordTextBox.UseSystemPasswordChar = true;
        // 
        // passwordLabel
        // 
        passwordLabel.AutoSize = true;
        passwordLabel.Location = new Point(9, 99);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Size = new Size(77, 13);
        passwordLabel.TabIndex = 11;
        passwordLabel.Text = "PDF Password";
        // 
        // confirmPasswordTextBox
        // 
        confirmPasswordTextBox.Location = new Point(12, 155);
        confirmPasswordTextBox.Name = "confirmPasswordTextBox";
        confirmPasswordTextBox.Size = new Size(294, 20);
        confirmPasswordTextBox.TabIndex = 11;
        confirmPasswordTextBox.UseSystemPasswordChar = true;
        // 
        // confirmPasswordLabel
        // 
        confirmPasswordLabel.AutoSize = true;
        confirmPasswordLabel.Location = new Point(9, 139);
        confirmPasswordLabel.Name = "confirmPasswordLabel";
        confirmPasswordLabel.Size = new Size(90, 13);
        confirmPasswordLabel.TabIndex = 12;
        confirmPasswordLabel.Text = "Confirm password";
        // 
        // aes128RadioButton
        // 
        aes128RadioButton.AutoSize = true;
        aes128RadioButton.Location = new Point(6, 38);
        aes128RadioButton.Name = "aes128RadioButton";
        aes128RadioButton.Size = new Size(155, 17);
        aes128RadioButton.TabIndex = 14;
        aes128RadioButton.Text = "AES 128 bit (old readers only)";
        aes128RadioButton.UseVisualStyleBackColor = true;
        // 
        // aes256RadioButton
        // 
        aes256RadioButton.AutoSize = true;
        aes256RadioButton.Checked = true;
        aes256RadioButton.Location = new Point(6, 17);
        aes256RadioButton.Name = "aes256RadioButton";
        aes256RadioButton.Size = new Size(155, 17);
        aes256RadioButton.TabIndex = 13;
        aes256RadioButton.TabStop = true;
        aes256RadioButton.Text = "AES 256 bit (recommended)";
        aes256RadioButton.UseVisualStyleBackColor = true;
        // 
        // optionsGroupBox
        // 
        optionsGroupBox.Controls.Add(allowAssemblyCheckBox);
        optionsGroupBox.Controls.Add(allowAnnotationsCheckBox);
        optionsGroupBox.Controls.Add(allowFillInCheckBox);
        optionsGroupBox.Controls.Add(allowCopyCheckBox);
        optionsGroupBox.Controls.Add(allowPrintCheckBox);
        optionsGroupBox.Controls.Add(allowEditCheckBox);
        optionsGroupBox.Location = new Point(363, 17);
        optionsGroupBox.Name = "optionsGroupBox";
        optionsGroupBox.Size = new Size(195, 95);
        optionsGroupBox.TabIndex = 16;
        optionsGroupBox.TabStop = false;
        optionsGroupBox.Text = "PDF Options";
        // 
        // allowAssemblyCheckBox
        // 
        allowAssemblyCheckBox.AutoSize = true;
        allowAssemblyCheckBox.Location = new Point(86, 42);
        allowAssemblyCheckBox.Name = "allowAssemblyCheckBox";
        allowAssemblyCheckBox.Size = new Size(97, 17);
        allowAssemblyCheckBox.TabIndex = 20;
        allowAssemblyCheckBox.Text = "Allow assembly";
        allowAssemblyCheckBox.UseVisualStyleBackColor = true;
        // 
        // allowAnnotationsCheckBox
        // 
        allowAnnotationsCheckBox.AutoSize = true;
        allowAnnotationsCheckBox.Location = new Point(86, 65);
        allowAnnotationsCheckBox.Name = "allowAnnotationsCheckBox";
        allowAnnotationsCheckBox.Size = new Size(109, 17);
        allowAnnotationsCheckBox.TabIndex = 19;
        allowAnnotationsCheckBox.Text = "Allow annotations";
        allowAnnotationsCheckBox.UseVisualStyleBackColor = true;
        // 
        // allowFillInCheckBox
        // 
        allowFillInCheckBox.AutoSize = true;
        allowFillInCheckBox.Location = new Point(86, 19);
        allowFillInCheckBox.Name = "allowFillInCheckBox";
        allowFillInCheckBox.Size = new Size(74, 17);
        allowFillInCheckBox.TabIndex = 9;
        allowFillInCheckBox.Text = "Allow fill-in";
        allowFillInCheckBox.UseVisualStyleBackColor = true;
        // 
        // allowCopyCheckBox
        // 
        allowCopyCheckBox.AutoSize = true;
        allowCopyCheckBox.Location = new Point(6, 65);
        allowCopyCheckBox.Name = "allowCopyCheckBox";
        allowCopyCheckBox.Size = new Size(77, 17);
        allowCopyCheckBox.TabIndex = 8;
        allowCopyCheckBox.Text = "Allow copy";
        allowCopyCheckBox.UseVisualStyleBackColor = true;
        // 
        // encryptionGroupBox
        // 
        encryptionGroupBox.Controls.Add(aes128RadioButton);
        encryptionGroupBox.Controls.Add(aes256RadioButton);
        encryptionGroupBox.Location = new Point(363, 118);
        encryptionGroupBox.Name = "encryptionGroupBox";
        encryptionGroupBox.Size = new Size(195, 62);
        encryptionGroupBox.TabIndex = 17;
        encryptionGroupBox.TabStop = false;
        encryptionGroupBox.Text = "Encryption";
        // 
        // protectButton
        // 
        protectButton.Location = new Point(470, 184);
        protectButton.Name = "protectButton";
        protectButton.Size = new Size(88, 27);
        protectButton.TabIndex = 18;
        protectButton.Text = "Protect PDF";
        protectButton.UseVisualStyleBackColor = true;
        protectButton.Click += protectButton_Click;
        // 
        // logListView
        // 
        logListView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        logListView.Columns.AddRange(new ColumnHeader[] { timeColumn, messageColumn });
        logListView.Location = new Point(15, 217);
        logListView.Name = "logListView";
        logListView.ShowItemToolTips = true;
        logListView.Size = new Size(559, 221);
        logListView.TabIndex = 19;
        logListView.UseCompatibleStateImageBehavior = false;
        logListView.View = View.Details;
        // 
        // timeColumn
        // 
        timeColumn.Text = "Time";
        timeColumn.Width = 80;
        // 
        // messageColumn
        // 
        messageColumn.Text = "Message";
        messageColumn.Width = 471;
        // 
        // PdfEncryptorUI
        // 
        AutoScaleDimensions = new SizeF(6F, 13F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(586, 450);
        Controls.Add(logListView);
        Controls.Add(protectButton);
        Controls.Add(encryptionGroupBox);
        Controls.Add(optionsGroupBox);
        Controls.Add(confirmPasswordLabel);
        Controls.Add(confirmPasswordTextBox);
        Controls.Add(passwordLabel);
        Controls.Add(passwordTextBox);
        Controls.Add(logLabel);
        Controls.Add(inputFileButton);
        Controls.Add(outputFolderButton);
        Controls.Add(outputPathLabel);
        Controls.Add(outputPathTextBox);
        Controls.Add(inputPathLabel);
        Controls.Add(inputPathTextBox);
        Name = "PdfEncryptorUI";
        Text = "Pdf Encryptor";
        Load += PdfEncryptorUI_Load;
        optionsGroupBox.ResumeLayout(false);
        optionsGroupBox.PerformLayout();
        encryptionGroupBox.ResumeLayout(false);
        encryptionGroupBox.PerformLayout();
        ResumeLayout(false);
        PerformLayout();

    }

    #endregion

    private CheckBox allowPrintCheckBox;
    private TextBox inputPathTextBox;
    private Label inputPathLabel;
    private Label outputPathLabel;
    private TextBox outputPathTextBox;
    private FolderBrowserDialog outputFolderDialog;
    private Button outputFolderButton;
    private Button inputFileButton;
    private OpenFileDialog inputFileDialog;
    private CheckBox allowEditCheckBox;
    private Label logLabel;
    private TextBox passwordTextBox;
    private Label passwordLabel;
    private TextBox confirmPasswordTextBox;
    private Label confirmPasswordLabel;
    private RadioButton aes128RadioButton;
    private RadioButton aes256RadioButton;
    private GroupBox optionsGroupBox;
    private GroupBox encryptionGroupBox;
    private Button protectButton;
    private CheckBox allowCopyCheckBox;
    private CheckBox allowFillInCheckBox;
    private CheckBox allowAnnotationsCheckBox;
    private CheckBox allowAssemblyCheckBox;
    private ListView logListView;
    private ColumnHeader timeColumn;
    private ColumnHeader messageColumn;
}
