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

export type ProblemDetails = {
    title?: string;
    detail?: string;
    status?: number;
    [key: string]: unknown;
};

export class ApiError extends Error {
    readonly status: number;
    readonly problem: ProblemDetails | null;

    constructor(status: number, problem: ProblemDetails | null) {
        super(problem?.detail ?? problem?.title ?? `HTTP ${status}`);
        this.name = "ApiError";
        this.status = status;
        this.problem = problem;
    }
}

export const retryUnlessClientError = (failureCount: number, error: unknown) =>
    !(error instanceof ApiError && error.status < 500) && failureCount < 3;

const throwOnErrorMiddleware: Middleware = {
    async onResponse({response}) {
        if (!response.ok) {
            const body = await response.clone().text();
            let problem: ProblemDetails | null;

            try {
                problem = body ? JSON.parse(body) as ProblemDetails : null;
            } catch {
                problem = {detail: body};
            }

            throw new ApiError(response.status, problem);
        }

        return response;
    }
};

const fetchClient = createFetchClient<paths>({
    baseUrl: import.meta.env.VITE_API_URL,
});

fetchClient.use(authMiddleware, throwOnErrorMiddleware);

export const $api = createClient(fetchClient);
