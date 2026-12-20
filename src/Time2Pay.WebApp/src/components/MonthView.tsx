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
import {useDisclosure} from "@mantine/hooks";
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
import {RatesPanel} from "./RatesPanel.tsx";
import {type CreateWorkDayModel, WorkDayForm} from "./WorkDayForm.tsx";
import {
    useCreateWorkDay,
    useDeleteWorkDay,
    useGetWorkDays,
    useGetWorkDayStatistics,
    useUpdateWorkDay
} from "../hooks/workDays.ts";
import {ApiError} from "../api/client.ts";

type MonthViewProps = {
    employments: EmploymentModel[];
    onAddEmployment: () => void;
    onEditEmployment: (employment: EmploymentModel) => void;
};

export function MonthView({employments, onAddEmployment, onEditEmployment}: MonthViewProps) {
    const [selectedId, setSelectedId] = useState(employments[0].id);
    const [selectedDate, setSelectedDate] = useState<string | null>(null);
    const [month, setMonth] = useState(() => dayjs().startOf("month").format("YYYY-MM-DD"));
    const [salaryType, setSalaryType] = useState<SalaryType>("Expected");
    const [ratesOpened, {open: openRates, close: closeRates}] = useDisclosure(false);

    // Вибране місце роботи могли щойно видалити, тоді показуємо перше
    const employment = employments.find((e) => e.id === selectedId) ?? employments[0];
    const employmentId = employment.id;

    const from = dayjs(month).startOf("month").format("YYYY-MM-DD");
    const to = dayjs(month).endOf("month").format("YYYY-MM-DD");

    const getWorkDaysQuery = useGetWorkDays({
        employmentId,
        page: 1,
        pageSize: 31,
        from,
        to
    });

    const statisticsQuery = useGetWorkDayStatistics({employmentId, from, to, salaryType});

    const createWorkDayQuery = useCreateWorkDay();
    const updateWorkDay = useUpdateWorkDay();
    const deleteWorkDay = useDeleteWorkDay();

    const closeDay = () => {
        createWorkDayQuery.reset();
        updateWorkDay.reset();
        deleteWorkDay.reset();
        setSelectedDate(null);
    }

    const workDays: WorkDayModel[] = getWorkDaysQuery?.data?.items ?? [];

    const workDayByDate = new Map(workDays.map((d) => [d.date, d]));

    const selectedWorkDay = selectedDate ? workDayByDate.get(selectedDate) : undefined;
    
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

    const handleSubmitWorkDay = (values: CreateWorkDayModel) => {
        if (selectedWorkDay) {
            updateWorkDay.mutate({
                params: {
                    path: {
                        employmentId: employmentId,
                        id: selectedWorkDay.id
                    }
                },
                body: values
            }, {
                onSuccess: () => closeDay()
            });
            return;
        }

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

    const handleDeleteWorkDay = (id: string) => {
        deleteWorkDay.mutate({
            params: {
                path: {
                    employmentId: employmentId,
                    id: id
                }
            }
        }, {
            onSuccess: () => closeDay()
        });
    }

    const savingDay = createWorkDayQuery.isPending || updateWorkDay.isPending;
    const saveDayError: unknown = createWorkDayQuery.error ?? updateWorkDay.error;
    const deleteDayError: unknown = deleteWorkDay.error;

    return (
        <Stack mt="md" gap="lg">
            <Group justify="space-between" align="flex-start">
                <Stack gap={4} maw="min(520px, 100%)">
                    <Group gap="xs" wrap="nowrap">
                        {employments.length > 1 ? (
                            <Select
                                aria-label="Місце роботи"
                                data={employments.map((e) => ({value: e.id, label: e.name}))}
                                value={employmentId}
                                onChange={(v) => v && setSelectedId(v)}
                                allowDeselect={false}
                                w={260}
                                miw={0}
                            />
                        ) : (
                            <Title order={2}>{employment.name}</Title>
                        )}
                        <Button variant="subtle" px="xs" style={{flexShrink: 0}}
                                onClick={() => onEditEmployment(employment)}>
                            Змінити
                        </Button>
                    </Group>
                    {employment.description && (
                        <Text size="sm" c="dimmed" style={{whiteSpace: "pre-line"}}>
                            {employment.description}
                        </Text>
                    )}
                </Stack>
                <Group gap="xs">
                    <Button variant="light" onClick={openRates}>Ставки</Button>
                    <Button variant="subtle" onClick={onAddEmployment}>Додати місце роботи</Button>
                </Group>
            </Group>

            {noRate && (
                <Alert color="yellow" variant="outline" title="Немає ставки">
                    <Stack gap="sm" align="flex-start">
                        <Text size="sm">
                            Додайте ставку для цього місця роботи, щоб бачити зарплату за цей місяць.
                        </Text>
                        <Button size="xs" variant="light" color="yellow" onClick={openRates}>Додати ставку</Button>
                    </Stack>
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

            <Modal opened={ratesOpened} onClose={closeRates} title={`Ставки: ${employment.name}`}>
                <RatesPanel employmentId={employmentId} onClose={closeRates}/>
            </Modal>

            <Modal opened={selectedDate !== null}
                   onClose={closeDay}
                   title={selectedDate ? dayjs(selectedDate).locale("uk").format("D MMMM YYYY, dddd") : ""}
            >
                {selectedDate ? (
                    <>
                        {saveDayError ? (
                            <Alert color="red" mb="md">Не вдалося зберегти. Спробуйте ще раз.</Alert>
                        ) : deleteDayError ? (
                            <Alert color="red" mb="md">Не вдалося видалити. Спробуйте ще раз.</Alert>
                        ) : null}
                        <WorkDayForm
                            key={selectedWorkDay?.id ?? selectedDate}
                            date={selectedDate}
                            workDay={selectedWorkDay}
                            onSubmit={handleSubmitWorkDay}
                            onCancel={closeDay}
                            loading={savingDay}
                            deletion={selectedWorkDay && {
                                question: "Видалити запис за цей день?",
                                onConfirm: () => handleDeleteWorkDay(selectedWorkDay.id),
                                loading: deleteWorkDay.isPending
                            }}
                        />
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
