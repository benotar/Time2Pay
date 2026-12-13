import {Alert, Button, Center, Loader, Modal, Paper, Stack, Text, Title} from "@mantine/core";
import {useDisclosure} from "@mantine/hooks";
import {EmploymentForm, type EmploymentFormResult} from "../components/EmploymentFormResult.tsx";
import {MonthView} from "../components/MonthView.tsx";
import {$api} from "../api/client.ts";
import {useQueryClient} from "@tanstack/react-query";

export function DashboardPage() {
    const [opened, {open, close}] = useDisclosure(false);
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

    const handleClose = () => {
        createEmployment.reset();
        close();
    }

    const handleCreate = (values: EmploymentFormResult) => {
        console.log(values);

        createEmployment.mutate({body: values}, {onSuccess: () => close()});
    }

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
                        <Button mt="sm" onClick={open}>Додати місце роботи</Button>
                    </Stack>
                </Paper>
            ) : (
                <MonthView employments={employments.items ?? []} onAddEmployment={open}/>
            )}

            <Modal opened={opened} onClose={handleClose} title="Нове місце роботи">
                {createEmployment.error ? (
                    <Alert color="red" mb="md">Не вдалося зберегти. Спробуйте ще раз.</Alert>
                ) : null}
                <EmploymentForm onSubmit={handleCreate} onCancel={handleClose} loading={createEmployment.isPending}/>
            </Modal>
        </>
    );
}
