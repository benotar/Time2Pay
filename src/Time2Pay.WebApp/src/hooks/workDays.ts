import {$api, retryUnlessClientError} from "../api/client.ts";
import {keepPreviousData, useQueryClient} from "@tanstack/react-query";
import type {SalaryType} from "../api/types.ts";

export const useCreateWorkDay = () => {
    const queryClient = useQueryClient();

    return $api.useMutation("post", "/employments/{employmentId}/workdays", {
        onSuccess: (createdWorkDay) => {
            console.log("Created", createdWorkDay);
            void queryClient.invalidateQueries({queryKey: ["get", "/employments/{employmentId}/workdays"]});
            void queryClient.invalidateQueries({queryKey: ["get", "/employments/{employmentId}/workdays/statistics"]});
        }
    });
}

const useRefreshWorkDays = () => {
    const queryClient = useQueryClient();

    return () => {
        void queryClient.invalidateQueries({queryKey: ["get", "/employments/{employmentId}/workdays"]});
        void queryClient.invalidateQueries({queryKey: ["get", "/employments/{employmentId}/workdays/statistics"]});
    };
}

export const useUpdateWorkDay = () => {
    return $api.useMutation("put", "/employments/{employmentId}/workdays/{id}", {onSuccess: useRefreshWorkDays()});
}

export const useDeleteWorkDay = () => {
    return $api.useMutation("delete", "/employments/{employmentId}/workdays/{id}", {onSuccess: useRefreshWorkDays()});
}

type useGetWorkDaysProps = {
    employmentId: string;
    page: number;
    pageSize: number;
    from: string;
    to: string;
};
export const useGetWorkDays = (props: useGetWorkDaysProps) => {
    return $api.useQuery("get", "/employments/{employmentId}/workdays", {
        params: {
            path: {
                employmentId: props.employmentId
            },
            query: {
                Page: props.page,
                PageSize: props.pageSize,
                From: props.from,
                To: props.to
            }
        }
    });
}

type useGetWorkDayStatisticsProps = {
    employmentId: string;
    from: string;
    to: string;
    salaryType: SalaryType;
};
export const useGetWorkDayStatistics = (props: useGetWorkDayStatisticsProps) => {
    return $api.useQuery("get", "/employments/{employmentId}/workdays/statistics", {
        params: {
            path: {
                employmentId: props.employmentId
            },
            query: {
                From: props.from,
                To: props.to,
                SalaryType: props.salaryType
            }
        }
    }, {
        retry: retryUnlessClientError,
        placeholderData: keepPreviousData
    });
}
