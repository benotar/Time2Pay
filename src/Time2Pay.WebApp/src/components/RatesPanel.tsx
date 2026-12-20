import {Alert, Button, Center, Group, Loader, Paper, Stack, Text, UnstyledButton} from "@mantine/core";
import dayjs from "dayjs";
import {useState} from "react";
import {type CreateRateModel, RateForm} from "./RateForm.tsx";
import {ApiError} from "../api/client.ts";
import {type CompensationRateModel, RATE_TYPES} from "../api/types.ts";
import {useCreateRate, useDeleteRate, useGetRates, useUpdateRate} from "../hooks/rates.ts";

type Props = {
    employmentId: string;
    onClose: () => void;
};

type Period = CompensationRateModel["period"];

export function RatesPanel({employmentId, onClose}: Props) {
    const [editing, setEditing] = useState<CompensationRateModel | "new" | null>(null);
    const [overlap, setOverlap] = useState(false);

    const ratesQuery = useGetRates(employmentId);
    const createRate = useCreateRate();
    const updateRate = useUpdateRate();
    const deleteRate = useDeleteRate();

    if (ratesQuery.isPending) {
        return <Center py="md"><Loader size="sm"/></Center>;
    }

    if (ratesQuery.isError) {
        return (
            <Alert color="red" title="Не вдалося завантажити ставки">
                <Button size="xs" variant="light" color="red" onClick={() => ratesQuery.refetch()}>
                    Спробувати ще раз
                </Button>
            </Alert>
        );
    }

    const rates = (ratesQuery.data.items ?? [])
        .toSorted((a, b) => b.period.start.localeCompare(a.period.start));

    const resetErrors = () => {
        setOverlap(false);
        createRate.reset();
        updateRate.reset();
        deleteRate.reset();
    }

    const showList = () => {
        resetErrors();
        setEditing(null);
    }

    if (editing === null && rates.length > 0) {
        return (
            <Stack gap="xs">
                {rates.map((rate) => (
                    <UnstyledButton key={rate.id} onClick={() => setEditing(rate)}>
                        <Paper withBorder radius="md" p="sm">
                            <Group justify="space-between" wrap="nowrap">
                                <div>
                                    <Text fw={600}>{formatAmount(rate)}</Text>
                                    <Text size="sm" c="dimmed">{formatPeriod(rate.period)}</Text>
                                </div>
                                <Text size="sm" c="blue">Змінити</Text>
                            </Group>
                        </Paper>
                    </UnstyledButton>
                ))}
                <Button mt="xs" onClick={() => setEditing("new")}>Додати ставку</Button>
            </Stack>
        );
    }

    const rate = editing === "new" || editing === null ? undefined : editing;

    const handleSubmit = (values: CreateRateModel) => {
        resetErrors();

        // Під час зміни ставки API не перевіряє, чи перетинаються дати, тому перевіряємо тут
        if (rates.some((other) => other.id !== rate?.id && overlaps(other.period, values.period))) {
            setOverlap(true);
            return;
        }

        if (rate) {
            updateRate.mutate({params: {path: {employmentId, id: rate.id}}, body: values}, {onSuccess: showList});
        } else {
            createRate.mutate({params: {path: {employmentId}}, body: values}, {onSuccess: showList});
        }
    }

    const saveError: unknown = createRate.error ?? updateRate.error;
    const deleteError: unknown = deleteRate.error;
    const conflict = overlap || (saveError instanceof ApiError && saveError.status === 409);

    return (
        <>
            <Text fw={600} mb="sm">{rate ? "Змінити ставку" : "Нова ставка"}</Text>
            {conflict ? (
                <Alert color="red" mb="md">
                    На ці дати вже є інша ставка. Змініть період або спершу вкажіть дату завершення в тій ставці.
                </Alert>
            ) : saveError ? (
                <Alert color="red" mb="md">Не вдалося зберегти. Спробуйте ще раз.</Alert>
            ) : deleteError ? (
                <Alert color="red" mb="md">Не вдалося видалити. Спробуйте ще раз.</Alert>
            ) : null}
            <RateForm
                rate={rate}
                onSubmit={handleSubmit}
                onCancel={rates.length > 0 ? showList : onClose}
                loading={createRate.isPending || updateRate.isPending}
                deletion={rate && {
                    question: "Видалити ставку? Дні за цей період залишаться, але не враховуватимуться в зарплаті.",
                    onConfirm: () => deleteRate.mutate({params: {path: {employmentId, id: rate.id}}},
                        {onSuccess: showList}),
                    loading: deleteRate.isPending
                }}
            />
        </>
    );
}

// рядки YYYY-MM-DD порівнюються як дати; без дати завершення ставка діє безстроково
function overlaps(a: Period, b: Period): boolean {
    return (b.end === null || a.start <= b.end) && (a.end === null || b.start <= a.end);
}

function formatAmount({amount, currency, rateType}: CompensationRateModel): string {
    const money = new Intl.NumberFormat("uk-UA", {
        style: "currency",
        currency: currency.toUpperCase(),
        maximumFractionDigits: 2
    }).format(Number(amount));

    return rateType === "None" ? money : `${money} ${RATE_TYPES[rateType].label.toLowerCase()}`;
}

function formatPeriod({start, end}: Period): string {
    const format = (date: string) => dayjs(date).format("DD.MM.YYYY");

    return end ? `${format(start)} – ${format(end)}` : `з ${format(start)}`;
}
