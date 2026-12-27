using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace IT_Essentials_Questions_Form_Form_
{
    public partial class QuestionWindow : Form
    {
        Thread th;
        private readonly List<ClsQuestionProfile> QuestionList = new List<ClsQuestionProfile>();

        public QuestionWindow()
        {
            InitializeComponent();
        }

        private void QuestionWindow_Load(object sender, EventArgs e)
        {
            if (File.Exists("IT_Essentials_UnFormat_Questions.txt"))
            {
                FileReader("IT_Essentials_UnFormat_Questions.txt");
            }
            else
            {
                MessageBox.Show("Question file not found.");
            }
        }

        private void FileReader(string filePath)
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                int questionIndex = 0;
                int subCaseIndex = 0;
                string currentQuestion = "";
                int answerIndex = 0;
                string[,] answers = new string[2, 10];
                string image = null;
                bool hasPendingQuestion = false; // Tracks ANY active question, even if it has 0 answers

                while ((line = reader.ReadLine()) != null)
                {
                    string trimmed = line.Trim();

                    // 1. "Other case" or "Case 2:"
                    if (trimmed.StartsWith("<p><strong>Other case", StringComparison.OrdinalIgnoreCase) ||
                        Regex.IsMatch(trimmed, @"^<p><strong>Case\s*\d+", RegexOptions.IgnoreCase))
                    {
                        if (hasPendingQuestion)
                        {
                            SaveQuestion(ref questionIndex, ref subCaseIndex, currentQuestion, answers, image, null);
                            answers = new string[2, 10];
                            answerIndex = 0;
                            image = null;
                        }
                        subCaseIndex++;
                        hasPendingQuestion = true;
                    }
                    // 2. Normal Question Header
                    else if (trimmed.StartsWith("<p><strong>"))
                    {
                        // Flush the previous question even if it had 0 answers (e.g. image-only questions)
                        if (hasPendingQuestion)
                        {
                            SaveQuestion(ref questionIndex, ref subCaseIndex, currentQuestion, answers, image, null);
                            answers = new string[2, 10];
                            answerIndex = 0;
                            image = null;
                        }

                        subCaseIndex = 0;
                        hasPendingQuestion = true;
                        string rawQuestionBlock = ReadUntilTag(reader, trimmed, "</p>");

                        if (rawQuestionBlock.Contains("<img"))
                        {
                            image = ExtractImageSrcFromText(rawQuestionBlock);
                        }

                        currentQuestion = StripHtmlTags(rawQuestionBlock);
                    }
                    // 3. Correct Answer
                    else if (trimmed.Contains("<li class=\"correct_answer\">"))
                    {
                        string rawAnswer = ReadUntilTag(reader, trimmed, "</li>");
                        if (answerIndex < 10)
                        {
                            answers[0, answerIndex] = StripHtmlTags(rawAnswer);
                            answers[1, answerIndex] = "Correct";
                            answerIndex++;
                        }
                    }
                    // 4. Wrong Answer
                    else if (trimmed.Contains("<li>"))
                    {
                        string rawAnswer = ReadUntilTag(reader, trimmed, "</li>");
                        if (answerIndex < 10)
                        {
                            answers[0, answerIndex] = StripHtmlTags(rawAnswer);
                            answerIndex++;
                        }
                    }
                    // 5. Standalone Image (outside <p>)
                    else if (trimmed.Contains("<img"))
                    {
                        string rawImg = ReadUntilTag(reader, trimmed, ">");
                        image = ExtractImageSrcFromText(rawImg);
                    }
                    // 6. Explanation Box
                    else if (trimmed.Contains("<div class=\"message_box success\""))
                    {
                        string rawExplanation = ReadUntilTag(reader, trimmed, "</div>");
                        string explanation = StripHtmlTags(rawExplanation);

                        // If previous sub-cases of this same question had no explanation (like Q1), copy this shared explanation to them
                        for (int i = QuestionList.Count - 1; i >= 0; i--)
                        {
                            if (QuestionList[i].Question == currentQuestion && QuestionList[i].Explanation == null)
                            {
                                QuestionList[i].Explanation = explanation;
                            }
                            else
                            {
                                break;
                            }
                        }

                        if (hasPendingQuestion)
                        {
                            SaveQuestion(ref questionIndex, ref subCaseIndex, currentQuestion, answers, image, explanation);
                        }

                        answers = new string[2, 10];
                        answerIndex = 0;
                        image = null;
                        hasPendingQuestion = false;
                    }
                }

                // Flush the very last item at EOF if needed
                if (hasPendingQuestion)
                {
                    SaveQuestion(ref questionIndex, ref subCaseIndex, currentQuestion, answers, image, null);
                }
            }
        }

        private void SaveQuestion(ref int questionIndex, ref int subCaseIndex, string question, string[,] answers, string image, string explanation)
        {
            double finalIndexer;

            if (subCaseIndex == 0)
            {
                questionIndex++;
                finalIndexer = questionIndex;
            }
            else
            {
                finalIndexer = Math.Round(questionIndex + (subCaseIndex * 0.1), 1);
            }

            // If there are no <li> answers at all, save as ClsStepByStepImage (keeping the Question text as well)
            if (answers[0, 0] == null && image != null)
            {
                var stepItem = new ClsStepByStepImage(image, explanation)
                {
                    Indexer = finalIndexer,
                    Question = question
                };
                QuestionList.Add(stepItem);
            }
            else if (image != null)
            {
                QuestionList.Add(new ClsPicture(finalIndexer, question, answers, image, explanation));
            }
            else
            {
                QuestionList.Add(new ClsSimple(finalIndexer, question, answers, explanation));
            }
        }

        private string ReadUntilTag(StreamReader reader, string initialLine, string endTag)
        {
            string buffer = initialLine;
            while (!buffer.Contains(endTag))
            {
                string nextLine = reader.ReadLine();
                if (nextLine == null) break;
                buffer += " " + nextLine.Trim();
            }
            return buffer;
        }

        private string ExtractImageSrcFromText(string htmlText)
        {
            Match match = Regex.Match(htmlText, "src=\"([^\"]+)\"");
            return match.Success ? match.Groups[1].Value : null;
        }

        private string StripHtmlTags(string input)
        {
            // Replace <br /> with a space or newline before stripping tags so text doesn't mash together
            string withSpaces = Regex.Replace(input, @"<br\s*/?>", " ");
            return Regex.Replace(withSpaces, "<.*?>", string.Empty).Trim();
        }

        private void BtnStart_MouseClick(object sender, MouseEventArgs e)
        {
            NewQuestion();
        }

        public void NewQuestion()
        {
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
    }
}