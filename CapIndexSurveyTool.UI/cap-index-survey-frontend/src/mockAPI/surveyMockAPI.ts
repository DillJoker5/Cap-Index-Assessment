import axios from "axios";

const mockAPI = axios.create({
    baseURL: "http://localhost:5000/api",
});

export const fetchSurvey = async (id: number) => {
    const resp = await mockAPI.get(`/surveys/${id}`);
    return resp.data;
};

export const submitResponse = async (response: any) => {
    const resp = await mockAPI.get(`/responses`, response);
    return resp.data;
};