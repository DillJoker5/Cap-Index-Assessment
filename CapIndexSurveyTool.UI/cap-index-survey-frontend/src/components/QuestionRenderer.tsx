import React from "react";

interface AnswerOption {
    id: number;
    text: string;
    weight: number;
}

interface Question {
    id: number;
    text: string;
    type: string;
    parentQuestionId?: number;
    visibilityAnswerId?: number;
    answerOptions?: AnswerOption[];
}

interface Props {
    question: Question;
    responses: Record<number, any>;
    onChange: (qId: number, value: any) => void;
    isVisible: boolean;
}

const QuestionRenderer: React.FC<Props> = ({ question, responses, onChange, isVisible }) => {
    // Check if the Question is visible
    if (!isVisible) return null;

    const value = responses[question.id] ?? "";

    switch(question.type) {
        case "SingleChoice":
            return (
                <div>
                    <p>{question.text}</p>
                    {question.answerOptions?.map(opt => (
                        <label key={opt.id}>
                            <input
                                type="radio"
                                name={`q-${question.id}`}
                                value={opt.id}
                                checked={value === opt.id}
                                onChange={() => onChange(question.id, opt.id)}
                            />
                        </label>
                    ))}
                </div>
            );
        case "MultipleChoice":
            return (
                <div>
                    <p>{question.text}</p>
                    {question.answerOptions?.map(opt => (
                        <label key={opt.id}>
                            <input
                                type="checkbox"
                                checked={(value || []).includes(opt.id)}
                                onChange={() => {
                                    const previous = new Set(value || []);
                                    previous.has(opt.id) ? previous.delete(opt.id) : previous.add(opt.id);
                                    onChange(question.id, Array.from(previous));
                                }}
                            />
                        </label>
                    ))}
                </div>
            );
        default:
            return (
                <div>
                    <p>{question.text}</p>
                    <textarea
                        value={value}
                        onChange={event => onChange(question.id, event.target.value)}
                    />
                </div>
            )
    }
};

export default QuestionRenderer;