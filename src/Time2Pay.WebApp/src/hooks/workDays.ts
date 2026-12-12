import {$api} from "../api/client.ts";
import {useQueryClient} from "@tanstack/react-query";

export const useCreateWorkDay = () => {
    const queryClient = useQueryClient();

    return $api.useMutation("post", "/employments/{employmentId}/workdays", {
        onSuccess: (createdWorkDay) => {
            console.log("Created", createdWorkDay);
            void queryClient.invalidateQueries({queryKey: ["get", "/employments/{employmentId}/workdays"]})
        }
    });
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
