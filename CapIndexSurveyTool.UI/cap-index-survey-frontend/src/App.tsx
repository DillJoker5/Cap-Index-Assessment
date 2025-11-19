import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import SurveyPage from "./pages/SurveyPage";

const queryClient = new QueryClient();

const App = () => {
  return (
    <QueryClientProvider client={queryClient}>
      <SurveyPage />
    </QueryClientProvider>
  );
}

export default App
