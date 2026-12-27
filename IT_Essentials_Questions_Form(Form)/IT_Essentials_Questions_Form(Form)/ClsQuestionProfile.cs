using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT_Essentials_Questions_Form_Form_
{
    public class ClsQuestionProfile
    {
        public string Image { get; set; }
        public double Indexer { get; set; }
        public string Question { get; set; }
        public string Explanation { get; set; }
        public string[,] Answers_RightAnswers { get; set; }
    }

    public class ClsSimple : ClsQuestionProfile
    {
        public ClsSimple(double indexer, string question, string[,] answers, string explanation)
        {
            Indexer = indexer;
            Question = question;
            Answers_RightAnswers = answers;
            Explanation = explanation;
        }
    }

    public class ClsPicture : ClsQuestionProfile
    {
        public ClsPicture(double indexer, string question, string[,] answers, string image, string explanation)
        {
            Indexer = indexer;
            Question = question;
            Answers_RightAnswers = answers;
            Image = image;
            Explanation = explanation;
        }
    }

    public class ClsStepByStepImage : ClsQuestionProfile
    {
        public ClsStepByStepImage(string image, string explanation)
        {
            Image = image;
            Explanation = explanation;
        }
    }
}
