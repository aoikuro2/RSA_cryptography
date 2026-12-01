using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RSA_cryptography
{
    public partial class Form1 : Form
    {
        private static readonly Color Canvas = Color.FromArgb(244, 244, 239);
        private static readonly Color Paper = Color.White;
        private static readonly Color Ink = Color.FromArgb(35, 49, 43);
        private static readonly Color Muted = Color.FromArgb(112, 124, 116);
        private static readonly Color Forest = Color.FromArgb(36, 66, 55);
        private static readonly Color ForestDark = Color.FromArgb(27, 47, 40);
        private static readonly Color Sage = Color.FromArgb(218, 230, 218);
        private static readonly Color Brass = Color.FromArgb(171, 135, 87);
        private static readonly Color Line = Color.FromArgb(226, 229, 222);
        private static readonly Color Soft = Color.FromArgb(248, 249, 246);

        private readonly IRsaEngine _rsaEngine;
        private RsaKeyMaterial _currentKeys;
        private TextBox txtP;
        private TextBox txtQ;
        private TextBox txtE;
        private TextBox txtN;
        private TextBox txtPhi;
        private TextBox txtD;
        private TextBox txtPlaintext;
        private TextBox txtCiphertextOutput;
        private TextBox txtCiphertextInput;
        private TextBox txtDecryptedOutput;
        private RichTextBox rtbTrace;
        private Label lblKeyStatus;
        private Label lblStatus;
        private Button btnGenerateKeys;
        private Button btnEncrypt;
        private Button btnDecrypt;
        private Button btnClear;
        private Button btnCopyCiphertext;
        private Button btnUseCiphertext;

        private Panel mainScroll;
        private FlowLayoutPanel contentFlow;
        private TableLayoutPanel headerPanel;
        private CardPanel workflowCard;
        private TableLayoutPanel workspaceRow;
        private CardPanel keyCard;
        private TableLayoutPanel operationsColumn;
        private CardPanel encryptCard;
        private CardPanel decryptCard;
        private CardPanel traceCard;

        public Form1() : this(new PendingRsaEngine())
        {
        }

        public Form1(IRsaEngine rsaEngine)
        {
            if (rsaEngine == null) throw new ArgumentNullException("rsaEngine");
            _rsaEngine = rsaEngine;
            BuildInterface();
        }

        private void BuildInterface()
        {
            Text = "RSA Workbench";
            AutoScaleMode = AutoScaleMode.Font;
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1060, 720);
            Size = new Size(1440, 960);
            BackColor = Canvas;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            DoubleBuffered = true;

            TableLayoutPanel shell = new TableLayoutPanel();
            shell.Name = "layoutShell";
            shell.Dock = DockStyle.Fill;
            shell.Margin = new Padding(0);
            shell.Padding = new Padding(0);
            shell.ColumnCount = 2;
            shell.RowCount = 1;
            shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 272F));
            shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(shell);

            shell.Controls.Add(BuildSidebar(), 0, 0);

            mainScroll = new Panel();
            mainScroll.Name = "pnlMainScroll";
            mainScroll.Dock = DockStyle.Fill;
            mainScroll.AutoScroll = true;
            mainScroll.BackColor = Canvas;
            mainScroll.Padding = new Padding(0);
            shell.Controls.Add(mainScroll, 1, 0);

            contentFlow = new FlowLayoutPanel();
            contentFlow.Name = "flowMainContent";
            contentFlow.FlowDirection = FlowDirection.TopDown;
            contentFlow.WrapContents = false;
            contentFlow.AutoSize = true;
            contentFlow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            contentFlow.Location = new Point(0, 0);
            contentFlow.Padding = new Padding(28, 22, 28, 28);
            contentFlow.Margin = new Padding(0);
            contentFlow.BackColor = Canvas;
            mainScroll.Controls.Add(contentFlow);

            BuildHeader();
            BuildWorkflowCard();
            BuildWorkspace();
            BuildTraceCard();

            mainScroll.Resize += delegate { SyncLayoutSizes(); };
            contentFlow.Layout += delegate { SyncLayoutSizes(); };
            Shown += delegate { SyncLayoutSizes(); };
            SyncLayoutSizes();
        }

        private Control BuildSidebar()
        {
            Panel sidebar = new Panel();
            sidebar.Name = "pnlSidebar";
            sidebar.Dock = DockStyle.Fill;
            sidebar.BackColor = ForestDark;
            sidebar.Padding = new Padding(20, 24, 20, 20);

            TableLayoutPanel brandRow = new TableLayoutPanel();
            brandRow.Name = "pnlBrandRow";
            brandRow.Dock = DockStyle.Top;
            brandRow.AutoSize = true;
            brandRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            brandRow.ColumnCount = 2;
            brandRow.RowCount = 1;
            brandRow.Margin = new Padding(0, 0, 0, 26);
            brandRow.Padding = new Padding(0);
            brandRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            brandRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            brandRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Panel brandMark = new Panel();
            brandMark.Name = "pnlBrandMark";
            brandMark.Size = new Size(44, 44);
            brandMark.Margin = new Padding(0, 1, 12, 0);
            brandMark.BackColor = Color.FromArgb(69, 100, 83);

            Label mark = new Label();
            mark.Name = "lblBrandMark";
            mark.Text = "R";
            mark.AutoSize = false;
            mark.Dock = DockStyle.Fill;
            mark.TextAlign = ContentAlignment.MiddleCenter;
            mark.ForeColor = Color.FromArgb(245, 244, 235);
            mark.Font = new Font("Georgia", 18F, FontStyle.Regular);
            mark.Margin = new Padding(0);
            mark.Padding = new Padding(0);
            brandMark.Controls.Add(mark);
            brandRow.Controls.Add(brandMark, 0, 0);

            FlowLayoutPanel brandTextStack = new FlowLayoutPanel();
            brandTextStack.FlowDirection = FlowDirection.TopDown;
            brandTextStack.WrapContents = false;
            brandTextStack.AutoSize = true;
            brandTextStack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            brandTextStack.Margin = new Padding(0, 2, 0, 0);
            brandTextStack.Padding = new Padding(0);

            Label brandTitle = CreateAutoLabel("RSA STUDIO", 11.5F, FontStyle.Bold, Color.White);
            brandTitle.Name = "lblBrandTitle";
            brandTitle.Margin = new Padding(0, 0, 0, 2);
            brandTextStack.Controls.Add(brandTitle);
            brandTextStack.Controls.Add(brandTitle);

            brandRow.Controls.Add(brandTextStack, 1, 0);

            FlowLayoutPanel navStack = new FlowLayoutPanel();
            navStack.Name = "pnlNavStack";
            navStack.Dock = DockStyle.Top;
            navStack.FlowDirection = FlowDirection.TopDown;
            navStack.WrapContents = false;
            navStack.AutoSize = true;
            navStack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            navStack.Padding = new Padding(0);
            navStack.Margin = new Padding(0);

            Label section = CreateAutoLabel("WORKSPACE", 7.8F, FontStyle.Bold, Color.FromArgb(145, 164, 151));
            section.Margin = new Padding(4, 0, 0, 10);
            navStack.Controls.Add(section);

            navStack.Controls.Add(CreateSidebarItem("1", "Key parameters", true, 232));
            navStack.Controls.Add(CreateSidebarItem("2", "Encryption", false, 232));
            navStack.Controls.Add(CreateSidebarItem("3", "Decryption", false, 232));
            navStack.Controls.Add(CreateSidebarItem("4", "Calculation trace", false, 232));

            Panel divider = new Panel();
            divider.Name = "pnlSidebarDivider";
            divider.BackColor = Color.FromArgb(67, 87, 75);
            divider.Size = new Size(228, 1);
            divider.Margin = new Padding(4, 20, 0, 20);
            navStack.Controls.Add(divider);

            Label algorithmTitle = CreateAutoLabel("ALGORITHM", 7.8F, FontStyle.Bold, Color.FromArgb(145, 164, 151));
            algorithmTitle.Margin = new Padding(4, 0, 0, 6);
            navStack.Controls.Add(algorithmTitle);

            Label algorithmName = CreateAutoLabel("Rivest–Shamir–Adleman", 9.8F, FontStyle.Regular, Color.FromArgb(238, 240, 232));
            algorithmName.Margin = new Padding(4, 0, 0, 4);
            navStack.Controls.Add(algorithmName);

            Label algorithmType = CreateAutoLabel("PUBLIC-KEY CRYPTOGRAPHY", 7.5F, FontStyle.Regular, Color.FromArgb(169, 185, 174));
            algorithmType.Margin = new Padding(4, 0, 0, 0);
            navStack.Controls.Add(algorithmType);

            FlowLayoutPanel bottom = new FlowLayoutPanel();
            bottom.Name = "pnlSidebarFooter";
            bottom.Dock = DockStyle.Bottom;
            bottom.FlowDirection = FlowDirection.TopDown;
            bottom.WrapContents = false;
            bottom.AutoSize = true;
            bottom.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            bottom.BackColor = Color.Transparent;
            bottom.Margin = new Padding(0);
            bottom.Padding = new Padding(0);

            FlowLayoutPanel statusHeader = new FlowLayoutPanel();
            statusHeader.FlowDirection = FlowDirection.LeftToRight;
            statusHeader.WrapContents = false;
            statusHeader.AutoSize = true;
            statusHeader.Margin = new Padding(0, 0, 0, 4);

            Panel statusDot = new Panel();
            statusDot.Name = "pnlStatusDot";
            statusDot.BackColor = Color.FromArgb(191, 164, 112);
            statusDot.Size = new Size(8, 8);
            statusDot.Margin = new Padding(0, 3, 8, 0);
            statusHeader.Controls.Add(statusDot);

            Label statusTitle = CreateAutoLabel("ENGINE CONNECTION", 7.5F, FontStyle.Bold, Color.FromArgb(155, 174, 161));
            statusHeader.Controls.Add(statusTitle);
            bottom.Controls.Add(statusHeader);

            Label statusText = CreateAutoLabel("Interface ready to connect", 8.5F, FontStyle.Regular, Color.FromArgb(218, 225, 216));
            statusText.Margin = new Padding(16, 0, 0, 22);
            bottom.Controls.Add(statusText);

            Label footer = CreateAutoLabel("PRAKTIKUM KRIPTOGRAFI · 2026", 7.2F, FontStyle.Regular, Color.FromArgb(123, 145, 130));
            bottom.Controls.Add(footer);

            sidebar.Controls.Add(bottom);
            sidebar.Controls.Add(navStack);
            sidebar.Controls.Add(brandRow);

            return sidebar;
        }

        private Control CreateSidebarItem(string number, string title, bool selected, int width)
        {
            TableLayoutPanel item = new TableLayoutPanel();
            item.Name = "pnlNav" + number;
            item.Size = new Size(width, 36);
            item.ColumnCount = 2;
            item.RowCount = 1;
            item.Padding = new Padding(10, 0, 8, 0);
            item.Margin = new Padding(0, 0, 0, 4);
            item.BackColor = selected ? Color.FromArgb(49, 76, 63) : Color.Transparent;
            item.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 32F));
            item.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            item.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Label numberLabel = CreateAutoLabel(number, 8F, FontStyle.Bold,
                selected ? Color.FromArgb(210, 222, 205) : Color.FromArgb(129, 151, 136));
            numberLabel.Anchor = AnchorStyles.Left;
            numberLabel.Margin = new Padding(0);
            item.Controls.Add(numberLabel, 0, 0);

            Label titleLabel = CreateAutoLabel(title, 9F, selected ? FontStyle.Bold : FontStyle.Regular,
                selected ? Color.White : Color.FromArgb(190, 202, 191));
            titleLabel.Anchor = AnchorStyles.Left;
            titleLabel.Margin = new Padding(0);
            item.Controls.Add(titleLabel, 1, 0);

            return item;
        }

        private void BuildHeader()
        {
            headerPanel = new TableLayoutPanel();
            headerPanel.Name = "pnlPageHeader";
            headerPanel.AutoSize = true;
            headerPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            headerPanel.ColumnCount = 2;
            headerPanel.RowCount = 1;
            headerPanel.Margin = new Padding(0, 0, 0, 16);
            headerPanel.Padding = new Padding(0);
            headerPanel.BackColor = Canvas;
            headerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            headerPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            FlowLayoutPanel leftStack = new FlowLayoutPanel();
            leftStack.FlowDirection = FlowDirection.TopDown;
            leftStack.WrapContents = false;
            leftStack.AutoSize = true;
            leftStack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            leftStack.Margin = new Padding(0);
            leftStack.Padding = new Padding(0);

            Label eyebrow = CreateAutoLabel("PRAKTIKUM KRIPTOGRAFI", 8F, FontStyle.Bold, Muted);
            eyebrow.Name = "lblPageEyebrow";
            eyebrow.Margin = new Padding(0, 0, 0, 3);
            leftStack.Controls.Add(eyebrow);

            Label title = CreateAutoLabel("RSA Encryption", 22F, FontStyle.Regular, Ink);
            title.Name = "lblPageTitle";
            title.Font = new Font("Georgia", 22F, FontStyle.Regular);
            title.Margin = new Padding(-2, 0, 0, 4);
            leftStack.Controls.Add(title);

            Label subtitle = CreateAutoLabel("Generate a key pair, transform a message, and inspect each calculation.", 9.2F, FontStyle.Regular, Muted);
            subtitle.Name = "lblPageSubtitle";
            leftStack.Controls.Add(subtitle);

            headerPanel.Controls.Add(leftStack, 0, 0);

            FlowLayoutPanel rightStack = new FlowLayoutPanel();
            rightStack.FlowDirection = FlowDirection.TopDown;
            rightStack.WrapContents = false;
            rightStack.AutoSize = true;
            rightStack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            rightStack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rightStack.Margin = new Padding(16, 4, 0, 0);
            rightStack.Padding = new Padding(0);

            Label badge = new Label();
            badge.Name = "lblHeaderBadge";
            badge.Text = "RSA  ·  01";
            badge.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
            badge.ForeColor = Forest;
            badge.BackColor = Sage;
            badge.AutoSize = true;
            badge.Padding = new Padding(14, 6, 14, 6);
            badge.Margin = new Padding(0, 0, 0, 8);
            badge.Anchor = AnchorStyles.Right;
            rightStack.Controls.Add(badge);

            btnClear = CreateButton("Clear workspace", "btnClear", false);
            btnClear.AutoSize = true;
            btnClear.Padding = new Padding(14, 6, 14, 6);
            btnClear.Anchor = AnchorStyles.Right;
            btnClear.Click += btnClear_Click;
            rightStack.Controls.Add(btnClear);

            headerPanel.Controls.Add(rightStack, 1, 0);
            contentFlow.Controls.Add(headerPanel);
        }

        private void BuildWorkflowCard()
        {
            workflowCard = new CardPanel();
            workflowCard.Name = "pnlRsaWorkflow";
            workflowCard.AutoSize = true;
            workflowCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            workflowCard.Margin = new Padding(0, 0, 0, 16);
            workflowCard.BackColor = Paper;
            workflowCard.Padding = new Padding(16, 14, 16, 16);

            TableLayoutPanel wrapper = new TableLayoutPanel();
            wrapper.Name = "layoutWorkflowWrapper";
            wrapper.AutoSize = true;
            wrapper.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            wrapper.ColumnCount = 1;
            wrapper.RowCount = 2;
            wrapper.Margin = new Padding(0);
            wrapper.Padding = new Padding(0);
            wrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            wrapper.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            wrapper.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label heading = CreateAutoLabel("FEATURES", 8F, FontStyle.Bold, Muted);
            heading.Margin = new Padding(2, 0, 0, 10);
            wrapper.Controls.Add(heading, 0, 0);

            TableLayoutPanel steps = new TableLayoutPanel();
            steps.Name = "layoutRsaFlowSteps";
            steps.AutoSize = true;
            steps.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            steps.ColumnCount = 4;
            steps.RowCount = 1;
            steps.Margin = new Padding(0);
            steps.Padding = new Padding(0);
            for (int i = 0; i < 4; i++) steps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            steps.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            steps.Controls.Add(CreateFlowStep("01", "KEY PAIR", "(e, n)  /  (d, n)", i: 0), 0, 0);
            steps.Controls.Add(CreateFlowStep("02", "ENCRYPT", "C = Mᵉ mod n", i: 1), 1, 0);
            steps.Controls.Add(CreateFlowStep("03", "CIPHERTEXT", "Encoded output", i: 2), 2, 0);
            steps.Controls.Add(CreateFlowStep("04", "DECRYPT", "M = Cᵈ mod n", i: 3), 3, 0);

            wrapper.Controls.Add(steps, 0, 1);
            workflowCard.Controls.Add(wrapper);
            contentFlow.Controls.Add(workflowCard);
        }

        private Control CreateFlowStep(string number, string title, string detail, int i)
        {
            TableLayoutPanel step = new TableLayoutPanel();
            step.Dock = DockStyle.Fill;
            step.AutoSize = true;
            step.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            step.ColumnCount = 2;
            step.RowCount = 2;
            step.Padding = new Padding(12, 10, 12, 10);
            step.Margin = new Padding(i == 0 ? 0 : 5, 0, i == 3 ? 0 : 5, 0);
            step.BackColor = Soft;
            step.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            step.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            step.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            step.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label numberLabel = CreateAutoLabel(number, 8F, FontStyle.Bold, Brass);
            numberLabel.Margin = new Padding(0, 1, 10, 0);
            step.Controls.Add(numberLabel, 0, 0);

            Label titleLabel = CreateAutoLabel(title, 8.2F, FontStyle.Bold, Ink);
            titleLabel.Margin = new Padding(0, 0, 0, 4);
            step.Controls.Add(titleLabel, 1, 0);

            Label detailLabel = CreateAutoLabel(detail, 8.2F, FontStyle.Regular, Muted);
            step.Controls.Add(detailLabel, 1, 1);

            return step;
        }

        private void BuildWorkspace()
        {
            workspaceRow = new TableLayoutPanel();
            workspaceRow.Name = "layoutWorkspaceRow";
            workspaceRow.AutoSize = true;
            workspaceRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            workspaceRow.Margin = new Padding(0, 0, 0, 16);
            workspaceRow.Padding = new Padding(0);
            workspaceRow.ColumnCount = 2;
            workspaceRow.RowCount = 1;
            workspaceRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41F));
            workspaceRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 59F));
            workspaceRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            BuildKeyCard();
            BuildOperationCards();

            keyCard.Dock = DockStyle.Fill;
            keyCard.Margin = new Padding(0, 0, 9, 0);
            operationsColumn.Dock = DockStyle.Fill;
            operationsColumn.Margin = new Padding(9, 0, 0, 0);

            workspaceRow.Controls.Add(keyCard, 0, 0);
            workspaceRow.Controls.Add(operationsColumn, 1, 0);
            contentFlow.Controls.Add(workspaceRow);
        }

        private void BuildKeyCard()
        {
            keyCard = new CardPanel();
            keyCard.Name = "cardKeyParameters";
            keyCard.BackColor = Paper;
            keyCard.Padding = new Padding(20);
            keyCard.AutoSize = true;
            keyCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            FlowLayoutPanel stack = new FlowLayoutPanel();
            stack.Name = "flowKeyCardStack";
            stack.FlowDirection = FlowDirection.TopDown;
            stack.WrapContents = false;
            stack.AutoSize = true;
            stack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            stack.Padding = new Padding(0);
            stack.Margin = new Padding(0);

            Label title = CreateAutoLabel("Key parameters", 13.5F, FontStyle.Bold, Ink);
            title.Name = "lblKeyParametersTitle";
            title.Margin = new Padding(0, 0, 0, 4);
            stack.Controls.Add(title);

            Label description = CreateAutoLabel("Choose the prime values and public exponent.", 8.8F, FontStyle.Regular, Muted);
            description.Margin = new Padding(0, 0, 0, 18);
            stack.Controls.Add(description);

            Label inputCaption = CreateAutoLabel("INPUT VALUES", 7.8F, FontStyle.Bold, Brass);
            inputCaption.Margin = new Padding(0, 0, 0, 8);
            stack.Controls.Add(inputCaption);

            txtP = CreateKeyTextBox("txtP");
            txtQ = CreateKeyTextBox("txtQ");
            txtE = CreateKeyTextBox("txtE");
            TableLayoutPanel inputGrid = CreateThreeColumnFieldGrid(
                new[] { "p", "q", "e" },
                new[] { txtP, txtQ, txtE }
            );
            inputGrid.Name = "gridKeyInputs";
            inputGrid.Margin = new Padding(0, 0, 0, 16);
            stack.Controls.Add(inputGrid);

            btnGenerateKeys = CreateButton("Generate key pair", "btnGenerateKeys", true);
            btnGenerateKeys.AutoSize = true;
            btnGenerateKeys.Padding = new Padding(18, 9, 18, 9);
            btnGenerateKeys.Margin = new Padding(0, 0, 0, 8);
            btnGenerateKeys.Click += btnGenerateKeys_Click;
            stack.Controls.Add(btnGenerateKeys);

            lblKeyStatus = CreateAutoLabel("No key pair generated yet.", 8.2F, FontStyle.Regular, Muted);
            lblKeyStatus.Name = "lblKeyStatus";
            lblKeyStatus.Margin = new Padding(0, 0, 0, 18);
            stack.Controls.Add(lblKeyStatus);

            Panel separator = new Panel();
            separator.Name = "pnlKeyDivider";
            separator.BackColor = Line;
            separator.Height = 1;
            separator.Margin = new Padding(0, 0, 0, 18);
            stack.Controls.Add(separator);

            Label derivedCaption = CreateAutoLabel("GENERATED VALUES", 7.8F, FontStyle.Bold, Brass);
            derivedCaption.Margin = new Padding(0, 0, 0, 8);
            stack.Controls.Add(derivedCaption);

            txtN = CreateReadOnlyKeyBox("txtN");
            txtPhi = CreateReadOnlyKeyBox("txtPhi");
            txtD = CreateReadOnlyKeyBox("txtD");
            TableLayoutPanel outputGrid = CreateThreeColumnFieldGrid(
                new[] { "n / modulus", "φ(n) / totient", "d / private exp." },
                new[] { txtN, txtPhi, txtD }
            );
            outputGrid.Name = "gridKeyOutputs";
            outputGrid.Margin = new Padding(0, 0, 0, 16);
            stack.Controls.Add(outputGrid);

            Label keyNote = CreateAutoLabel("Public key: (e, n)     Private key: (d, n)", 8.2F, FontStyle.Regular, Muted);
            keyNote.Name = "lblKeyNote";
            keyNote.Margin = new Padding(0, 0, 0, 6);
            stack.Controls.Add(keyNote);

            Label reminder = CreateAutoLabel("Keep the private exponent confidential.", 8.2F, FontStyle.Italic, Muted);
            stack.Controls.Add(reminder);

            keyCard.Controls.Add(stack);
        }

        private TableLayoutPanel CreateThreeColumnFieldGrid(string[] captions, TextBox[] boxes)
        {
            TableLayoutPanel grid = new TableLayoutPanel();
            grid.AutoSize = true;
            grid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grid.ColumnCount = 3;
            grid.RowCount = 2;
            grid.Padding = new Padding(0);
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            for (int i = 0; i < 3; i++)
            {
                int rightPad = (i < 2) ? 10 : 0;
                Label lbl = CreateAutoLabel(captions[i], 7.8F, FontStyle.Bold, Muted);
                lbl.Name = "lbl_" + boxes[i].Name;
                lbl.Margin = new Padding(0, 0, rightPad, 5);
                grid.Controls.Add(lbl, i, 0);

                boxes[i].Dock = DockStyle.Fill;
                boxes[i].Margin = new Padding(0, 0, rightPad, 0);
                grid.Controls.Add(boxes[i], i, 1);
            }
            return grid;
        }

        private void BuildOperationCards()
        {
            operationsColumn = new TableLayoutPanel();
            operationsColumn.Name = "flowOperations";
            operationsColumn.AutoSize = true;
            operationsColumn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            operationsColumn.ColumnCount = 1;
            operationsColumn.RowCount = 2;
            operationsColumn.Padding = new Padding(0);
            operationsColumn.Margin = new Padding(0);
            operationsColumn.BackColor = Canvas;
            operationsColumn.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            operationsColumn.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            operationsColumn.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            encryptCard = BuildEncryptionCard();
            decryptCard = BuildDecryptionCard();

            encryptCard.Dock = DockStyle.Fill;
            encryptCard.Margin = new Padding(0, 0, 0, 8);
            decryptCard.Dock = DockStyle.Fill;
            decryptCard.Margin = new Padding(0, 8, 0, 0);

            operationsColumn.Controls.Add(encryptCard, 0, 0);
            operationsColumn.Controls.Add(decryptCard, 0, 1);
        }

        private CardPanel BuildEncryptionCard()
        {
            txtPlaintext = CreateMessageBox("txtPlaintext", false);
            txtCiphertextOutput = CreateMessageBox("txtCiphertextOutput", true);

            btnEncrypt = CreateButton("Encrypt message", "btnEncrypt", true);
            btnEncrypt.AutoSize = true;
            btnEncrypt.Padding = new Padding(16, 8, 16, 8);
            btnEncrypt.Margin = new Padding(0, 0, 10, 0);
            btnEncrypt.Click += btnEncrypt_Click;

            btnCopyCiphertext = CreateButton("Copy output", "btnCopyCiphertext", false);
            btnCopyCiphertext.AutoSize = true;
            btnCopyCiphertext.Padding = new Padding(14, 8, 14, 8);
            btnCopyCiphertext.Click += btnCopyCiphertext_Click;

            return BuildOperationCardLayout(
                "cardEncryption",
                "01  /  Encryption",
                "Transform a plaintext message with the public key.",
                "PLAINTEXT",
                txtPlaintext,
                "CIPHERTEXT OUTPUT",
                txtCiphertextOutput,
                btnEncrypt,
                btnCopyCiphertext
            );
        }

        private CardPanel BuildDecryptionCard()
        {
            txtCiphertextInput = CreateMessageBox("txtCiphertextInput", false);
            txtDecryptedOutput = CreateMessageBox("txtDecryptedOutput", true);

            btnDecrypt = CreateButton("Decrypt message", "btnDecrypt", true);
            btnDecrypt.AutoSize = true;
            btnDecrypt.Padding = new Padding(16, 8, 16, 8);
            btnDecrypt.Margin = new Padding(0, 0, 10, 0);
            btnDecrypt.Click += btnDecrypt_Click;

            btnUseCiphertext = CreateButton("Use latest output", "btnUseCiphertext", false);
            btnUseCiphertext.AutoSize = true;
            btnUseCiphertext.Padding = new Padding(14, 8, 14, 8);
            btnUseCiphertext.Click += btnUseCiphertext_Click;

            return BuildOperationCardLayout(
                "cardDecryption",
                "02  /  Decryption",
                "Recover the original message with the private key.",
                "CIPHERTEXT INPUT",
                txtCiphertextInput,
                "RECOVERED PLAINTEXT",
                txtDecryptedOutput,
                btnDecrypt,
                btnUseCiphertext
            );
        }

        private CardPanel BuildOperationCardLayout(
            string cardName,
            string titleText,
            string subtitleText,
            string firstLabel,
            TextBox firstBox,
            string secondLabel,
            TextBox secondBox,
            Button primaryBtn,
            Button secondaryBtn)
        {
            CardPanel card = new CardPanel();
            card.Name = cardName;
            card.AutoSize = true;
            card.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            card.Padding = new Padding(20, 16, 20, 18);
            card.BackColor = Paper;

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Name = cardName + "_layout";
            layout.AutoSize = true;
            layout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            layout.ColumnCount = 1;
            layout.RowCount = 7;
            layout.Margin = new Padding(0);
            layout.Padding = new Padding(0);
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int r = 0; r < 7; r++) layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label title = CreateAutoLabel(titleText, 12.5F, FontStyle.Bold, Ink);
            title.Margin = new Padding(0, 0, 0, 3);
            layout.Controls.Add(title, 0, 0);

            Label note = CreateAutoLabel(subtitleText, 8.6F, FontStyle.Regular, Muted);
            note.Margin = new Padding(0, 0, 0, 12);
            layout.Controls.Add(note, 0, 1);

            Label lbl1 = CreateAutoLabel(firstLabel, 7.5F, FontStyle.Bold, Muted);
            lbl1.Margin = new Padding(0, 0, 0, 4);
            layout.Controls.Add(lbl1, 0, 2);

            firstBox.Height = 44;
            firstBox.Margin = new Padding(0, 0, 0, 10);
            layout.Controls.Add(firstBox, 0, 3);

            Label lbl2 = CreateAutoLabel(secondLabel, 7.5F, FontStyle.Bold, Muted);
            lbl2.Margin = new Padding(0, 0, 0, 4);
            layout.Controls.Add(lbl2, 0, 4);

            secondBox.Height = 44;
            secondBox.Margin = new Padding(0, 0, 0, 14);
            layout.Controls.Add(secondBox, 0, 5);

            FlowLayoutPanel btnRow = new FlowLayoutPanel();
            btnRow.FlowDirection = FlowDirection.LeftToRight;
            btnRow.WrapContents = false;
            btnRow.AutoSize = true;
            btnRow.Margin = new Padding(0);
            btnRow.Padding = new Padding(0);
            btnRow.Controls.Add(primaryBtn);
            btnRow.Controls.Add(secondaryBtn);
            layout.Controls.Add(btnRow, 0, 6);

            card.Controls.Add(layout);
            return card;
        }

        private void BuildTraceCard()
        {
            traceCard = new CardPanel();
            traceCard.Name = "cardStepByStepTrace";
            traceCard.AutoSize = true;
            traceCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            traceCard.Margin = new Padding(0);
            traceCard.Padding = new Padding(20, 16, 20, 20);
            traceCard.BackColor = Paper;

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Name = "layoutTraceCard";
            layout.AutoSize = true;
            layout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            layout.ColumnCount = 1;
            layout.RowCount = 3;
            layout.Margin = new Padding(0);
            layout.Padding = new Padding(0);
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label title = CreateAutoLabel("Calculation trace", 13.5F, FontStyle.Bold, Ink);
            title.Name = "lblTraceTitle";
            title.Margin = new Padding(0, 0, 0, 4);
            layout.Controls.Add(title, 0, 0);

            Label description = CreateAutoLabel("The engine should return the detailed calculation for the first sample block.", 8.6F, FontStyle.Regular, Muted);
            description.Margin = new Padding(0, 0, 0, 14);
            layout.Controls.Add(description, 0, 1);

            rtbTrace = new RichTextBox();
            rtbTrace.Name = "rtbTrace";
            rtbTrace.Height = 220;
            rtbTrace.Margin = new Padding(0);
            rtbTrace.BorderStyle = BorderStyle.None;
            rtbTrace.BackColor = Soft;
            rtbTrace.ForeColor = Ink;
            rtbTrace.Font = new Font("Consolas", 9.5F, FontStyle.Regular);
            rtbTrace.ReadOnly = true;
            rtbTrace.DetectUrls = false;
            rtbTrace.WordWrap = true;
            rtbTrace.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbTrace.Text = "Your calculation trace will appear here.\n\nGenerate a key pair, encrypt a message, or decrypt a ciphertext to inspect the returned steps.";
            layout.Controls.Add(rtbTrace, 0, 2);

            traceCard.Controls.Add(layout);
            contentFlow.Controls.Add(traceCard);

            lblStatus = CreateAutoLabel("READY  ·  Waiting for key parameters", 8.2F, FontStyle.Regular, Muted);
            lblStatus.Name = "lblStatus";
            lblStatus.Margin = new Padding(2, 10, 0, 0);
            contentFlow.Controls.Add(lblStatus);
        }

        private void SyncLayoutSizes()
        {
            if (mainScroll == null || contentFlow == null) return;

            int scrollW = mainScroll.ClientSize.Width;
            if (scrollW <= 0) return;

            int targetTotalWidth = Math.Max(680, scrollW - 4);
            int innerWidth = Math.Max(620, targetTotalWidth - contentFlow.Padding.Horizontal);

            headerPanel.Width = innerWidth;
            workflowCard.Width = innerWidth;
            workspaceRow.Width = innerWidth;
            traceCard.Width = innerWidth;

            Control wfWrapper = workflowCard.Controls["layoutWorkflowWrapper"];
            if (wfWrapper != null)
            {
                int wfInner = Math.Max(560, innerWidth - workflowCard.Padding.Horizontal);
                wfWrapper.Width = wfInner;
                Control steps = wfWrapper.Controls["layoutRsaFlowSteps"];
                if (steps != null) steps.Width = wfInner;
            }

            int leftColWidth = Math.Max(280, (int)(innerWidth * 0.41F) - 9);
            int rightColWidth = Math.Max(320, innerWidth - leftColWidth - 18);

            keyCard.Width = leftColWidth;
            operationsColumn.Width = rightColWidth;

            int keyInner = Math.Max(220, leftColWidth - keyCard.Padding.Horizontal);
            Control keyStack = keyCard.Controls["flowKeyCardStack"];
            if (keyStack != null) keyStack.Width = keyInner;

            Control inputGrid = keyCard.Controls.Find("gridKeyInputs", true).Length > 0 ? keyCard.Controls.Find("gridKeyInputs", true)[0] : null;
            Control outputGrid = keyCard.Controls.Find("gridKeyOutputs", true).Length > 0 ? keyCard.Controls.Find("gridKeyOutputs", true)[0] : null;
            Control divider = keyCard.Controls.Find("pnlKeyDivider", true).Length > 0 ? keyCard.Controls.Find("pnlKeyDivider", true)[0] : null;

            if (inputGrid != null) inputGrid.Width = keyInner;
            if (outputGrid != null) outputGrid.Width = keyInner;
            if (divider != null) divider.Width = keyInner;

            int opInner = Math.Max(260, rightColWidth - 20);
            StretchOperationCard(encryptCard, opInner, txtPlaintext, txtCiphertextOutput);
            StretchOperationCard(decryptCard, opInner, txtCiphertextInput, txtDecryptedOutput);

            int traceInner = Math.Max(560, innerWidth - traceCard.Padding.Horizontal);
            Control traceLayout = traceCard.Controls["layoutTraceCard"];
            if (traceLayout != null) traceLayout.Width = traceInner;
            if (rtbTrace != null) rtbTrace.Width = traceInner;
        }

        private static void StretchOperationCard(CardPanel card, int cardInnerWidth, TextBox box1, TextBox box2)
        {
            if (card == null) return;
            card.Width = cardInnerWidth;
            Control innerLayout = card.Controls[card.Name + "_layout"];
            int contentW = Math.Max(200, cardInnerWidth - card.Padding.Horizontal);
            if (innerLayout != null) innerLayout.Width = contentW;
            if (box1 != null) box1.Width = contentW;
            if (box2 != null) box2.Width = contentW;
        }

        private void btnGenerateKeys_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtP.Text) || String.IsNullOrWhiteSpace(txtQ.Text) || String.IsNullOrWhiteSpace(txtE.Text))
            {
                ShowValidation("Enter values for p, q, and e before generating the key pair.");
                return;
            }

            try
            {
                _currentKeys = _rsaEngine.GenerateKeys(txtP.Text.Trim(), txtQ.Text.Trim(), txtE.Text.Trim());
                if (_currentKeys == null) throw new InvalidOperationException("The RSA engine returned no key material.");

                txtN.Text = Safe(_currentKeys.N);
                txtPhi.Text = Safe(_currentKeys.Phi);
                txtD.Text = Safe(_currentKeys.D);
                lblKeyStatus.Text = "Key pair generated successfully.";
                lblKeyStatus.ForeColor = Forest;
                SetStatus("KEY PAIR READY  ·  Public and private values are available", Forest);
                AppendTraceSection("KEY GENERATION", _currentKeys.GenerationTrace);
            }
            catch (NotImplementedException ex)
            {
                ShowEngineNotConnected(ex);
            }
            catch (Exception ex)
            {
                ShowOperationError("Key generation", ex);
            }
        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            if (!EnsureKeys()) return;
            if (String.IsNullOrWhiteSpace(txtPlaintext.Text))
            {
                ShowValidation("Enter a plaintext message to encrypt.");
                return;
            }

            try
            {
                RsaOperationResult result = _rsaEngine.Encrypt(txtPlaintext.Text, _currentKeys);
                if (result == null) throw new InvalidOperationException("The RSA engine returned no encryption result.");
                txtCiphertextOutput.Text = Safe(result.Output);
                txtCiphertextInput.Text = Safe(result.Output);
                SetStatus("ENCRYPTION COMPLETE  ·  Ciphertext is ready", Forest);
                AppendTraceSection("ENCRYPTION", result.Trace);
            }
            catch (NotImplementedException ex)
            {
                ShowEngineNotConnected(ex);
            }
            catch (Exception ex)
            {
                ShowOperationError("Encryption", ex);
            }
        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            if (!EnsureKeys()) return;
            if (String.IsNullOrWhiteSpace(txtCiphertextInput.Text))
            {
                ShowValidation("Enter or transfer a ciphertext before decrypting.");
                return;
            }

            try
            {
                RsaOperationResult result = _rsaEngine.Decrypt(txtCiphertextInput.Text.Trim(), _currentKeys);
                if (result == null) throw new InvalidOperationException("The RSA engine returned no decryption result.");
                txtDecryptedOutput.Text = Safe(result.Output);
                SetStatus("DECRYPTION COMPLETE  ·  Recovered plaintext is ready", Forest);
                AppendTraceSection("DECRYPTION", result.Trace);
            }
            catch (NotImplementedException ex)
            {
                ShowEngineNotConnected(ex);
            }
            catch (Exception ex)
            {
                ShowOperationError("Decryption", ex);
            }
        }

        private void btnCopyCiphertext_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txtCiphertextOutput.Text))
            {
                ShowValidation("There is no ciphertext output to copy yet.");
                return;
            }
            Clipboard.SetText(txtCiphertextOutput.Text);
            SetStatus("CIPHERTEXT COPIED TO CLIPBOARD", Forest);
        }

        private void btnUseCiphertext_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txtCiphertextOutput.Text))
            {
                ShowValidation("Encrypt a message first, or paste a ciphertext into the input field.");
                return;
            }
            txtCiphertextInput.Text = txtCiphertextOutput.Text;
            SetStatus("LATEST CIPHERTEXT TRANSFERRED TO DECRYPTION INPUT", Forest);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtP.Clear();
            txtQ.Clear();
            txtE.Clear();
            txtN.Clear();
            txtPhi.Clear();
            txtD.Clear();
            txtPlaintext.Clear();
            txtCiphertextOutput.Clear();
            txtCiphertextInput.Clear();
            txtDecryptedOutput.Clear();
            _currentKeys = null;
            lblKeyStatus.Text = "No key pair generated yet.";
            lblKeyStatus.ForeColor = Muted;
            rtbTrace.Clear();
            rtbTrace.Text = "Your calculation trace will appear here.\n\nGenerate a key pair, encrypt a message, or decrypt a ciphertext to inspect the returned steps.";
            SetStatus("WORKSPACE CLEARED  ·  Ready for a new session", Muted);
        }

        private bool EnsureKeys()
        {
            if (_currentKeys == null)
            {
                ShowValidation("Generate a key pair before encrypting or decrypting.");
                return false;
            }
            if (txtP.Text.Trim() != Safe(_currentKeys.P) || txtQ.Text.Trim() != Safe(_currentKeys.Q) || txtE.Text.Trim() != Safe(_currentKeys.E))
            {
                ShowValidation("The key inputs have changed. Generate the key pair again before continuing.");
                return false;
            }
            return true;
        }

        private void AppendTraceSection(string heading, IList<RsaTraceStep> steps)
        {
            if (rtbTrace.Text.StartsWith("Your calculation trace will appear here.", StringComparison.Ordinal))
                rtbTrace.Clear();

            rtbTrace.SelectionStart = rtbTrace.TextLength;
            rtbTrace.SelectionLength = 0;
            rtbTrace.SelectionColor = Brass;
            rtbTrace.SelectionFont = new Font("Consolas", 9.5F, FontStyle.Bold);
            rtbTrace.AppendText("\r\n" + heading.ToUpperInvariant() + "\r\n");

            rtbTrace.SelectionColor = Muted;
            rtbTrace.SelectionFont = new Font("Consolas", 8.5F, FontStyle.Regular);
            rtbTrace.AppendText(new string('─', Math.Max(18, Math.Min(52, heading.Length + 18))) + "\r\n");

            if (steps == null || steps.Count == 0)
            {
                rtbTrace.SelectionColor = Muted;
                rtbTrace.SelectionFont = new Font("Consolas", 9F, FontStyle.Italic);
                rtbTrace.AppendText("No trace steps were returned by the RSA engine.\r\n");
            }
            else
            {
                foreach (RsaTraceStep step in steps)
                {
                    if (step == null) continue;
                    if (!String.IsNullOrWhiteSpace(step.Title))
                    {
                        rtbTrace.SelectionColor = Ink;
                        rtbTrace.SelectionFont = new Font("Consolas", 9.5F, FontStyle.Bold);
                        rtbTrace.AppendText("\r\n" + step.Title + "\r\n");
                    }
                    if (!String.IsNullOrWhiteSpace(step.Formula))
                    {
                        rtbTrace.SelectionColor = Forest;
                        rtbTrace.SelectionFont = new Font("Consolas", 9.5F, FontStyle.Bold);
                        rtbTrace.AppendText("  " + step.Formula + "\r\n");
                    }
                    if (!String.IsNullOrWhiteSpace(step.Explanation))
                    {
                        rtbTrace.SelectionColor = Muted;
                        rtbTrace.SelectionFont = new Font("Consolas", 9F, FontStyle.Regular);
                        rtbTrace.AppendText("  " + step.Explanation + "\r\n");
                    }
                }
            }

            rtbTrace.SelectionStart = rtbTrace.TextLength;
            rtbTrace.ScrollToCaret();
        }

        private void ShowEngineNotConnected(Exception ex)
        {
            SetStatus("ENGINE NOT CONNECTED  ·  GUI is ready; RSA methods are still pending", Brass);
            MessageBox.Show(
                "The interface is in place, but the RSA implementation has not been connected yet.\n\n" +
                "Ask the technical lead to implement IRsaEngine in RsaEngine.cs, then replace PendingRsaEngine with RsaEngine in the Form1 constructor.\n\n" +
                ex.Message,
                "RSA engine not connected",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ShowValidation(string message)
        {
            SetStatus("CHECK INPUT  ·  " + message, Brass);
            MessageBox.Show(message, "Check input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowOperationError(string operation, Exception ex)
        {
            SetStatus(operation.ToUpperInvariant() + " FAILED  ·  Review the input and engine response", Color.FromArgb(150, 76, 62));
            MessageBox.Show(operation + " could not be completed.\n\n" + ex.Message, operation + " error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void SetStatus(string message, Color color)
        {
            if (lblStatus == null) return;
            lblStatus.Text = message;
            lblStatus.ForeColor = color;
        }

        private static string Safe(string value)
        {
            return value ?? String.Empty;
        }

        private static Label CreateAutoLabel(string text, float size, FontStyle style, Color color)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", size, style);
            label.ForeColor = color;
            label.BackColor = Color.Transparent;
            label.AutoSize = true;
            label.Margin = new Padding(0);
            return label;
        }

        private static Button CreateButton(string text, string name, bool primary)
        {
            Button button = new Button();
            button.Name = name;
            button.Text = text;
            button.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            button.FlatAppearance.BorderColor = Line;
            button.BackColor = primary ? Forest : Color.FromArgb(250, 250, 247);
            button.ForeColor = primary ? Color.White : Ink;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            button.Margin = new Padding(0);
            return button;
        }

        private static TextBox CreateKeyTextBox(string name)
        {
            TextBox box = new TextBox();
            box.Name = name;
            box.Font = new Font("Consolas", 10.5F, FontStyle.Regular);
            box.ForeColor = Ink;
            box.BackColor = Color.FromArgb(250, 251, 248);
            box.BorderStyle = BorderStyle.FixedSingle;
            box.TextAlign = HorizontalAlignment.Center;
            return box;
        }

        private static TextBox CreateReadOnlyKeyBox(string name)
        {
            TextBox box = CreateKeyTextBox(name);
            box.ReadOnly = true;
            box.BackColor = Soft;
            return box;
        }

        private static TextBox CreateMessageBox(string name, bool readOnly)
        {
            TextBox box = new TextBox();
            box.Name = name;
            box.Multiline = true;
            box.AcceptsReturn = true;
            box.ScrollBars = ScrollBars.Vertical;
            box.WordWrap = true;
            box.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            box.ForeColor = Ink;
            box.BackColor = readOnly ? Soft : Color.FromArgb(250, 251, 248);
            box.BorderStyle = BorderStyle.FixedSingle;
            box.ReadOnly = readOnly;
            return box;
        }
    }

    internal class CardPanel : Panel
    {
        public CardPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.None;
            using (Pen pen = new Pen(Color.FromArgb(226, 229, 222), 1F))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, Math.Max(0, Width - 1), Math.Max(0, Height - 1));
            }
        }
    }
}