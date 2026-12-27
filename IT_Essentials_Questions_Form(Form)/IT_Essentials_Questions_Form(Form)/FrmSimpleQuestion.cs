using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Windows.Forms;

namespace IT_Essentials_Questions_Form_Form_
{
    public partial class FrmSimpleQuestion : Form
    {
        Thread th;
        private bool _isGraded = false;

        public string Question { get; set; }
        public string[,] answersArray { get; set; }
        public string Explanation { get; set; }
        public List<ClsQuestionProfile> QuestionList { get; set; }

        private class AnswerTag
        {
            public bool IsCorrect { get; set; }
            public string VisualState { get; set; } = "Default";
        }

        public FrmSimpleQuestion()
        {
            InitializeComponent();
        }

        public FrmSimpleQuestion(ClsSimple question, List<ClsQuestionProfile> questionList) : this()
        {
            Question = question.Question;
            answersArray = question.Answers_RightAnswers;
            Explanation = question.Explanation;
            QuestionList = questionList;
        }

        private void FrmSimpleQuestion_Load(object sender, EventArgs e)
        {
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
            LblQuestion.Text = Question;

            LblQuestion.Paint += (s, pe) =>
            {
                if (LblQuestion.Width <= 0 || LblQuestion.Height <= 0) return;

                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, LblQuestion.Width - 1, LblQuestion.Height - 1);

                using (GraphicsPath path = GetRoundedRectPath(rect, 15))
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(130, 195, 255), // Richer sky blue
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

            // Split the space BELOW LblQuestion into 66% (Answers) and ~34% (Explanation)
            int rowTop = LblQuestion.Bottom + 15;
            int usableBottomWidth = fullWidth - columnGap;
            int answersColumnWidth = (int)(usableBottomWidth * 0.66);
            int explanationColumnWidth = usableBottomWidth - answersColumnWidth;
            int explanationColumnLeft = margin + answersColumnWidth + columnGap;

            // 2. Explanation Card (right ~34%, auto-shrinks font if long, and scrolls if it reaches BtnFinish)
            int maxExplanationHeight = (BtnFinish.Top - rowTop) - 15;
            if (maxExplanationHeight < 180) maxExplanationHeight = this.ClientSize.Height - rowTop - 75;

            string explanationText = string.IsNullOrWhiteSpace(Explanation)
                ? "No additional explanation provided for this question."
                : Explanation;

            // Dynamically step down font size if the explanation is long
            float expFontSize = 13F;
            int expTextWidth = explanationColumnWidth - 45; // Leaves room for padding + scrollbar
            while (expFontSize > 9.5F)
            {
                using (Font testFont = new Font("Segoe UI", expFontSize))
                {
                    Size measured = TextRenderer.MeasureText(
                        explanationText,
                        testFont,
                        new Size(expTextWidth, 0),
                        TextFormatFlags.WordBreak);

                    if (measured.Height + 28 <= maxExplanationHeight)
                        break; // Fits comfortably without needing tiny text!
                }
                expFontSize -= 0.5F;
            }

            // Create a scrollable rounded container panel so the border stays fixed while text scrolls
            Panel pnlExplanation = new Panel
            {
                Name = "pnlExplanation",
                Visible = false,
                Left = explanationColumnLeft,
                Top = rowTop,
                Width = explanationColumnWidth,
                Height = maxExplanationHeight,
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

            // Move LblExplanation inside the scrollable panel
            LblExplanation.Parent = pnlExplanation;
            LblExplanation.Visible = true;
            LblExplanation.Left = 12;
            LblExplanation.Top = 10;
            LblExplanation.Font = new Font("Segoe UI", expFontSize);
            LblExplanation.AutoSize = true;
            LblExplanation.MinimumSize = new Size(expTextWidth, 0);
            LblExplanation.MaximumSize = new Size(expTextWidth, 0);
            LblExplanation.BackColor = Color.Transparent;
            LblExplanation.Text = explanationText;

            this.Controls.Add(pnlExplanation);

            // 3. flowAnswers takes the left 66% below the question
            flowAnswers.Left = margin;
            flowAnswers.Top = rowTop;
            flowAnswers.Width = answersColumnWidth;
            flowAnswers.Controls.Clear();

            // 4. Count answers & compute available vertical height so everything fits cleanly
            int answerCount = 0;
            for (int i = 0; i < 10; i++)
            {
                if (!string.IsNullOrEmpty(answersArray[0, i])) answerCount++;
                else break;
            }

            int availableHeight = (BtnFinish.Top - rowTop) - 15;
            if (availableHeight < 250) availableHeight = this.ClientSize.Height - rowTop - 70;

            float dynamicFontSize = answerCount <= 4 ? 14F : (answerCount <= 6 ? 12F : 10.5F);
            int dynamicBottomMargin = answerCount <= 4 ? 10 : (answerCount <= 6 ? 6 : 4);
            int dynamicVerticalPad = answerCount <= 4 ? 10 : 6;
            int cardWidth = answersColumnWidth - 25;
            int textAvailableWidth = cardWidth - 48; // Exact width available for text (36px left + 12px right)

            Font answerFont = new Font("Segoe UI", dynamicFontSize);

            // 5. Populate Answer CheckBoxes with exact measured height so text NEVER clips
            for (int i = 0; i < answerCount; i++)
            {
                string answerText = answersArray[0, i];
                bool isRight = (answersArray[1, i] == "Correct");

                // Measure the exact height needed for this specific wrapped text
                Size measuredText = TextRenderer.MeasureText(
                    answerText,
                    answerFont,
                    new Size(textAvailableWidth, 0),
                    TextFormatFlags.WordBreak);

                int exactHeight = Math.Max(34, measuredText.Height + (dynamicVerticalPad * 2) + 4);

                CheckBox chk = new CheckBox
                {
                    Text = answerText,
                    Tag = new AnswerTag { IsCorrect = isRight, VisualState = "Default" },
                    AutoSize = false, // Disabled AutoSize so our exact measured height is respected!
                    Size = new Size(cardWidth, exactHeight),
                    Margin = new Padding(0, 2, 0, dynamicBottomMargin),
                    BackColor = Color.Transparent,
                    Font = answerFont
                };

                chk.Paint += (s, pe) =>
                {
                    pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    Rectangle rect = new Rectangle(0, 0, chk.Width - 1, chk.Height - 1);

                    AnswerTag tag = chk.Tag as AnswerTag;
                    Color startColor = Color.FromArgb(130, 195, 255); // Prominent sky blue
                    Color endColor = Color.FromArgb(245, 250, 255);
                    Color borderColor = Color.FromArgb(70, 150, 230);

                    if (tag?.VisualState == "Correct")
                    {
                        startColor = Color.FromArgb(95, 205, 125);   // Prominent emerald green
                        endColor = Color.FromArgb(235, 255, 240);
                        borderColor = Color.FromArgb(40, 155, 75);
                    }
                    else if (tag?.VisualState == "Wrong")
                    {
                        startColor = Color.FromArgb(245, 115, 115);  // Prominent coral red
                        endColor = Color.FromArgb(255, 240, 240);
                        borderColor = Color.FromArgb(200, 45, 45);
                    }

                    using (GraphicsPath path = GetRoundedRectPath(rect, 12))
                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        rect,
                        startColor,
                        endColor,
                        LinearGradientMode.Horizontal))
                    using (Pen borderPen = new Pen(borderColor, 2f))
                    {
                        pe.Graphics.Clear(flowAnswers.BackColor);
                        pe.Graphics.FillPath(brush, path);
                        pe.Graphics.DrawPath(borderPen, path);
                    }

                    ControlPaint.DrawCheckBox(
                        pe.Graphics,
                        12,
                        (chk.Height - 16) / 2,
                        16,
                        16,
                        chk.Checked ? ButtonState.Checked : ButtonState.Normal);

                    Rectangle textRect = new Rectangle(
                        36,
                        dynamicVerticalPad,
                        chk.Width - 48,
                        chk.Height - (dynamicVerticalPad * 2));

                    TextRenderer.DrawText(
                        pe.Graphics,
                        chk.Text,
                        chk.Font,
                        textRect,
                        Color.Black,
                        TextFormatFlags.WordBreak | TextFormatFlags.VerticalCenter);
                };

                flowAnswers.Controls.Add(chk);
            }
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
            if (!_isGraded)
            {
                foreach (Control ctrl in flowAnswers.Controls)
                {
                    if (ctrl is CheckBox chk && chk.Tag is AnswerTag tag)
                    {
                        if (tag.IsCorrect)
                        {
                            tag.VisualState = "Correct";
                        }
                        else if (chk.Checked)
                        {
                            tag.VisualState = "Wrong";
                        }

                        chk.Enabled = false;
                        chk.Invalidate();
                        Control pnlExp = this.Controls["pnlExplanation"];
                        if (pnlExp != null)
                        {
                            pnlExp.Visible = true;
                        }
                        else
                        {
                            NewQuestion();
                        }
                    }
                }

                if (string.IsNullOrWhiteSpace(LblExplanation.Text))
                {
                    LblExplanation.Text = string.IsNullOrWhiteSpace(Explanation)
                        ? "No additional explanation provided for this question."
                        : Explanation;
                }
                LblExplanation.Visible = true;

                BtnFinish.Text = "Next Question";
                _isGraded = true;
            }
            else
            {
                NewQuestion();
            }
        }
    }
}