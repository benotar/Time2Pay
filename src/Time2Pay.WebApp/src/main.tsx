import {createRoot} from 'react-dom/client'
import {AuthProvider} from "react-oidc-context";
import {MantineProvider} from "@mantine/core";
import {DatesProvider} from "@mantine/dates";
import {QueryClient, QueryClientProvider} from "@tanstack/react-query";
import dayjs from "dayjs";
import customParseFormat from "dayjs/plugin/customParseFormat";
import 'dayjs/locale/uk';
import '@mantine/core/styles.css';
import '@mantine/dates/styles.css';
import './index.css';
import App from "./App.tsx";
import userManager from "./auth/userManager.ts";

dayjs.extend(customParseFormat);

const queryClient = new QueryClient();

createRoot(document.getElementById('root')!).render(
    <AuthProvider userManager={userManager}
                  onSigninCallback={() => window.history.replaceState({}, document.title, window.location.pathname)}>
        <QueryClientProvider client={queryClient}>
            <MantineProvider defaultColorScheme="dark">
                <DatesProvider settings={{locale: 'uk'}}>
                    <App/>
                </DatesProvider>
            </MantineProvider>
        </QueryClientProvider>
    </AuthProvider>
);
