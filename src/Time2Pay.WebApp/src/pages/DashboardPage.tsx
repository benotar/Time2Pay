import {Alert, Button, Center, Loader, Modal, Paper, Stack, Text, Title} from "@mantine/core";
import {useDisclosure} from "@mantine/hooks";
import {useState} from "react";
import {EmploymentForm, type EmploymentFormResult} from "../components/EmploymentFormResult.tsx";
import {MonthView} from "../components/MonthView.tsx";
import {$api} from "../api/client.ts";
import type {EmploymentModel} from "../api/types.ts";
import {useQueryClient} from "@tanstack/react-query";

export function DashboardPage() {
    const [opened, {open, close}] = useDisclosure(false);
    const [editing, setEditing] = useState<EmploymentModel>();
    const queryClient = useQueryClient();

    const {data: employments, isError, isPending, refetch} = $api.useQuery("get", "/employments", {
        params: {
            query: {
                Page: 1,
                PageSize: 10
            }
        }
    });

    const createEmployment = $api.useMutation("post", "/employments", {
        onSuccess: (createdEmployment) => {
            console.log(`Created employment ${JSON.stringify(createdEmployment)}`);
            void queryClient.invalidateQueries({queryKey: ["get", "/employments"]});
        }
    });

    const refreshEmployments = () => queryClient.invalidateQueries({queryKey: ["get", "/employments"]});

    const updateEmployment = $api.useMutation("put", "/employments/{id}", {onSuccess: refreshEmployments});

    const deleteEmployment = $api.useMutation("delete", "/employments/{id}", {onSuccess: refreshEmployments});

    const handleOpen = (employment?: EmploymentModel) => {
        setEditing(employment);
        open();
    }

    const handleClose = () => {
        createEmployment.reset();
        updateEmployment.reset();
        deleteEmployment.reset();
        close();
    }

    const handleSubmit = (values: EmploymentFormResult) => {
        if (editing) {
            updateEmployment.mutate({params: {path: {id: editing.id}}, body: values}, {onSuccess: handleClose});
        } else {
            createEmployment.mutate({body: values}, {onSuccess: handleClose});
        }
    }

    const saveError: unknown = createEmployment.error ?? updateEmployment.error;
    const deleteError: unknown = deleteEmployment.error;

    if (isPending) {
        return <Center py="xl"><Loader/></Center>;
    }

    if (isError) {
        return (
            <Alert color="red" title="Не вдалося завантажити місця роботи" mt="xl">
                <Stack gap="sm" align="flex-start">
                    <Text size="sm">Перевірте з'єднання та спробуйте ще раз.</Text>
                    <Button variant="light" color="red" onClick={() => refetch()}>Спробувати ще раз</Button>
                </Stack>
            </Alert>
        );
    }

    const isEmpty = !employments?.items?.length;

    return (
        <>
            {isEmpty ? (
                <Paper withBorder radius="md" p="xl" mt="xl">
                    <Stack align="center" gap="sm">
                        <Title order={2}>Додайте місце роботи</Title>
                        <Text c="dimmed" ta="center" maw={420}>
                            Робочі дні й розрахунок зарплати прив'язуються до місця роботи.
                            Почніть з нього.
                        </Text>
                        <Button mt="sm" onClick={() => handleOpen()}>Додати місце роботи</Button>
                    </Stack>
                </Paper>
            ) : (
                <MonthView employments={employments.items ?? []} onAddEmployment={() => handleOpen()}
                           onEditEmployment={handleOpen}/>
            )}

            <Modal opened={opened} onClose={handleClose} title={editing ? "Змінити місце роботи" : "Нове місце роботи"}>
                {saveError ? (
                    <Alert color="red" mb="md">Не вдалося зберегти. Спробуйте ще раз.</Alert>
                ) : deleteError ? (
                    <Alert color="red" mb="md">Не вдалося видалити. Спробуйте ще раз.</Alert>
                ) : null}
                <EmploymentForm
                    key={editing?.id ?? "new"}
                    employment={editing}
                    onSubmit={handleSubmit}
                    onCancel={handleClose}
                    loading={createEmployment.isPending || updateEmployment.isPending}
                    deletion={editing && {
                        question: `Видалити «${editing.name}»? Разом з ним зникнуть усі його ставки й робочі дні.`,
                        onConfirm: () => deleteEmployment.mutate({params: {path: {id: editing.id}}},
                            {onSuccess: handleClose}),
                        loading: deleteEmployment.isPending
                    }}
                />
            </Modal>
        </>
    );
}
