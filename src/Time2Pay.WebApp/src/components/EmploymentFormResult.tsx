import {Group, Stack, Textarea, TextInput} from "@mantine/core";
import {useForm} from "@mantine/form";
import {DateField} from "./DateField.tsx";
import {type Deletion, FormActions} from "./FormActions.tsx";
import type {EmploymentModel} from "../api/types.ts";

// Форма CreateEmploymentModel; дати у форматі "YYYY-MM-DD", як DateOnly на беку
export type EmploymentFormResult = {
    name: string;
    description: string | null;
    period: { start: string; end: string | null };
};

type Props = {
    employment?: EmploymentModel;
    onSubmit: (values: EmploymentFormResult) => void;
    onCancel: () => void;
    loading?: boolean;
    deletion?: Deletion;
};

export function EmploymentForm({employment, onSubmit, onCancel, loading, deletion}: Props) {
    const form = useForm({
        initialValues: {
            name: employment?.name ?? "",
            description: employment?.description ?? "",
            start: employment?.period.start ?? null,
            end: employment?.period.end ?? null,
        },
        validate: {
            name: (v) => (v.trim() ? null : "Вкажіть назву"),
            start: (v) => (v ? null : "Вкажіть дату початку"),
            // рядки YYYY-MM-DD порівнюються як дати
            end: (v, values) => (v && values.start && v < values.start ? "Не раніше дати початку" : null),
        },
    });

    return (
        <form onSubmit={form.onSubmit((v) => onSubmit({
            name: v.name.trim(),
            description: v.description.trim() || null,
            period: {start: v.start!, end: v.end},
        }))}>
            <Stack>
                <TextInput label="Назва" placeholder="Наприклад, ТОВ «Ромашка»" withAsterisk
                           data-autofocus={employment ? undefined : true}
                           {...form.getInputProps("name")}/>
                <Textarea label="Опис" autosize minRows={2} {...form.getInputProps("description")}/>
                <Group grow align="flex-start">
                    <DateField label="Дата початку" withAsterisk {...form.getInputProps("start")}/>
                    <DateField label="Дата завершення" description="Порожньо, якщо працюєте зараз" clearable
                               minDate={form.values.start ?? undefined}
                               {...form.getInputProps("end")}/>
                </Group>
                <FormActions submitLabel={employment ? "Зберегти" : "Додати"} onCancel={onCancel} loading={loading}
                             deletion={deletion}/>
            </Stack>
        </form>
    );
}
