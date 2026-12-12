import {useState} from "react";
import {
    Alert,
    Box,
    Button,
    Group,
    Indicator,
    Loader,
    Modal,
    Paper,
    Select,
    SimpleGrid,
    Stack,
    Text,
    Title
} from "@mantine/core";
import {Calendar} from "@mantine/dates";
import dayjs from "dayjs";
import {DAY_TYPES, type EmploymentModel, type WorkDayModel} from "../api/types.ts";
import {type CreateWorkDayModel, WorkDayForm} from "./WorkDayForm.tsx";
import {useCreateWorkDay, useGetWorkDays} from "../hooks/workDays.ts";

type MonthSummary = {
    workedDays: number;
    workedHours: number;
    expectedSalary: number;
    currency: string
};

type MonthViewProps = {
    employments: EmploymentModel[];
    onAddEmployment: () => void;
};

export function MonthView({employments, onAddEmployment}: MonthViewProps) {
    const [employmentId, setEmploymentId] = useState(employments[0].id);
    const [selectedDate, setSelectedDate] = useState<string | null>(null);
    const [month, setMonth] = useState(() => dayjs().startOf("month").format("YYYY-MM-DD"));

    const from = dayjs(month).startOf("month").format("YYYY-MM-DD");
    const to = dayjs(month).endOf("month").format("YYYY-MM-DD");
    const closeDay = () => setSelectedDate(null);

    const getWorkDaysQuery = useGetWorkDays({
        employmentId,
        page: 1,
        pageSize: 31,
        from,
        to
    });

    const createWorkDayQuery = useCreateWorkDay();

    // TODO: API — робочі дні employmentId за місяць month (потрібен фільтр from/to на беку)
    const workDays: WorkDayModel[] = getWorkDaysQuery?.data?.items ?? [];
    const workDaysLoading = getWorkDaysQuery.isLoading;

    // TODO: API — зведення за місяць (ендпоінта ще немає)
    const summary = null as MonthSummary | null;

    // TODO: API — чи є в місця роботи ставка на цей місяць
    const hasRate = false;

    // TODO: API — useMutation створення робочого дня; closeDay() тільки після успіху
    const handleCreateWorkDay = (values: CreateWorkDayModel) => {
        console.log(employmentId, values);

        createWorkDayQuery.mutate({
            params: {
                path: {
                    employmentId: employmentId
                }
            },
            body: values
        }, {
            onSuccess: () => closeDay()
        });
    }

    const creating = createWorkDayQuery.isPending;
    const createError: unknown = createWorkDayQuery.error;

    const workDayByDate = new Map(workDays.map((d) => [d.date, d]));
    const selectedWorkDay = selectedDate ? workDayByDate.get(selectedDate) : undefined;
    const employment = employments.find((e) => e.id === employmentId) ?? employments[0];

    return (
        <Stack mt="md" gap="lg">
            <Group justify="space-between">
                {employments.length > 1 ? (
                    <Select
                        aria-label="Місце роботи"
                        data={employments.map((e) => ({value: e.id, label: e.name}))}
                        value={employmentId}
                        onChange={(v) => v && setEmploymentId(v)}
                        allowDeselect={false}
                        w={260}
                    />
                ) : (
                    <Title order={2}>{employment.name}</Title>
                )}
                <Button variant="subtle" onClick={onAddEmployment}>Додати місце роботи</Button>
            </Group>

            {!hasRate && (
                <Alert color="yellow" variant="outline" title="Немає ставки">
                    Додайте ставку для цього місця роботи, щоб бачити очікувану зарплату.
                </Alert>
            )}

            <SimpleGrid cols={{base: 1, sm: 3}}>
                <StatTile label="Робочих днів" value={summary ? String(summary.workedDays) : "—"}/>
                <StatTile label="Годин" value={summary ? String(summary.workedHours) : "—"}/>
                <StatTile
                    label="Очікувана зарплата"
                    value={summary ? `${summary.expectedSalary.toLocaleString("uk-UA")} ${summary.currency}` : "—"}
                />
            </SimpleGrid>

            <Paper withBorder radius="md" p="md" pos="relative">
                {workDaysLoading && <Loader size="sm" pos="absolute" top={16} right={16}/>}
                <Calendar
                    fullWidth
                    size="lg"
                    date={month}
                    onDateChange={setMonth}
                    maxLevel="year"
                    hideOutsideDates
                    highlightToday
                    styles={{day: {height: 56}}}
                    getDayProps={(date) => {
                        const type = workDayByDate.get(date)?.dayType;
                        const typeLabel = type && type !== "None" ? `, ${DAY_TYPES[type].label}` : "";
                        return {
                            onClick: () => setSelectedDate(date),
                            "aria-label": `${dayjs(date).locale("uk").format("D MMMM")}${typeLabel}`,
                        };
                    }}
                    renderDay={(date) => {
                        const type = workDayByDate.get(date)?.dayType;
                        const day = dayjs(date).date();
                        if (!type || type === "None") return day;
                        return (
                            <Indicator size={6} color={DAY_TYPES[type].color} position="bottom-center" offset={-4}>
                                <div>{day}</div>
                            </Indicator>
                        );
                    }}
                />
                <Group gap="md" mt="md" justify="center">
                    {Object.values(DAY_TYPES).map(({label, color}) => (
                        <Group key={label} gap={6}>
                            <Box w={8} h={8} bg={color} style={{borderRadius: "50%"}}/>
                            <Text size="sm" c="dimmed">{label}</Text>
                        </Group>
                    ))}
                </Group>
            </Paper>

            <Modal opened={selectedDate !== null}
                   onClose={closeDay}
                   title={selectedDate ? dayjs(selectedDate).locale("uk").format("D MMMM YYYY, dddd") : ""}
            >
                {selectedWorkDay ? (
                    <WorkDayDetails workDay={selectedWorkDay}/>
                ) : selectedDate ? (
                    <>
                        {createError ? (
                            <Alert color="red" mb="md">Не вдалося зберегти. Спробуйте ще раз.</Alert>
                        ) : null}
                        <WorkDayForm date={selectedDate} onSubmit={handleCreateWorkDay} onCancel={closeDay}
                                     loading={creating}/>
                    </>
                ) : null}
            </Modal>
        </Stack>
    );
}

function StatTile({label, value}: { label: string; value: string }) {
    return (
        <Paper withBorder radius="md" p="md">
            <Text size="sm" c="dimmed">{label}</Text>
            <Text size="xl" fw={600}>{value}</Text>
        </Paper>
    );
}

function WorkDayDetails({workDay}: { workDay: WorkDayModel }) {
    const type = workDay.dayType !== "None" ? DAY_TYPES[workDay.dayType] : null;
    const hhmm = (t?: string | null) => t?.slice(0, 5);

    return (
        <Stack gap="xs">
            {type && <Text fw={600} c={type.color}>{type.label}</Text>}
            {workDay.startedAt && workDay.endedAt && (
                <Text>{hhmm(workDay.startedAt)} – {hhmm(workDay.endedAt)}</Text>
            )}
            {Number(workDay.breakMinutes) > 0 && <Text c="dimmed">Перерва {workDay.breakMinutes} хв</Text>}
            {workDay.comment && <Text>{workDay.comment}</Text>}
        </Stack>
    );
}
