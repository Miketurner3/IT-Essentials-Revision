using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Windows.Forms;

namespace IT_Essentials_Questions_Form_Form_
{
    public partial class FrmImage : Form
    {
        Thread th;
        private bool _isRevealed = false;

        public ClsStepByStepImage Question { get; set; }
        public List<ClsQuestionProfile> QuestionList { get; set; }

        public FrmImage()
        {
            InitializeComponent();
        }

        public FrmImage(ClsStepByStepImage question, List<ClsQuestionProfile> questionList) : this()
        {
            Question = question;
            QuestionList = questionList;
        }

        private void FrmImage_Load(object sender, EventArgs e)
        {
            if (Question == null) return;

            int margin = 20;
            int columnGap = 20;
            int fullWidth = this.ClientSize.Width - (margin * 2);

            // 1. LblQuestion spans 100% of the screen width at the top
            LblQuestion.Left = margin;
            LblQuestion.Top = margin;
            LblQuestion.AutoSize = true;
            LblQuestion.MinimumSize = new Size(fullWidth, 65);
            LblQuestion.MaximumSize = new Size(fullWidth, 0);
            LblQuestion.Padding = new Padding(15, 12, 15, 12);
            LblQuestion.BackColor = Color.Transparent;
            LblQuestion.Text = Question.Question;

            LblQuestion.Paint += (s, pe) =>
            {
                if (LblQuestion.Width <= 0 || LblQuestion.Height <= 0) return;

                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, LblQuestion.Width - 1, LblQuestion.Height - 1);

                using (GraphicsPath path = GetRoundedRectPath(rect, 15))
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(130, 195, 255),
                    Color.FromArgb(245, 250, 255),
                    LinearGradientMode.Horizontal))
                using (Pen borderPen = new Pen(Color.FromArgb(70, 150, 230), 2f))
                {
                    pe.Graphics.Clear(LblQuestion.Parent.BackColor);
                    pe.Graphics.FillPath(brush, path);
                    pe.Graphics.DrawPath(borderPen, path);
                }

                Rectangle textRect = new Rectangle(
                    LblQuestion.Padding.Left,
                    LblQuestion.Padding.Top,
                    LblQuestion.Width - LblQuestion.Padding.Horizontal,
                    LblQuestion.Height - LblQuestion.Padding.Vertical);

