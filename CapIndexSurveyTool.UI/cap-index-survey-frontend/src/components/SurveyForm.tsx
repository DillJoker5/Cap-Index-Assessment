import React, { useState } from "react";
import QuestionRenderer from "./QuestionRenderer";
import { submitResponse } from "../mockAPI/surveyMockAPI";

interface SurveyFormProps {
    survey: any;
}

const SurveyForm: React.FC<SurveyFormProps> = ({ survey }) => {
    const [responses, setResponses] = useState<Record<number, any>>({});
    const [score, setScore] = useState<number | null>(null);

    const handleChange = (questionId: number, value: any) => {
        setResponses(prev => ({ ...prev, [questionId]: value }));
    };

    const isVisibile = (question: any) => {
        // Check if it has a Parent Question
        if (!question.parentQuestionId) return true;

        const parentValue = responses[question.parentQuestionId];
        
        return parentValue === question.visibilityAnswerId;
    };

    const handleSubmit = async () => {
        const answers = Object.entries(responses).map(([questionId, value]) => ({
            questionId: Number(questionId),
            answerOptionId: typeof value === "number" ? value : undefined,
            freeText: typeof value === "string" ? value : undefined
        }));

        const resp = await submitResponse({ surveyId: survey.id, answers });
        setScore(resp.totalScore);
    };

    return (
        <div>
            <h2>{survey.title}</h2>
            {survey.questions.map((question: any) => (
                <QuestionRenderer
                    key={question.id}
                    question={question}
                    responses={responses}
                    onChange={handleChange}
                    isVisible={isVisibile(question)}
                />
            ))}
            <button onClick={handleSubmit}>Submit</button>
            {score !== null && <p>Total Score: {score}</p>}
        </div>
    );
};

export default SurveyForm;