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
    SegmentedControl,
    Select,
    SimpleGrid,
    Stack,
    Text,
    Title
} from "@mantine/core";
import {Calendar} from "@mantine/dates";
import dayjs from "dayjs";
import {
    DAY_TYPES,
    type EmploymentModel,
    SALARY_TYPES,
    type SalaryType,
    STATISTICS_ERRORS,
    type WorkDayModel,
    type WorkDayStatisticsModel
} from "../api/types.ts";
import {type CreateWorkDayModel, WorkDayForm} from "./WorkDayForm.tsx";
import {useCreateWorkDay, useGetWorkDays, useGetWorkDayStatistics} from "../hooks/workDays.ts";
import {ApiError} from "../api/client.ts";

type MonthViewProps = {
    employments: EmploymentModel[];
    onAddEmployment: () => void;
};

export function MonthView({employments, onAddEmployment}: MonthViewProps) {
    const [employmentId, setEmploymentId] = useState(employments[0].id);
    const [selectedDate, setSelectedDate] = useState<string | null>(null);
    const [month, setMonth] = useState(() => dayjs().startOf("month").format("YYYY-MM-DD"));
    const [salaryType, setSalaryType] = useState<SalaryType>("Expected");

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

    const statisticsQuery = useGetWorkDayStatistics({employmentId, from, to, salaryType});

    const createWorkDayQuery = useCreateWorkDay();

    const workDays: WorkDayModel[] = getWorkDaysQuery?.data?.items ?? [];
    
    const workDaysLoading = getWorkDaysQuery.isLoading;
    
    const statisticsError: unknown = statisticsQuery.error;
    
    const errorCode = statisticsError instanceof ApiError && statisticsError.status === 404
        ? statisticsError.problem?.title
        : undefined;
    
    const noRate = errorCode === STATISTICS_ERRORS.noRate;
    
    const noWorkDays = errorCode === STATISTICS_ERRORS.noWorkDays;
    
    const statisticsFailed = statisticsError != null && !noRate && !noWorkDays;

    const statistics: WorkDayStatisticsModel | undefined = statisticsError ? undefined : statisticsQuery.data;
    
    const daysWithoutRate = statistics?.daysWithoutRate ?? [];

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
            <Group justify="space-between" align="flex-start">
                <Stack gap={4} maw={520}>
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
                    {employment.description && (
                        <Text size="sm" c="dimmed" style={{whiteSpace: "pre-line"}}>
                            {employment.description}
                        </Text>
                    )}
                </Stack>
                <Button variant="subtle" onClick={onAddEmployment}>Додати місце роботи</Button>
            </Group>

            {noRate && (
                <Alert color="yellow" variant="outline" title="Немає ставки">
                    Додайте ставку для цього місця роботи, щоб бачити зарплату за цей місяць.
                </Alert>
            )}

            {daysWithoutRate.length > 0 && (
                <Alert color="yellow" variant="outline" title="Дні без ставки">
                    Ці дні не враховані в зарплаті: {formatDates(daysWithoutRate)}.
                </Alert>
            )}

            {statisticsFailed && (
                <Alert color="red" variant="outline" title="Не вдалося порахувати статистику">
                    <Group justify="space-between">
                        <Text size="sm">Спробуйте ще раз.</Text>
                        <Button size="xs" variant="light" color="red" onClick={() => statisticsQuery.refetch()}>
                            Оновити
                        </Button>
                    </Group>
                </Alert>
            )}

            <Stack gap="xs">
                <Group justify="space-between">
                    <Text fw={600}>Підсумок за місяць</Text>
                    <SegmentedControl
                        size="xs"
                        value={salaryType}
                        onChange={(v) => setSalaryType(v as SalaryType)}
                        data={Object.entries(SALARY_TYPES).map(([value, {label}]) => ({value, label}))}
                    />
                </Group>
                <SimpleGrid cols={{base: 1, sm: 3}} pos="relative">
                    {statisticsQuery.isFetching && <Loader size="xs" pos="absolute" top={-24} right={0}/>}
                    <StatTile
                        label="Робочих днів"
                        value={noWorkDays ? "0" : statistics ? String(statistics.workedDays ?? 0) : "—"}
                    />
                    <StatTile
                        label="Годин"
                        value={noWorkDays ? "0" : statistics ? String(statistics.workedHours ?? 0) : "—"}
                    />
                    <StatTile
                        label={SALARY_TYPES[salaryType].salaryLabel}
                        value={formatSalary(statistics?.salary)}
                    />
                </SimpleGrid>
            </Stack>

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
            <Text size="xl" fw={600} style={{whiteSpace: "pre-line"}}>{value}</Text>
        </Paper>
    );
}

function formatSalary(salary: WorkDayStatisticsModel["salary"]): string {
    const entries = Object.entries(salary ?? {}).filter(([, amount]) => Number(amount) !== 0);

    if (entries.length === 0) {
        return "—";
    }

    return entries
        .map(([currency, amount]) => new Intl.NumberFormat("uk-UA", {
            style: "currency",
            currency: currency.toUpperCase(),
            maximumFractionDigits: 2
        }).format(Number(amount)))
        .join("\n");
}

function formatDates(dates: string[]): string {
    return dates
        .toSorted()
        .map((date) => dayjs(date).locale("uk").format("D MMMM"))
        .join(", ");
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
