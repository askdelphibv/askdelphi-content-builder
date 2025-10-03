using AskDelphiEditingAPI.DTO.TopicLearning.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.TopicLearning.Requests
{
    public class PutUpdateTopicLearningQuizQuestionsRequest
    {
        /// <summary>
        /// Collection of quiz questions for this topic learning
        /// </summary>
        public IEnumerable<RequestTopicLearningQuizQuestion> QuizQuestions { get; set; }
    }
}
