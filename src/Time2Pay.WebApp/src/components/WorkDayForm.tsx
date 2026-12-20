import {Group, NumberInput, SegmentedControl, Stack, Textarea} from "@mantine/core";
import {TimeInput} from "@mantine/dates";
import {useForm} from "@mantine/form";
import type {components} from "../api/schema";
import {type Deletion, FormActions} from "./FormActions.tsx";
import {DAY_TYPES, type DayType, type WorkDayModel} from "../api/types.ts";

export type CreateWorkDayModel = components["schemas"]["CreateWorkDayModel"];

type Props = {
    date: string; // "YYYY-MM-DD"
    workDay?: WorkDayModel;
    onSubmit: (values: CreateWorkDayModel) => void;
    onCancel: () => void;
    loading?: boolean;
    deletion?: Deletion;
};

const toMinutes = (time: string) => {
    const [h, m] = time.split(":").map(Number);
    return h * 60 + m;
};

export function WorkDayForm({date, workDay, onSubmit, onCancel, loading, deletion}: Props) {
    const form = useForm({
        initialValues: {
            dayType: (workDay?.dayType ?? "Work") as DayType,
            // бек віддає "HH:mm:ss", поле часу працює з "HH:mm"
            startedAt: workDay?.startedAt?.slice(0, 5) ?? "",
            endedAt: workDay?.endedAt?.slice(0, 5) ?? "",
            breakMinutes: workDay?.breakMinutes ?? 0,
            comment: workDay?.comment ?? "",
        },
        // Ті самі правила, що в CreateWorkDayValidator на беку
        validate: {
            startedAt: (v, values) => (values.dayType === "Work" && !v ? "Вкажіть час початку" : null),
            endedAt: (v, values) => {
                if (values.dayType !== "Work") return null;
                if (!v) return "Вкажіть час завершення";
                return values.startedAt && toMinutes(v) <= toMinutes(values.startedAt)
                    ? "Має бути пізніше за початок"
                    : null;
            },
            breakMinutes: (v, values) => {
                if (values.dayType !== "Work") return null;
                const minutes = Number(v) || 0;
                if (minutes < 0) return "Не може бути від'ємною";
                return values.startedAt && values.endedAt
                && minutes > toMinutes(values.endedAt) - toMinutes(values.startedAt)
                    ? "Довша за робочий час"
                    : null;
            },
            comment: (v) => (v.length > 500 ? "Не більше 500 символів" : null),
        },
    });

    const isWork = form.values.dayType === "Work";

    return (
        <form onSubmit={form.onSubmit((v) => onSubmit({
            date,
            dayType: v.dayType,
            // TimeOnly на беку: "HH:mm:ss", секунди мають бути 0
            startedAt: isWork ? `${v.startedAt}:00` : null,
            endedAt: isWork ? `${v.endedAt}:00` : null,
            breakMinutes: isWork ? Number(v.breakMinutes) || 0 : 0,
            comment: v.comment.trim() || null,
        }))}>
            <Stack>
                <SegmentedControl
                    fullWidth
                    styles={{label: {paddingInline: 4}}}
                    data={Object.entries(DAY_TYPES).map(([value, {label}]) => ({value, label}))}
                    {...form.getInputProps("dayType")}
                />
                {isWork && (
                    <>
                        <Group grow align="flex-start">
                            <TimeInput label="Початок" withAsterisk
                                       data-autofocus={workDay ? undefined : true}
                                       {...form.getInputProps("startedAt")}/>
                            <TimeInput label="Кінець" withAsterisk {...form.getInputProps("endedAt")}/>
                        </Group>
                        <NumberInput label="Перерва, хв" min={0} step={15} allowDecimal={false}
                                     {...form.getInputProps("breakMinutes")}/>
                    </>
                )}
                <Textarea label="Коментар" autosize minRows={2} maxLength={500} {...form.getInputProps("comment")}/>
                <FormActions submitLabel="Зберегти" onCancel={onCancel} loading={loading} deletion={deletion}/>
            </Stack>
        </form>
    );
}
