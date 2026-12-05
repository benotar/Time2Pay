import {createRoot} from 'react-dom/client'
import './index.css'
import {AuthProvider} from "react-oidc-context";
import App from "./App.tsx";

const oidcConfig = {
    authority: "http://localhost:8080/realms/time2pay",
    client_id: "time2pay-webapp",
    redirect_uri: "http://localhost:5173"
};

createRoot(document.getElementById('root')!).render(
    <AuthProvider {...oidcConfig}>
        <App />
    </AuthProvider>
);
