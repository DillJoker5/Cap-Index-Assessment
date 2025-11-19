## API Structure

| Entity             | Description                                                                                                  |
| ------------------ | ------------------------------------------------------------------------------------------------------------ |
| **Survey**         | Contains multiple questions.                                                                                 |
| **Question**       | Belongs to a survey. May be visible only when its *Parent Question* has a certain answer.      |
| **AnswerOption**   | Represents possible answers for a question (for single or multiple choice). Each may have a **Weight** value.   |
| **Response**       | A user’s submission for a survey, and contains multiple **AnswerResponses**.                                     |
| **AnswerResponse** | Links a question, an answer option (if applicable), and the respondent’s free-text answer; used for scoring. |