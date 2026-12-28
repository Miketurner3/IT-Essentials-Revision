using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Windows.Forms;

namespace IT_Essentials_Questions_Form_Form_
{
    public partial class FrmPictureQuestion : Form
    {
        Thread th;
        private bool _isGraded = false;

        public ClsPicture Question { get; set; }
        public List<ClsQuestionProfile> QuestionList { get; set; }

        private class AnswerTag
        {
            public bool IsCorrect { get; set; }
            public string VisualState { get; set; } = "Default";
        }

        public FrmPictureQuestion()
        {
            InitializeComponent();
        }

        public FrmPictureQuestion(ClsPicture question, List<ClsQuestionProfile> questionList) : this()
        {
            Question = question;
            QuestionList = questionList;
        }

        private void FrmPictureQuestion_Load(object sender, EventArgs e)
        {
            if (Question == null) return;

            int margin = 20;
            int columnGap = 16;
            int fullWidth = this.ClientSize.Width - (margin * 2);

            // 1. LblQuestion spans 100% of the screen width at the top
            LblQuestion.Left = margin;
            LblQuestion.Top = margin;
            LblQuestion.AutoSize = true;
            LblQuestion.MinimumSize = new Size(fullWidth, 60);
            LblQuestion.MaximumSize = new Size(fullWidth, 0);
            LblQuestion.Padding = new Padding(15, 10, 15, 10);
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

            // 2. Three-column layout below LblQuestion: Picture (30%) | Answers (42%) | Explanation (28%)
            int rowTop = LblQuestion.Bottom + 15;
            int maxContentHeight = (BtnFinish.Top - rowTop) - 15;
            if (maxContentHeight < 200) maxContentHeight = this.ClientSize.Height - rowTop - 75;

            int usableBottomWidth = fullWidth - (columnGap * 2);
            int pictureColumnWidth = (int)(usableBottomWidth * 0.30);
            int answersColumnWidth = (int)(usableBottomWidth * 0.42);
            int explanationColumnWidth = usableBottomWidth - pictureColumnWidth - answersColumnWidth;

            int pictureLeft = margin;
            int answersLeft = pictureLeft + pictureColumnWidth + columnGap;
            int explanationLeft = answersLeft + answersColumnWidth + columnGap;

            // 3. PictureBox on the left (30% width)
            PictureBox picBox = this.Controls["PicQuestion"] as PictureBox;
            if (picBox == null)
            {
                picBox = new PictureBox { Name = "PicQuestion" };
                this.Controls.Add(picBox);
            }

            picBox.Left = pictureLeft;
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

            // 4. Scrollable Explanation Card on the right (~28% width)
            string explanationText = string.IsNullOrWhiteSpace(Question.Explanation)
                ? "No additional explanation provided for this question."
                : Question.Explanation;

            float expFontSize = 12.5F;
            int expTextWidth = explanationColumnWidth - 45;
            while (expFontSize > 9F)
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
                Padding = new Padding(12, 10, 12, 10),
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

            LblExplanation.Parent = pnlExplanation;
            LblExplanation.Visible = true;
            LblExplanation.Left = 10;
            LblExplanation.Top = 10;
            LblExplanation.Font = new Font("Segoe UI", expFontSize);
            LblExplanation.AutoSize = true;
            LblExplanation.MinimumSize = new Size(expTextWidth, 0);
            LblExplanation.MaximumSize = new Size(expTextWidth, 0);
            LblExplanation.BackColor = Color.Transparent;
            LblExplanation.Text = explanationText;

            this.Controls.Add(pnlExplanation);
            // 5. Create and populate flowAnswers in the middle column (42% width)
            FlowLayoutPanel flowAnswers = new FlowLayoutPanel
            {
                Name = "flowAnswers",
                Left = answersLeft,
                Top = rowTop,
                Width = answersColumnWidth,
                Height = maxContentHeight,
                AutoScroll = true,
                WrapContents = false,
                FlowDirection = FlowDirection.TopDown
            };
            this.Controls.Add(flowAnswers);

            string[,] answersArray = Question.Answers_RightAnswers;
            if (answersArray == null) return;

            int answerCount = 0;
            for (int i = 0; i < 10; i++)
            {
                if (!string.IsNullOrEmpty(answersArray[0, i])) answerCount++;
                else break;
            }

            float dynamicFontSize = answerCount <= 4 ? 13F : (answerCount <= 6 ? 11F : 9.5F);
            int dynamicBottomMargin = answerCount <= 4 ? 8 : 5;
            int dynamicVerticalPad = answerCount <= 4 ? 8 : 5;
            int cardWidth = answersColumnWidth - 26;
            int textAvailableWidth = cardWidth - 46;

            // Auto-shrink font size if combined height of all answer cards exceeds available vertical space
            while (dynamicFontSize > 9F)
            {
                int totalEstimatedHeight = 0;
                using (Font testFont = new Font("Segoe UI", dynamicFontSize))
                {
                    for (int i = 0; i < answerCount; i++)
                    {
                        Size sz = TextRenderer.MeasureText(
                            answersArray[0, i],
                            testFont,
                            new Size(textAvailableWidth, 0),
                            TextFormatFlags.WordBreak);
                        totalEstimatedHeight += Math.Max(32, sz.Height + (dynamicVerticalPad * 2) + 4) + dynamicBottomMargin + 2;
                    }
                }
                if (totalEstimatedHeight <= maxContentHeight) break;
                dynamicFontSize -= 0.5F;
            }

            Font answerFont = new Font("Segoe UI", dynamicFontSize);

            for (int i = 0; i < answerCount; i++)
            {
                string answerText = answersArray[0, i];
                bool isRight = (answersArray[1, i] == "Correct");

                Size measuredText = TextRenderer.MeasureText(
                    answerText,
                    answerFont,
                    new Size(textAvailableWidth, 0),
                    TextFormatFlags.WordBreak);

                int exactHeight = Math.Max(32, measuredText.Height + (dynamicVerticalPad * 2) + 4);

                CheckBox chk = new CheckBox
                {
                    Text = answerText,
                    Tag = new AnswerTag { IsCorrect = isRight, VisualState = "Default" },
                    AutoSize = false,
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
                    Color startColor = Color.FromArgb(130, 195, 255);
                    Color endColor = Color.FromArgb(245, 250, 255);
                    Color borderColor = Color.FromArgb(70, 150, 230);

                    if (tag?.VisualState == "Correct")
                    {
                        startColor = Color.FromArgb(95, 205, 125);
                        endColor = Color.FromArgb(235, 255, 240);
                        borderColor = Color.FromArgb(40, 155, 75);
                    }
                    else if (tag?.VisualState == "Wrong")
                    {
                        startColor = Color.FromArgb(245, 115, 115);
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
                        chk.Width - 46,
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

            BtnFinish.BringToFront();
            BtnFinish.Click -= BtnFinish_Click_1;
            BtnFinish.Click += BtnFinish_Click_1;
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

        private void BtnFinish_Click_1(object sender, EventArgs e)
        {
            if (!_isGraded)
            {
                Control flow = this.Controls["flowAnswers"];
                if (flow != null)
                {
                    foreach (Control ctrl in flow.Controls)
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
                        }
                    }
                }

                Control pnlExp = this.Controls["pnlExplanation"];
                if (pnlExp != null)
                {
                    pnlExp.Visible = true;
                }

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
