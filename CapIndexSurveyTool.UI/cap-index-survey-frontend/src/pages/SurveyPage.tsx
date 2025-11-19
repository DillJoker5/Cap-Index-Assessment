import React from "react";
import { useQuery } from "@tanstack/react-query";
import { fetchSurvey } from "../mockAPI/surveyMockAPI";
import SurveyForm from "../components/SurveyForm";

const SurveyPage: React.FC = () => {
    const { data, isLoading } = useQuery({
        queryKey: ["survey"],
        queryFn: () => fetchSurvey(1)
    });

    if (isLoading) return <p>Loading...</p>
    if (!data) return <p>Survey not found.</p>

    return <SurveyForm survey={data} />;
}

export default SurveyPage;