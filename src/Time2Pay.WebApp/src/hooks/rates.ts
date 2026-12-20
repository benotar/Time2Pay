import {$api} from "../api/client.ts";
import {useQueryClient} from "@tanstack/react-query";

export const useGetRates = (employmentId: string) => {
    return $api.useQuery("get", "/employments/{employmentId}/rates", {
        params: {
            path: {
                employmentId: employmentId
            },
            query: {
                Page: 1,
                PageSize: 100
            }
        }
    });
}

const useRefreshRates = () => {
    const queryClient = useQueryClient();

    return () => {
        void queryClient.invalidateQueries({queryKey: ["get", "/employments/{employmentId}/workdays/statistics"]});
        return queryClient.invalidateQueries({queryKey: ["get", "/employments/{employmentId}/rates"]});
    };
}

export const useCreateRate = () => {
    return $api.useMutation("post", "/employments/{employmentId}/rates", {onSuccess: useRefreshRates()});
}

export const useUpdateRate = () => {
    return $api.useMutation("put", "/employments/{employmentId}/rates/{id}", {onSuccess: useRefreshRates()});
}

export const useDeleteRate = () => {
    return $api.useMutation("delete", "/employments/{employmentId}/rates/{id}", {onSuccess: useRefreshRates()});
}
