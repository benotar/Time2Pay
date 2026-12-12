import createFetchClient, {type Middleware} from "openapi-fetch";
import type {paths} from "./schema";
import createClient from "openapi-react-query";
import userManager from "../auth/userManager.ts";

const authMiddleware: Middleware = {
    async onRequest({request}) {
        const user = await userManager.getUser();

        if (user?.access_token) {
            request.headers.set("Authorization", `Bearer ${user.access_token}`);
        }

        return request;
    }
};


const fetchClient = createFetchClient<paths>({
    baseUrl: "http://localhost:5228",
});

fetchClient.use(authMiddleware);

export const $api = createClient(fetchClient);