                TextRenderer.DrawText(
                    pe.Graphics,
                    LblQuestion.Text,
                    LblQuestion.Font,
                    textRect,
                    LblQuestion.ForeColor,
                    TextFormatFlags.WordBreak | TextFormatFlags.VerticalCenter);
            };

            // 2. Two-column layout below LblQuestion: Large Image (66% left) | Explanation (34% right)
            int rowTop = LblQuestion.Bottom + 15;
            int maxContentHeight = (BtnFinish.Top - rowTop) - 15;
            if (maxContentHeight < 220) maxContentHeight = this.ClientSize.Height - rowTop - 75;

            int usableBottomWidth = fullWidth - columnGap;
            int pictureColumnWidth = (int)(usableBottomWidth * 0.66);
            int explanationColumnWidth = usableBottomWidth - pictureColumnWidth;
            int explanationLeft = margin + pictureColumnWidth + columnGap;

            // 3. PictureBox on the left (66% width so diagrams are easy to read)
            PictureBox picBox = this.Controls["PicQuestion"] as PictureBox;
            if (picBox == null)
            {
                picBox = new PictureBox { Name = "PicQuestion" };
                this.Controls.Add(picBox);
            }

            picBox.Left = margin;
            picBox.Top = rowTop;
            picBox.Width = pictureColumnWidth;
            picBox.Height = maxContentHeight;
            picBox.SizeMode = PictureBoxSizeMode.Zoom;
            picBox.BackColor = Color.White;
            picBox.BorderStyle = BorderStyle.FixedSingle;

            if (!string.IsNullOrWhiteSpace(Question.Image))
            {
                try
                {
                    picBox.LoadAsync(Question.Image);
                }
                catch
                {
                    picBox.BackColor = Color.LightGray;
                }
            }
            // 4. Scrollable Explanation Card on the right (~34% width)
            string explanationText = string.IsNullOrWhiteSpace(Question.Explanation)
                ? "Review the diagram on the left, then click Next Question."
                : Question.Explanation;

            float expFontSize = 13F;
            int expTextWidth = explanationColumnWidth - 45;
            while (expFontSize > 9.5F)
            {
                using (Font testFont = new Font("Segoe UI", expFontSize))
                {
                    Size measured = TextRenderer.MeasureText(
                        explanationText,
                        testFont,
                        new Size(expTextWidth, 0),
                        TextFormatFlags.WordBreak);

                    if (measured.Height + 28 <= maxContentHeight)
                        break;
                }
                expFontSize -= 0.5F;
            }

            Panel pnlExplanation = new Panel
            {
                Name = "pnlExplanation",
                Visible = false,
                Left = explanationLeft,
                Top = rowTop,
                Width = explanationColumnWidth,
                Height = maxContentHeight,
                AutoScroll = true,
                Padding = new Padding(14, 12, 14, 12),
                BackColor = Color.Transparent
            };

            pnlExplanation.Paint += (s, pe) =>
            {
                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, pnlExplanation.Width - 1, pnlExplanation.Height - 1);

                using (GraphicsPath path = GetRoundedRectPath(rect, 15))
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(145, 225, 175),
                    Color.FromArgb(245, 255, 248),
                    LinearGradientMode.Vertical))
                using (Pen borderPen = new Pen(Color.FromArgb(75, 180, 115), 2f))
                {
                    pe.Graphics.Clear(this.BackColor);
                    pe.Graphics.FillPath(brush, path);
                    pe.Graphics.DrawPath(borderPen, path);
                }
            };

            // Create LblExplanation automatically if it wasn't added in the Designer
            Label lblExp = this.Controls["LblExplanation"] as Label;
            if (lblExp == null)
            {
                lblExp = new Label { Name = "LblExplanation" };
            }

            lblExp.Parent = pnlExplanation;
            lblExp.Visible = true;
            lblExp.Left = 12;
            lblExp.Top = 10;
            lblExp.Font = new Font("Segoe UI", expFontSize);
            lblExp.AutoSize = true;
            lblExp.MinimumSize = new Size(expTextWidth, 0);
            lblExp.MaximumSize = new Size(expTextWidth, 0);
            lblExp.BackColor = Color.Transparent;
            lblExp.Text = explanationText;

            this.Controls.Add(pnlExplanation);

            // 5. Guarantee BtnFinish stays clickable on top and wired up
            BtnFinish.Text = "Show Answer / Explanation";
            BtnFinish.BringToFront();
            BtnFinish.Click -= BtnFinish_Click;
            BtnFinish.Click += BtnFinish_Click;
        }

        private GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            return path;
        }

        public void NewQuestion()
        {
            if (QuestionList == null || QuestionList.Count == 0)
            {
                MessageBox.Show("You have completed all questions!", "Quiz Finished");
                this.Close();
                return;
            }

            Random rand = new Random();
            int randomIndexer = rand.Next(0, QuestionList.Count);
            ClsQuestionProfile questionTemp = QuestionList[randomIndexer];
            QuestionList.RemoveAt(randomIndexer);

            this.Close();

            if (questionTemp is ClsSimple qSimple)
            {
                th = new Thread(() => Application.Run(new FrmSimpleQuestion(qSimple, QuestionList)));
            }
            else if (questionTemp is ClsPicture qPicture)
            {
                th = new Thread(() => Application.Run(new FrmPictureQuestion(qPicture, QuestionList)));
            }
            else if (questionTemp is ClsStepByStepImage qImage)
            {
                th = new Thread(() => Application.Run(new FrmImage(qImage, QuestionList)));
            }

            th.SetApartmentState(ApartmentState.STA);
            th.Start();
        }

        private void BtnFinish_Click(object sender, EventArgs e)
        {
            if (!_isRevealed)
            {
                Control pnlExp = this.Controls["pnlExplanation"];
                if (pnlExp != null)
                {
                    pnlExp.Visible = true;
                }

                BtnFinish.Text = "Next Question";
                _isRevealed = true;
            }
            else
            {
                NewQuestion();
            }
        }
    }
}